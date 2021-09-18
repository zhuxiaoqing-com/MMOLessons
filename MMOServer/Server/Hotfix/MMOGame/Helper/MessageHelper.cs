using System.Net;
using MMOGame;
namespace ET
{
    public static class MessageHelper
    {
        // public static void Broadcast(Unit unit, IActorMessage message)
        // {
        //     var units = unit.Domain.GetComponent<UnitComponent>().GetAll();

        //     if (units == null) return;

        //     foreach (Unit u in units)
        //     {
        //         UnitGateComponent unitGateComponent = u.GetComponent<UnitGateComponent>();
        //         SendActor(unitGateComponent.GateSessionActorId, message);
        //     }
        // }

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