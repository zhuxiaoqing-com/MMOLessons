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
    public class MoveComponent : Entity,IAwake,IDestroy,IUpdate
    {
#if !NOT_UNITY
        public Transform transform { get; set; }
#endif
        public Vector3 lastPosition { get; set; } = Vector3.zero;
		public Vector3 position { get; set; } = Vector3.zero;
		public Quaternion rotation { get; set; } = Quaternion.identity;
    
        public Unit unit { get; set; }

        public bool IsMoving
        {
            get { return unit.MoveSpeed!=0?true:false;}
        }
    }
}