using System;
using System.Net;
using ET;
namespace MMOGame
{
	[ActorMessageHandler]
	public class C2M_ExitMapHandler : AMActorLocationRpcHandler<Unit, ExitMap_C2M, ExitMap_M2C>
	{
		protected override async ETTask Run(Unit unit, ExitMap_C2M request, ExitMap_M2C response, Action reply)
		{
            Scene scene = unit.DomainScene();

            // 重置网关user的ActorID
			var actorSender = ActorMessageSenderComponent.Instance;
			actorSender.Send(unit.GActorId,new ExitMap_M2G());

			// 删除unit,让其它进程发送过来的消息找不到actor
			Game.EventSystem.Remove(unit.Id);

			// 从UnitComponent删除unit
			scene.GetComponent<UnitComponent>().Remove(unit.Id);

            // 将unit除出地图房间
			RoomComponent roomComponent = scene.GetComponent<RoomComponent>();
			Room room = roomComponent.GetMapRoom(7001); // 暂时用黎明镇的地图编号
			room.Remove(unit); 

			// 从PlayerComponent删除player
			Player player = unit.player;
			scene.GetComponent<PlayerComponent>().Remove(player.Id);
			
			response.Message = $"unit离开地图--------";
			reply();
			
			await ETTask.CompletedTask;
		}
	}
}