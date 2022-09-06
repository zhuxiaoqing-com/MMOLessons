using System;
using System.Collections;
using UnityEngine;
using MMOGame;
namespace PlatformCharacterController
{
    public abstract class MovementState : MonoBehaviour
    {
        public LayerMask canStandInWaterCheckLayers = Physics.DefaultRaycastLayers; // 可站立在水中的层
        public float underwaterThreshold = 0.7f; 
        
        protected float _gravity;
        protected bool _isGrounded;
        protected Vector3 _velocity;

        protected bool _jump;

        protected bool _isSliding;
        protected bool _isMoving;

        protected bool isGroundedWithinTolerance =>
            _isGrounded ;
        
        protected CharacterController _controller;

        protected SwimmingController _swimmingController;

        public abstract void ChangeSpeed(float speed);

        public abstract bool IsMoving();

        public abstract void Navigate(Vector3 destination, float stoppingDistance);

        
        protected bool EventDied()
        {
            //return health.current == 0;
            return false;
        }

        protected bool EventJumpRequested()
        {
            return isGroundedWithinTolerance && _jump;
        }

        protected bool EventFalling()
        {
            return !isGroundedWithinTolerance;
        }

        protected bool EventLanded()
        {
            return _isGrounded;
        }

        public bool EventUnderWater()
        {
            // Collider waterCollider = _swimmingController.waterCollider;
            // if (_swimmingController!=null && waterCollider != null)

            if (_swimmingController == null) return false;
            if (_swimmingController.waterCollider == null) return false;
            Collider waterCollider = _swimmingController.waterCollider;
           
            // 从水底到玩家位置的光线投射
            Vector3 origin = new Vector3(transform.position.x,
                                        waterCollider.bounds.max.y,
                                        transform.position.z);
            float distance = _controller.height * underwaterThreshold;
            Debug.DrawLine(origin, origin + Vector3.down * distance, Color.cyan);

            // 如果光线投射没有击中任何东西就在水下
            return !Utils.RaycastWithout(origin, Vector3.down, out RaycastHit hit, distance, gameObject, canStandInWaterCheckLayers);
            
        }
    }
}