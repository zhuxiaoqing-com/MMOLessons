using UnityEngine;

namespace ET
{
    [LSF_MessageHandler(LSF_CmdHandlerType = LSF_MoveCmd.CmdType)]
    public class LSF_MoveCmdHandler : ALockStepStateFrameSyncMessageHandler<LSF_MoveCmd>
    {
        protected override async ETTask Run(Unit unit, LSF_MoveCmd cmd)
        {
            Vector3 pos = new Vector3(cmd.PosX, cmd.PosY, cmd.PosZ);
            Quaternion rotation = new Quaternion(cmd.RotA, cmd.RotB, cmd.RotC, cmd.RotW);
            unit.Position = pos;
            unit.Rotation = rotation;

            // MoveComponent moveComponent = unit.GetComponent<MoveComponent>();
            
            await ETTask.CompletedTask;
        }
    }
}