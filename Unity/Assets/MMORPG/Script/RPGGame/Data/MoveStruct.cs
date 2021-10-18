using System;
using UnityEngine;
[Serializable]
public struct Move
{
    public MoveState state;
    public Vector3 position; 
    public float yRotation;
    public float nSpeed;
    public float jumpLeg;
    public Move(MoveState state, Vector3 position, 
                float yRotation,float nSpeed,float jumpLeg)
    {
        this.state = state;
        this.position = position;
        this.yRotation = yRotation;
        this.nSpeed = nSpeed;
        this.jumpLeg = jumpLeg;
    }
}
public enum MoveState : byte { IDLE, RUNNING, AIRBORNE, SWIMMING, MOUNTED, MOUNTED_AIRBORNE, MOUNTED_SWIMMING, DEAD }