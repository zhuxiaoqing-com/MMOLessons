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
                
                Vector3 target = new Vector3(message.X / 100f, message.Y / 100f, message.Z / 100f);
                Quaternion rotation = new Quaternion(message.RotA,message.RotB,message.RotC,message.RotW);

                // >>>!! moveComponent更新移动目标点
                moveComponent.MoveTarget(target,message.Speed,rotation);
                Log.Info($"-------------move target {target}");
            }
			await ETTask.CompletedTask;
		}
	}
}
