using System;
using UnityEngine;
namespace ET
{
    [ObjectSystem]
    public class PingComponentAwakeSystem: AwakeSystem<PingComponent>
    {
        public override void Awake(PingComponent self)
        {
            PingAsync(self).Coroutine();
        }

        private static async ETTask PingAsync(PingComponent self)
        {
            Session session = self.GetParent<Session>();
            long instanceId = self.InstanceId;

            while (true)
            {
                if (self.InstanceId != instanceId)
                {
                    return;
                }

                try
                {
                    long clientNow_C2GSend = TimeHelper.ClientNow();

                    G2C_Ping responseFromGate = await session.Call(self.C2G_Ping) as G2C_Ping;

                    if (self.InstanceId != instanceId)
                    {
                        return;
                    }

                    self.C2GPingValue =
                        (uint) Mathf.Clamp((responseFromGate.Time - clientNow_C2GSend) * 2, 0.0f,
                            999.0f);
                    
                    if(NetMgr.pingMap) 
                    {
                        long clientNow_C2MSend = TimeHelper.ClientNow();
                    
                        M2C_Ping responseFromMap = await session.Call(self.C2M_Ping) as M2C_Ping;
                        
                        self.C2MPingValue =
                            (uint) Mathf.Clamp((responseFromMap.TimePoint - clientNow_C2MSend) * 2, 0.0f,
                                999.0f);
                    }

                    //TODO 这里是只有C2M的ping发生变化才发送通知
                    // Game.EventSystem.Publish(new EventType.PingChange()
                    //     {
                    //         C2GPing = self.C2GPingValue,
                    //         C2MPing = self.C2MPingValue,
                    //         ServerTimeSnap = responseFromMap.TimePoint,
                    //         MessageFrame = responseFromMap.ServerFrame,
                    //         ZoneScene = self.DomainScene()
                    //     })
                    //     .Coroutine();
                }
                catch (RpcException e)
                {
                    // session断开导致ping rpc报错，记录一下即可，不需要打成error
                    Log.Info($"ping error: {self.Id} {e.Error}");
                    return;
                }
                catch (Exception e)
                {
                    Log.Error($"ping error: \n{e}");
                }

                await TimerComponent.Instance.WaitAsync(1000);
            }
        }
    }

    [ObjectSystem]
    public class PingComponentDestroySystem: DestroySystem<PingComponent>
    {
        public override void Destroy(PingComponent self)
        {
            self.C2GPingValue = default;
        }
    }
}