using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

using ET;
namespace MMOGame
{

    public class Input_Move : ICommandInput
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
