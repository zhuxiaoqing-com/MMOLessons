using UnityEngine;

namespace ET
{
    [LSF_MessageHandler(LSF_CmdHandlerType = LSF_MoveCmd.CmdType)]
    public class LSF_MoveCmdHandler : ALockStepStateFrameSyncMessageHandler<LSF_MoveCmd>
    {
        protected override async ETTask Run(Unit unit, LSF_MoveCmd cmd)
        {            
            MoveComponent moveComponent = unit.GetComponent<MoveComponent>();
            if (cmd.IsMoveStartCmd)
            {
                Vector3 target = new Vector3(cmd.TargetPosX, cmd.TargetPosY, cmd.TargetPosZ);
                
                // >>>!! moveComponent更新移动目标点
                // 直接更新移动目标点
                moveComponent.MoveTarget(target,cmd.Speed,100);

            }
            
            if (cmd.IsStopped)
            {
                moveComponent.Stop(true);
                
            }
            
            await ETTask.CompletedTask;
        }
    }
}