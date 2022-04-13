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
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            self.CurrentFrame++;

            //Log.Info($"------------帧同步Tick Time Point： {TimeHelper.ClientNow()} Frame : {self.CurrentFrame}");
            if (self.FrameCmdsToHandle.TryGetValue(self.CurrentFrame, out var currentFrameCmdToHandle))
            {
                foreach (var cmd in currentFrameCmdToHandle)
                {
                    //Log.Info($"------------处理第{self.CurrentFrame}帧指令");
                    LSF_CmdDispatcherComponent.Instance.Handle(self.GetParent<Room>(), cmd);
                }
            }

            self.FrameCmdsToHandle.Remove(self.CurrentFrame);

            // 执行本帧本应该执行的的Tick
            self.LSF_TickManually();

            // 发送本帧收集的指令
            self.SendCurrentFrameMessage();


            stopwatch.Stop();
            //Log.Info($"LockStepStateFrameSyncComponentUpdateSystem Cost: {stopwatch.ElapsedMilliseconds}");
        }

        /// <summary>
        /// 正式的帧同步Tick，所有的战斗逻辑都从这里出发，会自增CurrentFrame
        /// </summary>
        /// <param name="chaseFrame">是否处于追帧状态</param>
        private static void LSF_TickManually(this LSF_Component self)
        {
            // tick
        }

        /// <summary>
        /// 发送本帧收集的指令，所有的帧同步消息都通过这个接口发送
        /// </summary>
        /// <param name="self"></param>
        /// <param name="messageToSend"></param>
        /// <typeparam name="T"></typeparam>
        private static void SendCurrentFrameMessage(this LSF_Component self)
        {
            if (self.FrameCmdsToSend.TryGetValue(self.CurrentFrame, out var cmdQueueToSend))
            {
                foreach (var cmdToSend in cmdQueueToSend)
                {
                    M2C_FrameCmd m2CFrameCmd = new M2C_FrameCmd() {CmdContent = cmdToSend, ServerTimeSnap =
 TimeHelper.ClientNow()};
                    
                    // moba 向整个房间广播 self.GetParent<Room>().Broadcast(m2CFrameCmd)
                    // mmo 向本条消息来源unit附近广播
                    self.GetParent<Room>().Broadcast(m2CFrameCmd,cmdToSend.UnitId);
                }
            }

            //因为我们KCP确保消息可靠性，所以可以直接移除
            self.FrameCmdsToSend.Remove(self.CurrentFrame);
        }

        /// <summary>
        /// 注意这里的帧数是消息中的帧数
        /// 特殊的，对于服务器来说，哪一帧收到客户端指令就会当成客户端在哪一帧的输入(累加一个缓冲帧时长)
        /// </summary>
        /// <param name="self"></param>
        /// <param name="cmdToHandle"></param>
        public static void AddCmdToHandleQueue(this LSF_Component self, ALSF_Cmd cmdToHandle)
        {
            uint correntFrame = cmdToHandle.Frame;

            if (self.FrameCmdsToHandle.TryGetValue(correntFrame, out var queue))
            {
                queue.Enqueue(cmdToHandle);
            }
            else
            {
                Queue<ALSF_Cmd> newQueue = new Queue<ALSF_Cmd>();
                newQueue.Enqueue(cmdToHandle);

                self.FrameCmdsToHandle[correntFrame] = newQueue;
            }
        }

        /// <summary>
        /// 将指令加入待发送列表，将在本帧末尾进行发送
        /// </summary>
        /// <param name="self"></param>
        /// <param name="cmdToSend"></param>
        /// <param name="shouldAddToPlayerInputBuffer">如果为false代表这个cmd不在预测的考虑范围里，通常用于一些重要Unit的创建，因为这些UnitId需要有服务端裁定</param>
        public static void AddCmdToSendQueue<T>(this LSF_Component self, T cmdToSend,
            bool shouldAddToPlayerInputBuffer = true) where T : ALSF_Cmd
        {
            cmdToSend.Frame = self.CurrentFrame;
            self.AddCmdsToWholeCmdsBuffer(ref cmdToSend);
            
            M2C_FrameCmd m2CFrameCmd = new M2C_FrameCmd() {CmdContent = cmdToSend};

            //将消息放入待发送列表，本帧末尾进行发送
            if (self.FrameCmdsToSend.TryGetValue(self.CurrentFrame, out var queue2))
            {
                queue2.Enqueue(m2CFrameCmd.CmdContent);
            }
            else
            {
                Queue<ALSF_Cmd> newQueue = new Queue<ALSF_Cmd>();
                newQueue.Enqueue(cmdToSend);
                self.FrameCmdsToSend[self.CurrentFrame] = newQueue;
            } 
        }


        public static void AddCmdsToWholeCmdsBuffer<T>(this LSF_Component self, ref T cmdToSend) where T : ALSF_Cmd
        {
            cmdToSend.Frame = self.CurrentFrame;

            //将指令放入整局游戏的缓冲区，用于录像和观战系统
            if (self.WholeCmds.TryGetValue(self.CurrentFrame, out var queue))
            {
                queue.Enqueue(cmdToSend);
            }
            else
            {
                Queue<ALSF_Cmd> newQueue = new Queue<ALSF_Cmd>();
                newQueue.Enqueue(cmdToSend);
                self.WholeCmds[self.CurrentFrame] = newQueue;
            }
        }

        
    }
}