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
			User user = session.GetComponent<SessionUserComponent>().User;

			// 查询request.MapId号地图所在的地图服务器
			var mapSceneConfig = StartSceneConfigCategory.Instance.Maps[session.DomainZone()];
			var mapConfig = StartMapConfigCategory.Instance.Get(request.MapId);
            var tarMapSceneConfig = mapSceneConfig[mapConfig.MapIndex];
			
			// 向map请求创建unit
			var actorSender = ActorMessageSenderComponent.Instance;
			CreateUnit_M2G result = (CreateUnit_M2G)await actorSender.Call(
				tarMapSceneConfig.InstanceId,new CreateUnit_G2M() { 
					UserId = user.Id, 
					CharaId = request.CharaId,
					GActorId = user.InstanceId,
					CActorId = user.GateSessionInsId,
					GateApp = session.DomainScene().Name
				}
			);

			user.ActorId = result.InstanceId;  // 玩家在地图服务器上的unit.InstanceId
                                               // 这样不论玩家在哪个服务器，都能用actor向那个实例发消息
            user.UnitId = result.UnitId;

			
			response.MapId = request.MapId;
			response.UnitId = result.UnitId;
			response.LocalUnit = result.localUnit;
			response.Units = result.Units;
			reply();
			
			await ETTask.CompletedTask;
		}
	}
}