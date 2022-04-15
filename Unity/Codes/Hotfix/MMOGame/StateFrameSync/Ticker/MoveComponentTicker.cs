using System.Diagnostics;
using ET.EventType;
using UnityEngine;

namespace ET
{
    public class MoveStop_LogicHandler : AEvent<EventType.MoveStop>
    {
        protected override async ETTask Run(MoveStop a)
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
            // if (entity.ShouldMove)
            // {
                entity.MoveForward(deltaTime, false);
            // }

        }

        public override void OnLSF_TickEnd(MoveComponent entity, uint frame, long deltaTime)
        {
            Unit unit = entity.GetParent<Unit>();

            LSF_Component lsfComponent = unit.room.GetComponent<LSF_Component>();

            LSF_MoveCmd lsfMoveCmd = ReferencePool.Acquire<LSF_MoveCmd>().Init(unit.Id) as LSF_MoveCmd;

            lsfMoveCmd.Speed = entity.Speed;
            lsfMoveCmd.TargetPosX = unit.Position.x;
            lsfMoveCmd.TargetPosY = unit.Position.y;
            lsfMoveCmd.TargetPosZ = unit.Position.z;

            lsfMoveCmd.RotA = unit.Rotation.x;
            lsfMoveCmd.RotB = unit.Rotation.y;
            lsfMoveCmd.RotC = unit.Rotation.z;
            lsfMoveCmd.RotW = unit.Rotation.w;

            lsfMoveCmd.IsMoveStartCmd = false;
            lsfMoveCmd.IsStopped = !entity.ShouldMove;
            lsfMoveCmd.Frame = lsfComponent.CurrentFrame;

            entity.HistroyMoveStates[lsfComponent.CurrentFrame] = lsfMoveCmd;

#if NOT_UNITY
            // 只有数据脏了才进行发送
            if(entity.lastMoveCmd==null) entity.lastMoveCmd = lsfMoveCmd;

            //bool dirty = !this.OnLSF_CheckConsistency(entity, lsfComponent.CurrentFrame - 1, lsfMoveCmd);
            bool result = lsfMoveCmd.CheckConsistency(entity.lastMoveCmd);
            Log.Info($">>>>>{result}|{entity.lastMoveCmd.TargetPosX}|{lsfMoveCmd.TargetPosX}");
            if(result) return;
            
            lsfComponent.AddCmdToSendQueue(lsfMoveCmd);
            entity.lastMoveCmd = lsfMoveCmd;
#endif
        }

        public override bool OnLSF_CheckConsistency(MoveComponent entity, uint frame, ALSF_Cmd stateToCompare)
        {
            LSF_MoveCmd serverMoveState = stateToCompare as LSF_MoveCmd;

            if (serverMoveState == null)
            {
                return true;
            }
            
            if (entity.HistroyMoveStates.TryGetValue(frame, out var histroyState))
            {
                bool result = serverMoveState.CheckConsistency(histroyState);
                stateToCompare.PassingConsistencyCheck = result;
                if (!result)
                {
                    // Log.Error(
                    //      $"---来自MoveComponent的不一致：服务端 {MongoHelper.ToJson(serverMoveState)}\n客户端：{MongoHelper.ToJson(histroyState)}");
                }
                else
                {
                    // Log.Error(
                    //     $"√√√来自MoveComponent的一致：服务端 {serverMoveState.Frame} X：{serverMoveState.PosX} Y: {serverMoveState.PosY} Z: {serverMoveState.PosZ}\n客户端：{frame} X：{histroyState.PosX} Y: {histroyState.PosY} Z: {histroyState.PosZ}");
                }

                return result;
            }
            
            return false;
        }

#if !NOT_UNITY
        

#endif

        
    }
}