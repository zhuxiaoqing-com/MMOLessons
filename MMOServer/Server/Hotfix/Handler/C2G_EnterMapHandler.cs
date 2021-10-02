using System;
using System.Net;

using ET;
namespace MMOGame
{
	[MessageHandler]
	public class EnterMapHandler : AMRpcHandler<EnterMap_C2G, EnterMap_G2C>
    {
        protected override async ETTask Run(Session session, EnterMap_C2G request,EnterMap_G2C response,Action reply)
        {
			// session挂MailBox组件可以通过MailBox进行actor通信
            MailBoxComponent mailBox = session.GetComponent<MailBoxComponent>();
            if(mailBox==null) session.AddComponent<MailBoxComponent, MailboxType>(MailboxType.GateSession);
            session.AddComponent<SessionUserComponent>();
            Log.Info($"logined sessionId:................{session.InstanceId}");

			// 查询request.MapId号地图所在的地图服务器
			var actorSender = ActorMessageSenderComponent.Instance;
			var mapSceneConfig = StartSceneConfigCategory.Instance.Maps[session.DomainZone()];
			var mapConfig = StartMapConfigCategory.Instance.Get(request.MapId);
            var tarMapSceneConfig = mapSceneConfig[mapConfig.MapIndex];
			
			// 向map请求创建unit
			CreateUnit_M2G createUnit = (CreateUnit_M2G)await actorSender.Call(
				tarMapSceneConfig.InstanceId, new CreateUnit_G2M() { GateSessionId = session.InstanceId ,MapId = request.MapId });
			
			session.GetComponent<SessionUserComponent>().UnitId = createUnit.UnitId;
			response.UnitId = createUnit.UnitId;
			response.Message = $"在{tarMapSceneConfig.Name}上创建unit--------UnitId:{createUnit.UnitId}|UnitInstanceId:{createUnit.InstanceId}";
			
			reply();
			
			await ETTask.CompletedTask;
		}
	}
}