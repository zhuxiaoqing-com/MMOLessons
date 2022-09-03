using System;
using UnityEngine;
namespace MMOGame
{
    [Serializable]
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
    public enum MoveState: ushort
        { IDLE = 0, RUNNING = 1, AIRBORNE = 2, SWIMMING = 3, MOUNTED = 4, MOUNTED_AIRBORNE = 5, MOUNTED_SWIMMING = 6, DEAD = 7, }
}