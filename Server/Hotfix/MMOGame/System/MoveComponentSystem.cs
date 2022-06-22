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
            self.StartPos = Vector3.zero;
            self.NeedTime = 0;
            self.Callback = null;
            self.Targets.Clear();
            self.Speed = 0;
            self.NextPointIndex = 0;
            self.TurnTime = 0;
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
                if (self.TurnTime > 0)
                {
                    unit.Rotation = self.To;
                }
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
            
            // 非本地unit，调用CharacterMovement.RpcFixedMove
            Mgr.RPG.RPGStartMove(unit.GameObject,new Move{
                position = unit.Position,
                yRotation = unit.Rotation.eulerAngles.y,
            });
#endif
        }

        // 更新单个移动目标
        public static bool MoveTarget(this MoveComponent self, Vector3 target, float speed, int turnTime = 0,
            bool isTurnHorizontal = false)
        {
            Unit unit = self.GetParent<Unit>();

            float distance = Vector3.Distance(unit.Position, target);
            if (distance >15) {
                unit.Position = target;
                return false;
            }

            self.IsTurnHorizontal = isTurnHorizontal;
            self.TurnTime = turnTime;
            self.Target = target;
            self.Speed = self.baseMoveSpeed;

            self.StartMove();
            return true;
        }


        private static void StartMove(this MoveComponent self)
        {
            Unit unit = self.GetParent<Unit>();

            self.BeginTime = TimeHelper.ClientNow();
            self.StartTime = self.BeginTime;

            // 插值的起始点要以unit的真实位置来算
            self.StartPos = unit.Position;

            Vector3 v = self.GetFaceV();
            float distance = v.magnitude;
            self.NeedTime = (long) (distance / self.Speed * 1000);

            if (self.TurnTime > 0)
            {
                // 要用unit的位置
                Vector3 faceV = self.GetFaceV();
                if (faceV.sqrMagnitude < 0.0001f)
                {
                    return;
                }

                self.From = unit.Rotation;

                if (self.IsTurnHorizontal)
                {
                    faceV.y = 0;
                }

                if (Math.Abs(faceV.x) > 0.01 || Math.Abs(faceV.z) > 0.01)
                {
                    self.To = Quaternion.LookRotation(faceV, Vector3.up);
                }

                return;
            }

            if (self.TurnTime == 0) // turn time == 0 立即转向
            {
                Vector3 faceV = self.GetFaceV();
                if (self.IsTurnHorizontal)
                {
                    faceV.y = 0;
                }

                if (Math.Abs(faceV.x) > 0.01 || Math.Abs(faceV.z) > 0.01)
                {
                    self.To = Quaternion.LookRotation(faceV, Vector3.up);
                    unit.Rotation = self.To;
                }
            }
            self.ShouldMove = true;
        }

        public static void Stop(this MoveComponent self, bool result = false)
        {
            self.Clear(result);
        }

        private static Vector3 GetFaceV(this MoveComponent self)
        {
            return self.Target - self.StartPos;
        }

        public static void Clear(this MoveComponent self, bool result = false)
        {
            self.StartTime = 0;
            self.StartPos = Vector3.zero;
            self.BeginTime = 0;
            self.NeedTime = 0;
            self.Targets.Clear();
            self.Speed = 0;
            self.NextPointIndex = 0;
            self.TurnTime = 0;
            self.IsTurnHorizontal = false;
            self.ShouldMove = false;

            if (self.Callback != null)
            {
                Action<bool> callback = self.Callback;
                self.Callback = null;
                callback.Invoke(result);
            }
        }
    }
}