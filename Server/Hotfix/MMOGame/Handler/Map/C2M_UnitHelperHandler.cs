using UnityEngine;
using ET;
namespace MMOGame
{
    public class C2M_UnitOperationHandler : AMActorLocationHandler<Unit, UnitOperation>
    {
        protected override async ETTask Run(Unit unit, UnitOperation message)
        {
            MoveComponent moveComponent = unit.GetComponent<MoveComponent>();
            
            Vector3 pos = new Vector3(message.X / 1000f, message.Y  / 1000f, message.Z  / 1000f);
            Quaternion rotation = new Quaternion(message.RotA,message.RotB,message.RotC,message.RotW);
            
            UnitState unitState = new UnitState{
                Position = pos,
                Rotation = rotation,
                MoveSpeed = message.MoveSpeed,
                MoveState = (MMOGame.MoveState)message.MoveState
            };

            // >>>!! moveComponent更新移动状态
            moveComponent.MoveTarget(unitState);
            Log.Info($"-------------move target {pos}");

            M2c_UnitOperation msg = new M2c_UnitOperation{
                X = pos.x,
                Y = pos.y,
                Z = pos.z,
                RotA = rotation.x,
                RotB = rotation.y,
                RotC = rotation.z,
                RotW = rotation.w,
                MoveSpeed = message.MoveSpeed,
                MoveState = message.MoveState,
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