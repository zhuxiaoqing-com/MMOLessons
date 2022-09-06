using System;
using UnityEngine;
using ET;
namespace MMOGame
{
    public struct UnitState
    {
        public MoveState MoveState;
        public Vector3 Position; 
        public Quaternion Rotation;
        public float MoveSpeed;
        public UnitState(MoveState state, Vector3 position, 
                    Quaternion rotation,float speed)
        {
            this.MoveState = state;
            this.Position = position;
            this.Rotation = rotation;
            this.MoveSpeed = speed;
        }
    }

    
    public struct SkillInfo {
        public string name{get;set;}
        public int skillId{get;set;}
        public float distance {get;set;}
        public int level {get;set;}
        public float castTime {get;set;}
        public float cooldown {get;set;}
    }

    public enum MoveState: ushort
	{ IDLE = 0, RUNNING = 1, AIRBORNE = 2, SWIMMING = 3, JUMP = 4 , SWIMMINGIDLE = 5 , MOUNTED = 6, MOUNTED_AIRBORNE = 7, MOUNTED_SWIMMING = 8, DEAD = 9, }
}