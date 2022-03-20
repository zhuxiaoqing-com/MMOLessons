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
			UnitComponent unitCom = NetMgr.zoneScene.GetComponent<UnitComponent>();
			Unit unit = unitCom.Get(message.UnitId);

            if (unit != null && unit != unitCom.MyUnit)
			{
                Mgr.RPG.RPGSelTarget(unit.GameObject,message.TargetNetId);
            }

			await ETTask.CompletedTask;
		}
	}
}
