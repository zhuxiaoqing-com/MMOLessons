using System;
using ET;
namespace MMOGame
{
	[ActorMessageHandler]
	public class M2M_TrasferUnitRequestHandler : AMActorRpcHandler<Scene, TrasferUnitRequest_M2M, TrasferUnitResponse_M2M>
	{
		protected override async ETTask Run(Scene scene, TrasferUnitRequest_M2M request, TrasferUnitResponse_M2M response, Action reply)
		{
			// 创建新的unit
			Unit unit = EntityFactory.CreateWithId<Unit,int>(scene,request.UnitId, request.MapId);
			
			// unit添加到UnitComponet，添加MailBoxComponent
			// 不再需要AddLocation,UnLock会更新instanceId
			unit.AddComponent<MailBoxComponent>();
			unit.AddComponent<UnitGateComponent, long>(request.GateSessionId);
			scene.GetComponent<UnitComponent>().Add(unit);

			response.InstanceId = unit.InstanceId;

			reply();
			await ETTask.CompletedTask;
		}
	}
}