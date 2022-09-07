using System;
using System.Collections;
using UnityEngine;
using MMOGame;
namespace PlatformCharacterController
{
    public class Movement : NetworkBehaviourNonAlloc
    {
        public LayerMask canStandInWaterCheckLayers = Physics.DefaultRaycastLayers; // 可站立在水中的层
        public float underwaterThreshold = 0.7f; 

        public MoveState state;
        [HideInInspector]public Animator animator;

        protected float MoveSpeed;
        protected Vector3 position;
        protected Quaternion rotation;
        
        protected float _gravity;
        protected bool _isGrounded;
        protected Vector3 _velocity;
        protected bool _jump;


        protected bool isGroundedWithinTolerance =>
            _isGrounded ;
        
        public virtual void ChangeSpeed(float speed){}

        public virtual bool IsMoving(){return  false;}

        public virtual void Navigate(Vector3 destination, float stoppingDistance){}

        public bool Running(){
            if (state == MoveState.RUNNING || state == MoveState.SWIMMING) 
                return true;
            return false;
        }

        public bool Idling(){
            if (state == MoveState.IDLE || state == MoveState.SWIMMINGIDLE) 
                return true;
            return false;
        }

        public bool Swiming(){
            if (state == MoveState.SWIMMING || state == MoveState.SWIMMINGIDLE) 
                return true;
            return false;
        }

        protected virtual void UpdateAnimations()
        { 
        }

        protected virtual MoveState UpdateState()
        {
            return MoveState.IDLE;   
        }
        
        public virtual void SetPosition(Vector3 pos)
        {
        }
    }
}