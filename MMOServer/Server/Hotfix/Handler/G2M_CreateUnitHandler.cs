using System;
using UnityEngine;

using ET;
namespace MMOGame
{
	[ActorMessageHandler]
	public class CreateUnitsHandler : AMActorRpcHandler<Scene, CreateUnit_G2M, CreateUnit_M2G>
	{
		protected override async ETTask Run(Scene scene, CreateUnit_G2M request, CreateUnit_M2G response, Action reply)
		{
			Unit unit = EntityFactory.CreateWithId<Unit,int>(scene,IdGenerater.Instance.GenerateId(), request.MapId);
			
			// unit添加到UnitComponet，添加MailBoxComponent
			unit.AddComponent<MailBoxComponent>();
			await unit.AddLocation();
			unit.AddComponent<UnitGateComponent, long>(request.GateSessionId);
			scene.GetComponent<UnitComponent>().Add(unit);
			
			response.UnitId = unit.Id;
			response.InstanceId = unit.InstanceId;
			reply();
		}
	}
}