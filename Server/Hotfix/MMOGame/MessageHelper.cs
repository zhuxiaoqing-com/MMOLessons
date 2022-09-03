using System.Collections.Generic;
using System.Net;
using MMOGame;
namespace ET
{
    public static class MessageHelper
    {
        public static async ETTask GateSend(Scene scene,IMessage message){
            StartSceneConfig config = StartSceneConfigCategory.Instance.GetBySceneName(scene.Zone,scene.Name);
            IPEndPoint address = config.OuterIPPort;
            Session session = scene.GetComponent<NetKcpComponent>().Create(address);
            session.Send(message);
            await ETTask.CompletedTask;
        }

        public static async ETTask<IResponse> GateCall<IResponse>(Scene scene,IRequest request)
        {
            IResponse response;
            StartSceneConfig config = StartSceneConfigCategory.Instance.GetBySceneName(scene.Zone,scene.Name);
            IPEndPoint address = config.OuterIPPort;
            Session session = scene.GetComponent<NetKcpComponent>().Create(address);
            
            return response = (IResponse)await session.Call(request);
            
        }

        public static void Broadcast(Unit unit, IActorMessage message)
        {
            if(unit == null) return;
            
            Dictionary<long, AOIEntity> dict = unit.GetBeSeePlayers();
            foreach (AOIEntity u in dict.Values)
            {
                SendActor(u.Unit, message);
            }
        }

        public static void BroadcastToOther(Unit unit, IActorMessage message)
        {
            if(unit == null) return;
            
            Dictionary<long, AOIEntity> dict = unit.GetBeSeePlayers();
            foreach (AOIEntity u in dict.Values)
            {
                if (u.Unit == unit)
                    continue;
                SendActor(u.Unit, message);
            }
        }
        
        /// <summary>
        /// 发送协议给ActorLocation
        /// </summary>
        /// <param name="id">注册Actor的Id</param>
        /// <param name="message"></param>
        public static void SendToLocationActor(long id, IActorLocationMessage message)
        {
            ActorLocationSenderComponent.Instance.Send(id, message);
        }
        
        /// <summary>
        /// 发送协议给Actor
        /// </summary>
        /// <param name="actorId">注册Actor的InstanceId</param>
        /// <param name="message"></param>
        public static void SendActor(long actorId, IActorMessage message)
        {
            ActorMessageSenderComponent.Instance.Send(actorId, message);
        }

        public static void SendActor(Unit unit, IActorMessage message)
        {
            SendActor(unit.CActorId, message);
        }
        
        /// <summary>
        /// 发送RPC协议给Actor
        /// </summary>
        /// <param name="actorId">注册Actor的InstanceId</param>
        /// <param name="message"></param>
        /// <returns></returns>
        public static async ETTask<IActorResponse> CallActor(long actorId, IActorRequest message)
        {
            return await ActorMessageSenderComponent.Instance.Call(actorId, message);
        }
        
        /// <summary>
        /// 发送RPC协议给ActorLocation
        /// </summary>
        /// <param name="id">注册Actor的Id</param>
        /// <param name="message"></param>
        /// <returns></returns>
        public static async ETTask<IActorResponse> CallLocationActor(long id, IActorLocationRequest message)
        {
            return await ActorLocationSenderComponent.Instance.Call(id, message);
        }
    }
}