using UnityEngine;
using ET;
using Mirror;
namespace MMOGame
{
	[MessageHandler]
	public class M2C_SelectTargetHandler : AMHandler<SelectTarget_M2C>
	{
		protected override void Run(Session session, SelectTarget_M2C message)
		{
			RunAsync(session,message).Coroutine();
		}
		protected async ETTask RunAsync(Session session, SelectTarget_M2C message)
		{	
			Unit unit = NetMgr.mapRoom.Get(message.UnitId);

            if (unit != null && unit != unit.GetParent<UnitComponent>().MyUnit)
			{
                Mgr.RPG.RPGSelTarget(unit.GameObject,message.TargetNetId);
            }

			await ETTask.CompletedTask;
		}
	}
}
