// using MMOGame;
// #if !NOT_UNITY
// using Mirror;
// #endif
// namespace ET
// {
//     [LSF_MessageHandler(LSF_CmdHandlerType = LSF_AttackCmd.CmdType)]
//     public class LSF_AttackHandler : ALockStepStateFrameSyncMessageHandler<LSF_AttackCmd>
//     {
//         protected override async ETTask Run(Unit unit, LSF_AttackCmd cmd)
//         {
// #if NOT_UNITY
//             PlayerSkillsComponent skillsComponent = unit.player.GetComponent<PlayerSkillsComponent>();
//             int index = skillsComponent.GetSkillIndexById(cmd.SkillId);

//             if(skillsComponent.CheckCanUse(index)) 
//             {
//                 skillsComponent.TryUse(index);

//                 // 判断是否活着
//                 if (skillsComponent.health.current > 0)
//                 {
//                     MMOGame.Entity entity = skillsComponent.GetParent<MMOGame.Entity>();
//                     cmd.TargetId = entity.target.GetComponent<NetworkIdentity>().netId;
//                     cmd.State = entity.state;
//                 }
//                 // 对于客户端发来的每一条指令，都要进行一次广播，因为多人模式需要进行同步，
//                 LSF_Component lsfComponent = unit.room.GetComponent<LSF_Component>();
//                 lsfComponent.AddCmdToSendQueue(cmd);

//             }
// #else
//             Mgr.RPG.RPGStartSkill(unit.GameObject,cmd.State,cmd.SkillId);
// #endif
//             await ETTask.CompletedTask;
//         }
//     }
// }