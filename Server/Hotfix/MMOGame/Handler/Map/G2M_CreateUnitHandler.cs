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
            UnitComponent unitComponent = scene.GetComponent<UnitComponent>();

            // unit添加到UnitComponet
            Unit unit = unitComponent.AddChildWithId<Unit, int>(IdGenerater.Instance.GenerateId(), request.MapId);
			unit.CActorId = request.CActorId;

			// unit添加MailBoxComponent
			unit.AddComponent<MailBoxComponent>();
			await unit.AddLocation();
			
			response.UnitId = unit.Id;
			response.InstanceId = unit.InstanceId;
			reply();
		}
	}
}