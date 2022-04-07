using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using MMOGame;
using Mirror;
namespace ET
{
    public class CharacterMoveComponentAwakeSystem : AwakeSystem<CharacterMoveComponent>
    {
        public override void Awake(CharacterMoveComponent self)
        {
            self.Awake();
        }
    }

    public class CharacterMoveComponentUpdateSystem : UpdateSystem<CharacterMoveComponent>
    {
        public override void Update(CharacterMoveComponent self)
        {
            self.FixedUpdate();
        }
    }

    public class CharacterMoveComponent : Entity, IAwake,IUpdate, IDestroy
    {
        public enum MoveType
        {
            Move,
            PushedBack, //被击退
            Launched, // 被击飞
            Floated, //漂浮
            Sunk, //沉没
            Attract, // 吸引
        }

        public MoveType moveType;
        public Unit unit;

        public Vector3 targetPosition;
        public Vector3 startPosition;
        public float moveSpeed;
        public Vector3 moveDir;
        public Quaternion yEuler;
        public float yRotation;
        public long startTime;
        public long needTime;
        public long endTime;

        public Move targetMove;
        public byte route = 0; 
        public float rubberDistance = 1;
        public float epsilon = 0.1f;
        public float validSpeedTolerance = 0.2f;
        public float runSpeed = 3;
        public float swimSpeed = 2;
        public int rubbered = 0;


        public float baseMoveSpeed = 3f;// 这个应该从配置表里读

        public void Awake()
        {
            unit = GetParent<Unit>();
        }

        public void TryMove(Move target)
        {
            // 更新targetMove
            targetMove = target;
            
            // 获得新的移动速度
            // ...

            // 暂时使用baseMoveSpeed，实际上要加上buff,技能,装备,坐骑能产生的速度，这是一个变化的数值
            MoveTo(baseMoveSpeed);
        }

        public void MoveTo(float speed)
        {
            yRotation = targetMove.yRotation;
            yEuler = Quaternion.Euler(0,targetMove.yRotation,0);

            // 移动剧烈过大或过小都不应用新的移动位置
            float distance = Vector3.Distance(unit.Position, targetMove.position);
            if (distance < 0.02f || distance >15) return;

            startPosition = unit.Position;
            targetPosition = targetMove.position;
            moveSpeed = speed;
            
            // 计算移动到新位置需要的与结束的时间点
            startTime = TimeHelper.ClientNow();
            float time = distance / speed;
            needTime = (long)(time * 1000);
            endTime = startTime + needTime;
        }

        public void FixedUpdate()
        {
            long timeNow = TimeHelper.ClientNow();
            // 移动剧烈过大或过小都不应用新的移动位置
            float distance = Vector3.Distance(unit.Position, targetPosition);
            if (distance >15) return;

            // 目标move的位置与角度插值
            Quaternion rotation = Quaternion.Slerp(unit.Rotation, yEuler, Time.fixedDeltaTime * 15);

            float amount = (timeNow - startTime) * 1f / needTime;
            Vector3 position = Vector3.Lerp(startPosition, targetPosition,amount);

            // 调用CharacterMovement.RpcFixedMove
            Mgr.RPG.RPGStartMove(unit.GameObject,new Move(targetMove.state,position,
                                 rotation.eulerAngles.y,targetMove.nSpeed,targetMove.jumpLeg));
        }

    }
}
