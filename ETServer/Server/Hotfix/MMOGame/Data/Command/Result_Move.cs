using System;
using System.Collections.Generic;
using ET;
using UnityEngine;

namespace MMOGame
{

    public class Result_Move : ICommandResult
    {
        public List<Vector3> Path; 
        public long unitId;
        public int frame;
        public StateInfo state;
        public Vector3 movePosition; 
        public float yRotation;
        public float nSpeed;
        public float jumpLeg;
    }
}
