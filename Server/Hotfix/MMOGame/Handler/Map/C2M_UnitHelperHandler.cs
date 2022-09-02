using UnityEngine;
using ET;
namespace MMOGame
{
    public class C2M_UnitOperationHandler : AMActorLocationHandler<Unit, UnitOperation>
    {
        protected override async ETTask Run(Unit unit, UnitOperation message)
        {
            MoveComponent moveComponent = unit.GetComponent<MoveComponent>();
            
            Vector3 target = new Vector3(message.X / 100f, message.Y  / 100f, message.Z  / 100f);
            Quaternion rotation = new Quaternion(message.RotA,message.RotB,message.RotC,message.RotW);
            
            // >>>!! moveComponent更新移动目标点
            moveComponent.MoveTarget(target,message.Speed,rotation);
            Log.Info($"-------------move target {target}");

            M2c_UnitOperation msg = new M2c_UnitOperation{
                X = message.X,
                Y = message.Y,
                Z = message.Z,
                RotA = rotation.x,
                RotB = rotation.y,
                RotC = rotation.z,
                RotW = rotation.w,
                Speed = message.Speed,
                UnitId = unit.Id
            };

            MessageHelper.BroadcastToOther(unit,msg);  

            await ETTask.CompletedTask;
        }
    }

    public class G2M_SessionDisconnectHandler : AMActorLocationHandler<Unit, G2M_SessionDisconnect>
	{
		 protected override async ETTask Run(Unit unit, G2M_SessionDisconnect request)
         {
            Scene scene = unit.DomainScene();

            // 删除unit,让其它进程发送过来的消息找不到actor
			Game.EventSystem.Remove(unit.Id);

            // 将unit除出地图房间
			RoomManagerComponent roomComponent = scene.GetComponent<RoomManagerComponent>();
			Room room = unit.room;
			room.Remove(unit); 

			// 从PlayerComponent删除player
			Player player = unit.player;
			room.playerComponent.Remove(player.Id);

			// 清除子对象与添加的组件
			unit.Dispose();

		    await ETTask.CompletedTask;
         }
	}
}