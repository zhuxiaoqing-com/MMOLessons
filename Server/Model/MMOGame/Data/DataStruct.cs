using System;
using UnityEngine;
using ET;
namespace MMOGame
{
    public struct Move
    {
        public StateInfo state;
        public int frame;
        public Vector3 position; 
        public float yRotation;
        public float nSpeed;
        public float jumpLeg;
        public Move(StateInfo state, int frame ,Vector3 position,
                     float yRotation,float nSpeed,float jumpLeg)
        {
            this.state = state;
            this.frame = frame;
            this.position = position;
            this.yRotation = yRotation;
            this.nSpeed = nSpeed;
            this.jumpLeg  = jumpLeg;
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

    public enum StateInfo: ushort
	{ IDLE = 0, RUNNING = 1, AIRBORNE = 2, SWIMMING = 3, MOUNTED = 4, MOUNTED_AIRBORNE = 5, MOUNTED_SWIMMING = 6, DEAD = 7, }
}