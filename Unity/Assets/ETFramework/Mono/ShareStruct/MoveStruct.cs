using System;
using UnityEngine;
namespace MMOGame
{
    [Serializable]
    public struct Move
    {
        public StateInfo state;
        public Vector3 position; 
        public float yRotation;
        public float nSpeed;
        public float jumpLeg;
        public Move(StateInfo state, Vector3 position, 
                    float yRotation,float nSpeed,float jumpLeg)
        {
            this.state = state;
            this.position = position;
            this.yRotation = yRotation;
            this.nSpeed = nSpeed;
            this.jumpLeg = jumpLeg;
        }
    }
    public enum StateInfo: ushort
        { IDLE = 0, RUNNING = 1, AIRBORNE = 2, SWIMMING = 3, MOUNTED = 4, MOUNTED_AIRBORNE = 5, MOUNTED_SWIMMING = 6, DEAD = 7, }
}