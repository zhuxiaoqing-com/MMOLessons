using UnityEngine;
using ET;
using Mirror;
namespace MMOGame
{
	[MessageHandler]
	public class M2C_SkillStartCastHandler : AMHandler<SkillStartCast_M2C>
	{
		protected override void Run(Session session, SkillStartCast_M2C message)
		{
			RunAsync(session,message).Coroutine();
		}
		protected async ETTask RunAsync(Session session, SkillStartCast_M2C message)
		{	
			Unit unit = NetMgr.mapRoom.Get(message.UnitId);

            Mgr.RPG.RpcStartSkill(unit.GameObject,message.State,message.SkillId);

			await ETTask.CompletedTask;
		}
	}

    [MessageHandler]
	public class M2C_SkillFinishCastHandler : AMHandler<SkillFinishCast_M2C>
	{
		protected override void Run(Session session, SkillFinishCast_M2C message)
		{
			RunAsync(session,message).Coroutine();
		}
		protected async ETTask RunAsync(Session session, SkillFinishCast_M2C message)
		{	
			Unit unit = NetMgr.mapRoom.Get(message.UnitId);

            Log.Info($"造成伤害：{message.Damage}-----");
            Mgr.RPG.RpcFinishSkill(unit.GameObject,message.State,message.SkillId,message.Damage);

			await ETTask.CompletedTask;
		}
	}

    [MessageHandler]
	public class M2C_SyncSkillStateHandler : AMHandler<SyncSkillState_M2C>
	{
		protected override void Run(Session session, SyncSkillState_M2C message)
		{
			RunAsync(session,message).Coroutine();
		}
		protected async ETTask RunAsync(Session session, SyncSkillState_M2C message)
		{	
			Unit unit = NetMgr.mapRoom.Get(message.UnitId);

            if(unit == null || unit.GameObject == null ) return;

            // Log.Info($"同步玩家角色状态：{message.State}-----");
            Mgr.RPG.RpcSyncPlayerState(unit.GameObject,message.State);

			await ETTask.CompletedTask;
		}
	}
}
