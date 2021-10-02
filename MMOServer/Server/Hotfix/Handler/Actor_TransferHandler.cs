using System;
using System.Net;
using ET;
namespace MMOGame
{
	[ActorMessageHandler]
	public class Actor_TransferHandler : AMActorLocationRpcHandler<Unit, Actor_TransferRequest_C2M, Actor_TransferResponse_M2C>
	{
		protected override async ETTask Run(Unit unit, Actor_TransferRequest_C2M request, Actor_TransferResponse_M2C response, Action reply)
		{
			long unitId = unit.Id;
			long instanceId = unit.InstanceId;

			// 先在location锁住unit的地址
			await Game.Scene.GetComponent<LocationProxyComponent>().Lock(unitId, instanceId);

			// 删除unit,让其它进程发送过来的消息找不到actor，重发
			Game.EventSystem.Remove(unitId);

			// 传送到目标map
			var mapSceneConfig = StartSceneConfigCategory.Instance.Maps[unit.DomainZone()];
			var mapConfig = StartMapConfigCategory.Instance.Get(request.MapId);
            var tarMapSceneConfig = mapSceneConfig[mapConfig.MapIndex];

			// 只从UnitComponent删除，但不disponse，还要调用
			unit.DomainScene().GetComponent<UnitComponent>().RemoveNoDispose(unitId);
			TrasferUnitResponse_M2M m2m_TrasferUnitResponse = (TrasferUnitResponse_M2M)await MessageHelper.CallActor(
				tarMapSceneConfig.InstanceId,new TrasferUnitRequest_M2M() { 
					UnitId = unitId,
					InstanceId = instanceId,
					MapId = request.MapId,
					GateSessionId = unit.GetComponent<UnitGateComponent>().GateSessionActorId
				});
			unit.Dispose();

			// 解锁unit的地址,并且更新unit的instanceId
			await Game.Scene.GetComponent<LocationProxyComponent>().UnLock(
				unitId, instanceId, m2m_TrasferUnitResponse.InstanceId);

			response.Message = $"将unit转移到{tarMapSceneConfig.Name}--------UnitInstanceId:{m2m_TrasferUnitResponse.InstanceId}";
			reply();
			
			await ETTask.CompletedTask;
		}
	}
}