// #if !NOT_UNITY
// using MMOGame;
// using Mirror;

// namespace ET
// {
//     [LSF_MessageHandler(LSF_CmdHandlerType = LSF_SynStateCmd.CmdType)]
//     public class LSF_SynStateHandler : ALockStepStateFrameSyncMessageHandler<LSF_SynStateCmd>
//     {
//         protected override async ETTask Run(Unit unit, LSF_SynStateCmd cmd)
//         {
//             Log.Info($"同步状态：{cmd.State}-----");
//             Mgr.RPG.RPGSynState(unit.GameObject,cmd.State);
//             await ETTask.CompletedTask;
//         }
//     }
// }
// #endif