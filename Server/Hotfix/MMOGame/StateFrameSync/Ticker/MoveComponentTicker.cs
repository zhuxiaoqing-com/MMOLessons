using System.Diagnostics;
using ET.EventType;
using UnityEngine;

namespace ET
{
    public class MoveStop_LogicHandler : AEvent<EventType.MoveStop>
    {
        protected override void Run(EventType.MoveStop args)
        {
            RunAsync(args).Coroutine();
        }

        protected async ETTask RunAsync(EventType.MoveStop a)
        {
            // a.Unit.GetComponent<StackFsmComponent>().RemoveState(StateTypes.Run);
            await ETTask.CompletedTask;
        }
    }

    [LSF_Tickable(EntityType = typeof(MoveComponent))]
    public class MoveComponentTicker : ALSF_TickHandler<MoveComponent>
    {
        public override void OnLSF_Tick(MoveComponent entity, uint currentFrame, long deltaTime)
        {
                
        }

        public override void OnLSF_TickEnd(MoveComponent self, uint frame, long deltaTime)
        {
            Unit unit = self.GetParent<Unit>();

            LSF_Component lsfComponent = unit.room.GetComponent<LSF_Component>();

            LSF_MoveCmd lsfMoveCmd = ReferencePool.Acquire<LSF_MoveCmd>().Init(unit.Id) as LSF_MoveCmd;

            lsfMoveCmd.Speed = self.Speed;
            lsfMoveCmd.TargetPosX = unit.Position.x;
            lsfMoveCmd.TargetPosY = unit.Position.y;
            lsfMoveCmd.TargetPosZ = unit.Position.z;

            lsfMoveCmd.RotA = unit.Rotation.x;
            lsfMoveCmd.RotB = unit.Rotation.y;
            lsfMoveCmd.RotC = unit.Rotation.z;
            lsfMoveCmd.RotW = unit.Rotation.w;

            lsfMoveCmd.IsMoveStartCmd = false;
            lsfMoveCmd.IsStopped = !self.ShouldMove;
            lsfMoveCmd.Frame = lsfComponent.CurrentFrame;

            // 组件中存状态历史，可在用于一致性检查后清除
            self.HistroyMoveStates[lsfComponent.CurrentFrame] = lsfMoveCmd;

#if NOT_UNITY
            // 只有数据脏了才进行发送
            bool result = this.OnLSF_CheckConsistency(self,lsfComponent.CurrentFrame - 1, lsfMoveCmd);
            self.HistroyMoveStates.Remove(lsfComponent.CurrentFrame - 1);
            
            if(result) return;

            Log.Info($">>>>>{result}|X:{lsfMoveCmd.TargetPosX}");
            lsfComponent.AddCmdToSendQueue(lsfMoveCmd);
#endif
        }

        public override bool OnLSF_CheckConsistency(MoveComponent entity, uint frame, ALSF_Cmd stateToCompare)
        {
            LSF_MoveCmd serverMoveState = stateToCompare as LSF_MoveCmd;

            if (serverMoveState == null) return true;
            
            if (entity.HistroyMoveStates.TryGetValue(frame, out var histroyState))
            {
                bool result = serverMoveState.CheckConsistency(histroyState);
                stateToCompare.PassingConsistencyCheck = result;
                return result;
            }
            
            return false;
        }
        
    }
}