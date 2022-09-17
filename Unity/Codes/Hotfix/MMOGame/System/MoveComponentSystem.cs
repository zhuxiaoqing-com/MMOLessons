using System;
using System.Collections.Generic;
using UnityEngine;
using MMOGame;
#if !NOT_UNITY
using Mirror;
using DG.Tweening;
#endif
namespace ET
{
    [ObjectSystem]
    public class MoveComponentAwakeSystem : AwakeSystem<MoveComponent>
    {
        public override void Awake(MoveComponent self)
        {
            self.Awake();
        }
    }

    [ObjectSystem]
    public class MoveComponentUpdateSystem : UpdateSystem<MoveComponent>
    {
        public override void Update(MoveComponent self)
        {
            // 插值计算
            self.Update();
        }
    }

    public static class MoveComponentSystem
    {
        public static void Awake(this MoveComponent self)
        {
            self.unit = self.GetParent<Unit>();
        }

        public static void Update(this MoveComponent self)
		{
#if !NOT_UNITY
			self.position = self.transform.position;
            self.rotation = self.transform.rotation;
#endif
            self.unit.Position = self.position;
            self.unit.Rotation = self.rotation;
#if NOT_UNITY
            if(self.unit.player!=null) self.unit.player.Position = self.unit.Position;
#endif
		}

        public static void MoveTo(this MoveComponent self, UnitState unitState)
        {
            self.unit.MoveSpeed = unitState.MoveSpeed;
            self.unit.MoveState = unitState.MoveState;
            self.position = unitState.Position;
            self.rotation = unitState.Rotation;
#if !NOT_UNITY
			if (self.transform) {
                self.transform.DORotateQuaternion(self.rotation, 0.1f);
                self.transform.DOMove(self.position, 0.2f);
            }
#endif
        }
    }
}