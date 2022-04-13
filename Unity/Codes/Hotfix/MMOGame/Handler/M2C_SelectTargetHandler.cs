using UnityEngine;
using ET;
using Mirror;
namespace MMOGame
{
	[MessageHandler]
	public class M2C_SelectTargetHandler : AMHandler<SelectTarget_M2C>
	{
		protected override async ETTask Run(Session session, SelectTarget_M2C message)
		{	
			Unit unit = NetMgr.roomMgr.mapRoom.Get(message.UnitId);

            if (unit != null && unit != unit.GetParent<UnitComponent>().MyUnit)
			{
                Mgr.RPG.RPGSelTarget(unit.GameObject,message.TargetNetId);
            }

			await ETTask.CompletedTask;
		}
	}
}
