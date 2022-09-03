using System;
using System.Collections.Generic;
using UnityEngine;
using MMOGame;
#if !NOT_UNITY
using Mirror;
#endif
namespace ET
{
    [ObjectSystem]
    public class MoveComponentDestroySystem : DestroySystem<MoveComponent>
    {
        public override void Destroy(MoveComponent self)
        {
            self.Clear();
        }
    }

    [ObjectSystem]
    public class MoveComponentAwakeSystem : AwakeSystem<MoveComponent>
    {
        public override void Awake(MoveComponent self)
        {
            self.StartTime = 0;
            self.StartPos = self.GetParent<Unit>().Position;
            self.NeedTime = 0;
            self.Targets.Clear();
            self.Speed = 0;
            self.TurnTime = 1;
        }
    }

    [ObjectSystem]
    public class MoveComponentUpdateSystem : UpdateSystem<MoveComponent>
    {
        public override void Update(MoveComponent self)
        {
            // 插值计算
            self.MoveForward();
        }
    }

    public static class MoveComponentSystem
    {
        public static void MoveForward(this MoveComponent self)
        {
            Unit unit = self.GetParent<Unit>();

            long moveTime = TimeHelper.ClientNow()- self.StartTime;

            if (moveTime <= 0) return;

            // 计算位置插值
            if (moveTime >= self.NeedTime)
            {
                unit.Position = self.Target;
                unit.Rotation = self.To; 
            }
            else
            {
                // 计算位置插值
                float amount = moveTime * 1f / self.NeedTime;
                if (amount > 0)
                {
                    Vector3 newPos = Vector3.Lerp(self.StartPos, self.Target, amount);
                    unit.Position = newPos;
                    if(unit.player!=null) unit.player.Position = unit.Position;
                }

                // 计算方向插值
                if (self.TurnTime > 0)
                {
                    amount = moveTime * 1f / self.TurnTime;
                    Quaternion q = Quaternion.Slerp(self.From, self.To, amount);
                    unit.Rotation = q;
                }
            }

#if !NOT_UNITY
            if(NetMgr.mapRoom.unitComponent.MyUnit == unit) return;
            
            unit.GameObject.transform.position = unit.Position;
            unit.GameObject.transform.rotation = unit.Rotation;
#endif
        }

        // 更新单个移动目标
        public static void MoveTarget(this MoveComponent self, UnitState unitState)
        {
            Unit unit = self.GetParent<Unit>();
            unit.MoveSpeed = self.baseMoveSpeed;
            unit.MoveState = unitState.MoveState;

            float distance = Vector3.Distance(unit.Position, unitState.Position);
            if (distance >15) unit.Position = unitState.Position;
            
            self.Target = unitState.Position;
            self.To = unitState.Rotation;
            self.Speed = self.baseMoveSpeed;

            self.StartMove();
        }


        private static void StartMove(this MoveComponent self)
        {
            Unit unit = self.GetParent<Unit>();

            self.BeginTime = TimeHelper.ClientNow();
            self.StartTime = self.BeginTime;

            // 插值的起始点要以unit的真实位置来算
            self.StartPos = unit.Position;

            float distance = Vector3.Distance(unit.Position, self.Target);

            self.NeedTime = (long) (distance / self.Speed * 1000);

            self.ShouldMove = true;
        }

        public static void Stop(this MoveComponent self, bool result = false)
        {
            self.Clear();
        }

        public static void Clear(this MoveComponent self)
        {
            self.StartTime = 0;
            //self.StartPos = Vector3.zero;
            self.BeginTime = 0;
            self.NeedTime = 0;
            self.Targets.Clear();
            self.Speed = 0;
            self.TurnTime = 0;
            self.ShouldMove = false;
        }
    }
}