// using System.Security.Cryptography;
// using UnityEngine;

// namespace ET
// {
//     [LSF_MessageHandler(LSF_CmdHandlerType = LSF_MoveCmd.CmdType)]
//     public class LSF_MoveCmdHandler : ALockStepStateFrameSyncMessageHandler<LSF_MoveCmd>
//     {
//         protected override async ETTask Run(Unit unit, LSF_MoveCmd cmd)
//         {            
//             MoveComponent moveComponent = unit.GetComponent<MoveComponent>();
            
//             Vector3 target = new Vector3(cmd.TargetPosX, cmd.TargetPosY, cmd.TargetPosZ);
//             Quaternion rotation = new Quaternion(cmd.RotA,cmd.RotB,cmd.RotC,cmd.RotW);
            
//             // >>>!! moveComponent更新移动目标点
//             moveComponent.MoveTarget(target,cmd.Speed,rotation);
//             Log.Info($"-------------move target {target}");
            
            
//             if (cmd.IsStopped) moveComponent.Stop(true);
                
//             await ETTask.CompletedTask;
//         }
//     }
// }