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
			Unit unit = EntityFactory.CreateWithId<Unit>(Game.Scene,IdGenerater.Instance.GenerateId());
			
			// unit添加到UnitComponet，添加MailBoxComponent
			await unit.AddComponent<MailBoxComponent>().AddLocation();
			scene.GetComponent<UnitComponent>().Add(unit);
			
			response.UnitId = unit.Id;
			reply();
		}
	}
}