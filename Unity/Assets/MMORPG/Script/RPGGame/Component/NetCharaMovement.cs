using System;
using System.Collections.Generic;
using UnityEngine;
using Controller2k;
using MMOGame;
using Mirror;
[RequireComponent(typeof(AudioSource))]
public class NetCharaMovement : NetworkBehaviourNonAlloc
{
    public Animator animator;

    public MoveState state = MoveState.IDLE;

	public float speedDampTime = 0.1f;

    public float swimSpeed = 4;

    private Vector3 position;
    private Quaternion rotation;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // 角色动画更新
        UpdateAnimations();
    }

    void UpdateAnimations()
    {
        // 将动画参数应用于所有动画，角色使用了多个蒙皮网格的装备道具。
        foreach (Animator animator in GetComponentsInChildren<Animator>())
        {
            animator.SetBool("Running", Runing());
            
            if (state == MoveState.JUMP)
                animator.SetTrigger("Jump");

            animator.SetBool("Swimming", Swiming());
            
        }
    }

    bool Runing(){
        if (state == MoveState.RUNNING || state == MoveState.SWIMMING) 
            return true;
        return false;
    }

    bool Swiming(){
        if (state == MoveState.SWIMMING || state == MoveState.SWIMMINGIDLE) 
            return true;
        return false;
    }

    public void RpcSyncUnitState(UnitState UnitState)
    {
        state = UnitState.MoveState;
        position = UnitState.Position;
        rotation = UnitState.Rotation;
        MoveSpeed = UnitState.MoveSpeed;
    }

    bool _isMoving = false;
    public bool IsMoving
    {
        get { return _isMoving; }
        set { _isMoving = value; }
    }

    float _moveSpeed = 0;
    public float MoveSpeed
    {
        get { return _moveSpeed; }
        set { _moveSpeed = value; }
    }

    void PlayLandingSound()
    {
        // feetAudio.clip = landSound;
        // feetAudio.Play();
        // nextStep = stepCycle + .5f;
    }

    void PlayJumpSound()
    {
        // feetAudio.clip = jumpSound;
        // feetAudio.Play();
    }

    void PlayFootStepAudio()
    {
        // do we have any footstep sounds?
        //...
    }
}