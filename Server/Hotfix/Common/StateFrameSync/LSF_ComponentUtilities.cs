using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using ET.EventType;
using UnityEngine;
using MMOGame;

namespace ET
{
    public static class LSF_ComponentUtilities
    {
        public static void StartFrameSync(this LSF_Component self)
        {
            self.StartSync = true;
            self.FixedUpdate = new FixedUpdate() {UpdateCallback = self.LSF_TickNormally};
        }

        /// <summary>
        /// 正常Tick（由FixedUpdate发起调用）
        /// 对于客户端来说，自带一致性检查和预测回滚操作
        /// </summary>
        private static void LSF_TickNormally(this LSF_Component self)
        {
#if NOT_UNITY
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
#endif

#if !NOT_UNITY
            // 追帧时停止后续逻辑
            if (!self.ShouldTickInternal) return;
#endif

            //*****************************************************/
            //** 通过具体的cmdHandler确定目标状态                   */
            //*****************************************************/
            // FrameCmd是它处发过来的,密度,频率都无规律,
            // 虽然具体的指令Handler也在随LSF_TickNormally被固定频率调用,但待处理指令集中哪帧有没有指令不一定
            // 所以cmdHandler只适合确定组件目标状态
#if NOT_UNITY
            
            if (self.FrameCmdsToHandle.TryGetValue(self.CurrentFrame, out var currentFrameCmdToHandle))
            {
                foreach (var cmd in currentFrameCmdToHandle)
                {
                    Log.Info($"------------处理第{self.CurrentFrame}帧指令");
                    LSF_CmdDispatcherComponent.Instance.Handle(self.GetParent<Room>(), cmd);
                }
            }

            self.FrameCmdsToHandle.Remove(self.CurrentFrame);
#else
            self.CurrentArrivedFrame = self.CurrentFrame;
            Unit myUnit = self.GetParent<Room>().unitComponent.MyUnit;
            if (self.FrameCmdsToHandle.Count > 0)
            {
                var frameCmdsQueuePair = self.FrameCmdsToHandle.First();

                // 现根据服务端发回的指令进行一致性检测，如果需要的话就进行回滚
                bool shouldRollback = false;
                Queue<ALSF_Cmd> frameCmdsQueue = frameCmdsQueuePair.Value;

                foreach (var frameCmd in frameCmdsQueue)
                {
                    // 其他玩家的指令直接执行
                    if (frameCmd.UnitId != myUnit.Id || frameCmd is LSF_DamageCmd)
                    {
                        // Log.Info($"------------处理第{self.CurrentFrame}帧指令");
                        LSF_CmdDispatcherComponent.Instance.Handle(self.GetParent<Room>(), frameCmd);
                    }

                    //只有本地玩家的指令才有回滚的可能性
                    if (frameCmd.UnitId == myUnit.Id)
                    {
                        // 一致性检查
                    }
                }

                if (shouldRollback)
                {
                    // 回滚追帧
                }

                self.FrameCmdsToHandle.Remove(frameCmdsQueuePair.Key);
            }
#endif
            
            /*****************************************************/
            //** 通过具体各组件Tick更新本帧各组件状态                */
            //*****************************************************/
            // 调用各组件Tick,这是随LSF_TickNormally被调用的固定频率update的
            // 所以各组件Tick适合做状态的插值计算
            self.LSF_TickManually();

            // 发送本帧收集的指令
            self.SendCurrentFrameMessage();

            self.CurrentFrame++;
            // Log.Info($"------------第{self.CurrentFrame}帧");

#if NOT_UNITY
            stopwatch.Stop();
#endif
        }

        /// <summary>
        /// 正式的帧同步Tick，所有的战斗逻辑都从这里出发，会自增CurrentFrame
        /// </summary>
        private static void LSF_TickManually(this LSF_Component self)
        {

            // >>>!! Ticker中moveComponent向目标点进行插值移动
            // LSFTick Room，tick room的相关组件, 然后由Room去Tick其子组件，即此处是战斗的Tick起点
            self.GetParent<Room>().GetComponent<LSF_TickComponent>()
                ?.TickStart(self.CurrentFrame, GlobalDefine.FixedUpdateTargetDTTime_Long);

            // LSFTick Room，tick room的相关组件, 然后由Room去Tick其子组件，即此处是战斗的Tick起点
            self.GetParent<Room>().GetComponent<LSF_TickComponent>()
                ?.Tick(self.CurrentFrame, GlobalDefine.FixedUpdateTargetDTTime_Long);

            // 所有Tick结束后，一些数据收集工作，比如收集快照信息（对于服务端来说，每个玩家都要记录，而对于客户端来说，只需要记录本地玩家即可，因为只有本地玩家进行了预测）
            self.GetParent<Room>().GetComponent<LSF_TickComponent>()
                ?.TickEnd(self.CurrentFrame, GlobalDefine.FixedUpdateTargetDTTime_Long);
        }

        /// <summary>
        /// 发送本帧收集的指令，所有的帧同步消息都通过这个接口发送
        /// </summary>
        private static void SendCurrentFrameMessage(this LSF_Component self)
        {
            if (self.FrameCmdsToSend.TryGetValue(self.CurrentFrame, out var cmdQueueToSend))
            {
                foreach (var cmdToSend in cmdQueueToSend)
                {
#if NOT_UNITY
                    M2C_FrameCmd m2CFrameCmd = new M2C_FrameCmd() {CmdContent = cmdToSend, ServerTimeSnap =
 TimeHelper.ClientNow()};
                    
                    // moba 向整个房间广播 self.GetParent<Room>().Broadcast(m2CFrameCmd)
                    // mmo 向本条消息来源unit附近广播
                    self.GetParent<Room>().Broadcast(m2CFrameCmd,cmdToSend.UnitId);
#else
                    C2M_FrameCmd c2MFrameCmd = new C2M_FrameCmd() {CmdContent = cmdToSend};
                    NetMgr.Gate.Send(c2MFrameCmd);
#endif
                }
            }

            //因为我们KCP确保消息可靠性，所以可以直接移除
            self.FrameCmdsToSend.Remove(self.CurrentFrame);
        }

        /// <summary>
        /// 注意这里的帧数是消息中的帧数
        /// 特殊的，对于服务器来说，哪一帧收到客户端指令就会当成客户端在哪一帧的输入(累加一个缓冲帧时长)
        /// </summary>
        public static void AddCmdToHandleQueue(this LSF_Component self, ALSF_Cmd cmdToHandle)
        {
#if NOT_UNITY
            // 服务器，哪一帧收到客户端指令就会当成客户端在哪一帧的输入
            uint receiveFrame = self.CurrentFrame;
#else
            uint receiveFrame = cmdToHandle.Frame;
            self.correctFrame = receiveFrame;
#endif

            if (self.FrameCmdsToHandle.TryGetValue(receiveFrame, out var queue))
            {
                queue.Enqueue(cmdToHandle);
            }
            else
            {
                Queue<ALSF_Cmd> newQueue = new Queue<ALSF_Cmd>();
                newQueue.Enqueue(cmdToHandle);

                self.FrameCmdsToHandle[receiveFrame] = newQueue;
            }
        }

        /// <summary>
        /// 将指令加入待发送列表，将在本帧末尾进行发送
        /// </summary>
        public static void AddCmdToSendQueue<T>(this LSF_Component self, T cmdToSend,
            bool shouldAddToPlayerInputBuffer = true) where T : ALSF_Cmd
        {
#if NOT_UNITY
            uint sendFrame = self.CurrentFrame;
            cmdToSend.Frame = sendFrame;
            M2C_FrameCmd theFrameCmd = new M2C_FrameCmd() {CmdContent = cmdToSend};
#else
            // 客户端用户输入有他的特殊性，往往会在Update里收集输入，在FixedUpdate里进行指令发送，
            // 放到下一帧发送
            uint sendFrame = self.CurrentFrame + 1;
            cmdToSend.Frame = sendFrame;
            C2M_FrameCmd theFrameCmd = new C2M_FrameCmd() {CmdContent = cmdToSend};
            
            // 将消息放入玩家输入缓冲区，用于预测回滚
            // 保存范围为上一次服务器确认的帧到当前帧,确认即清除
            // self.PlayerInputCmdsBuffer
#endif

            //将消息放入待发送列表，本帧末尾进行发送
            if (self.FrameCmdsToSend.TryGetValue(sendFrame, out var queue2))
            {
                queue2.Enqueue(theFrameCmd.CmdContent);
            }
            else
            {
                Queue<ALSF_Cmd> newQueue = new Queue<ALSF_Cmd>();
                newQueue.Enqueue(cmdToSend);
                self.FrameCmdsToSend[sendFrame] = newQueue;
            } 
        }

#if !NOT_UNITY
        /// <summary>
        /// 根据消息包中服务端帧数 和 服务端的TimeSnap来计算出服务端当前帧数并且对一些字段和数据进行处理
        /// </summary>
        public static void RefreshNetInfo(this LSF_Component self, long serverTimeSnap,
            uint messageFrame)
        {
            self.ServerCurrentFrame = messageFrame + TimeAndFrameConverter.Frame_Long2Frame(
                TimeHelper.ClientNow() - serverTimeSnap);
            self.CurrentAheadOfFrame = (int) (self.CurrentFrame - self.ServerCurrentFrame);

            //>>>Log.Info($"ServerCurrentFrame：{self.ServerCurrentFrame} ----CurrentAheadOfFrame: {self.CurrentAheadOfFrame}");
        }

        /// <summary>
        /// 客户端处理异常的网络状况
        /// </summary>
        // mmo类,我们从玩家进入或回到房间起开始计算帧数,这样只需要考虑延迟适当追帧
        // moba类,进入房间时从0开始计算帧数,这样需要通过追帧,直到赶上服务端帧数
        public static async ETTask ClientHandleExceptionNet(this LSF_Component self)
        {
            // 直到上一次异常状态处理完成之前都不会处理这一次异常
            if (!self.ShouldTickInternal) return;

            // 当前客户端帧数大于服务端帧数，两种情况，
            // 1.正常情况，客户端为了保证自己的消息在合适的时间点抵达服务端需要领先于服务器
            // 2.非正常情况，客户端由于网络延迟或者断开导致没有收到服务端的帧指令，导致ServerCurrentFrame长时间没有更新，
            // 再次收到服务端回包的时候发现是很久之前包了，也就会导致CurrentAheadOfFrame变大，当达到一个阈值的时候将会进行断线重连
            
            // 客户端领先超过阀值,断线重连
            if (self.CurrentFrame > self.ServerCurrentFrame)
            {
                self.CurrentAheadOfFrame = (int) (self.CurrentFrame - self.ServerCurrentFrame);

                if (self.CurrentAheadOfFrame > LSF_Component.AheadOfFrameMax)
                {
                    self.ShouldTickInternal = false;

                    Log.Error("长时间未收到服务端回包，开始断线重连，停止模拟");
                    //TODO 开始断线重连，这里假设3s后重连完成
                    self.CurrentFrame = self.ServerCurrentFrame;
                    await TimerComponent.Instance.WaitAsync(3000);

                    self.ShouldTickInternal = true;
                    return;
                }
            }
            if(self.CurrentFrame < self.ServerCurrentFrame)
            // 客户端落后,追帧
            {
                self.CurrentAheadOfFrame = -(int) (self.ServerCurrentFrame - self.CurrentFrame);
                int count = self.TargetAheadOfFrame - self.CurrentAheadOfFrame;

                // mmo 不是严格的逻辑帧,恢复最后保存的状态直接从服务器的帧数开始
                //TODO 这里假设完成追帧
                self.CurrentFrame = self.ServerCurrentFrame;
                self.CurrentAheadOfFrame = self.TargetAheadOfFrame;

                // 如果是moba 则进行开局快速追帧
                // 进入房间落后,快速追帧逻辑
            }

            // 变速状态,快速追帧

        }
#endif 

    }
}