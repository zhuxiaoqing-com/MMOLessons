using System;
using ET;
namespace MMOGame
{
	[ActorMessageHandler]
	public class M2M_TrasferUnitRequestHandler : AMActorRpcHandler<Scene, TrasferUnitRequest_M2M, TrasferUnitResponse_M2M>
	{
		protected override async ETTask Run(Scene scene, TrasferUnitRequest_M2M request, TrasferUnitResponse_M2M response, Action reply)
		{
            UnitComponent unitComponent = scene.GetComponent<UnitComponent>();

            // unit添加到UnitComponet
            Unit unit = unitComponent.AddChildWithId<Unit, int>(request.UnitId, request.MapId);
			
			// unit添加MailBoxComponent
			// 不再需要AddLocation,UnLock会更新instanceId
			unit.AddComponent<MailBoxComponent>();
			scene.GetComponent<UnitComponent>().Add(unit);

			response.InstanceId = unit.InstanceId;

			reply();
			await ETTask.CompletedTask;
		}
	}
}