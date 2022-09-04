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

    public class MoveComponent : Entity,IAwake,IDestroy,IUpdate
    {
#if !NOT_UNITY
        public Transform transform { get; set; }
#endif
        public Vector3 lastPosition { get; set; } = Vector3.zero;
		public Vector3 position { get; set; } = Vector3.zero;
		public Quaternion rotation { get; set; } = Quaternion.identity;
    
        private Unit unit;

        public void Awake()
        {
            unit = GetParent<Unit>();
        }

        public void Update()
		{
#if !NOT_UNITY
			position = transform.position;
#endif
            unit.Position = position;
            unit.Rotation = rotation;
		}

        public void MoveTo(UnitState unitState)
        {
            unit.MoveSpeed = unitState.MoveSpeed;
            unit.MoveState = unitState.MoveState;
            position = unitState.Position;
            rotation = unitState.Rotation;
#if !NOT_UNITY
			if (transform) {
                transform.DORotateQuaternion(rotation, 0.1f);
                transform.DOMove(position, 0.2f);
            }
#endif
        }

    }
}