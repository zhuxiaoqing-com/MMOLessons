using UnityEngine;
using ET;
using Mirror;
namespace MMOGame
{
	[MessageHandler]
	public class C2M_UnitOperationHandler : AMHandler<M2c_UnitOperation>
	{
		protected override void Run(Session session, M2c_UnitOperation message)
		{
			RunAsync(session,message).Coroutine();
		}
		protected async ETTask RunAsync(Session session, M2c_UnitOperation message)
		{	
			Unit unit = NetMgr.mapRoom.Get(message.UnitId);
            if(unit !=null)
            {
                MoveComponent moveComponent = unit.GetComponent<MoveComponent>();
                
                Vector3 pos = new Vector3(message.X, message.Y, message.Z);
                Quaternion rotation = new Quaternion(message.RotA,message.RotB,message.RotC,message.RotW);

                UnitState unitState = new UnitState{
                    Position = pos,
                    Rotation = rotation,
                    MoveSpeed = message.MoveSpeed,
                    MoveState = (MMOGame.MoveState)message.MoveState
                };

                // >>>!! 网络角色unitState同步到NetCharaMovement
                Mgr.RPG.RpcSyncUnitState(unit.GameObject,unitState);
                
                // >>>!! moveComponent更新移动状态
                moveComponent.MoveTo(unitState);
                Log.Info($"-------------move target {pos}");
            }
			await ETTask.CompletedTask;
		}
	}

    [MessageHandler]
	public class M2C_CreateUnitsHandler : AMHandler<CreateUnits_M2C>
	{
		protected override void Run(Session session, CreateUnits_M2C message)
		{
			RunAsync(session,message).Coroutine();
		}
		protected async ETTask RunAsync(Session session, CreateUnits_M2C message)
		{	
			// 将unit添加到地图房间
			foreach (Unit_Info unitInfo in message.Units)
			{
				CharacterHelper.OtherCharacterToScene(unitInfo).Coroutine();
			}
			
			await ETTask.CompletedTask;
		}
	}

    [MessageHandler]
	public class M2C_RemoveUnitsHandler : AMHandler<RemoveUnits_M2C>
	{
		protected override void Run(Session session, RemoveUnits_M2C message)
		{
			RunAsync(session,message).Coroutine();
		}
		protected async ETTask RunAsync(Session session, RemoveUnits_M2C message)
		{	
            // 将unit从地图房间移除
			foreach (long unitId in message.Units)
			{
				CharacterHelper.UnitLeaveScene(unitId).Coroutine();
			}
			
			await ETTask.CompletedTask;
		}
	}
}
