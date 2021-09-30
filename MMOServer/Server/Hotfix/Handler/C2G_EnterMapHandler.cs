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
			// 查询request.MapId号地图所在的地图服务器
			var actorSender = ActorMessageSenderComponent.Instance;
			var mapSceneConfig = StartSceneConfigCategory.Instance.Maps[session.DomainZone()];
			var mapConfig = StartMapConfigCategory.Instance.Get(request.MapId);
            var tarMapSceneConfig = mapSceneConfig[mapConfig.MapIndex];
			
			// 向map请求创建unit
			CreateUnit_M2G createUnit = (CreateUnit_M2G)await actorSender.Call(
				tarMapSceneConfig.InstanceId, new CreateUnit_G2M() { GateSessionId = session.InstanceId });
			
			response.UnitId = createUnit.UnitId;
			response.Message = $"在{tarMapSceneConfig.Name}上创建unit---------EnterMap";

			reply();
			
			await ETTask.CompletedTask;
		}
	}
}