// #if !NOT_UNITY
// using MMOGame;
// using Mirror;

// namespace ET
// {
//     [LSF_MessageHandler(LSF_CmdHandlerType = LSF_DamageCmd.CmdType)]
//     public class LSF_DamageHandler : ALockStepStateFrameSyncMessageHandler<LSF_DamageCmd>
//     {
//         protected override async ETTask Run(Unit unit, LSF_DamageCmd cmd)
//         {
//             Log.Info($"造成伤害：{cmd.Damage}-----");
//             Mgr.RPG.RPGFinishSkill(unit.GameObject,cmd.State,cmd.SkillId,cmd.Damage);
//             await ETTask.CompletedTask;
//         }
//     }
// }
// #endif