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
			// 在map服务器上创建战斗Unit
			var actorSender = ActorMessageSenderComponent.Instance;
			var mapSceneConfig = StartSceneConfigCategory.Instance.Maps[Game.Scene.Zone];
			var mapConfig = StartMapConfigCategory.Instance.Get(request.MapId);
            var tarMapSceneConfig = mapSceneConfig[mapConfig.MapIndex];
			
			CreateUnit_M2G createUnit = (CreateUnit_M2G)await actorSender.Call(
				tarMapSceneConfig.InstanceId, new CreateUnit_G2M() { GateSessionId = session.InstanceId });
			
			response.UnitId = createUnit.UnitId;
			response.Message = $"在{tarMapSceneConfig.Name}上创建unit---------EnterMap";

			reply();
			
			await ETTask.CompletedTask;
		}
	}
}