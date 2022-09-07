using UnityEngine;
using GameFramework;
using GameFramework.Fsm;
using ProcedureOwner = GameFramework.Fsm.IFsm<Entity>;
using PlatformCharacterController;
using MMOGame;
public class EnemyMoveState : FsmState<Entity>, IReference
{
    private Entity m_Owner;
    private Movement m_movement;

    private MoveState state;

    protected override void OnInit(ProcedureOwner fsm)
    {
        base.OnInit(fsm);
        m_Owner = fsm.Owner;
        m_movement = m_Owner.movement;
    }

    protected override void OnEnter(ProcedureOwner fsm)
    {
        base.OnEnter(fsm);
    }

    protected override void OnUpdate(ProcedureOwner fsm, float elapseSeconds, float realElapseSeconds)
    {
        base.OnUpdate(fsm, elapseSeconds, realElapseSeconds);
        state = m_movement.state;

        if (m_movement.Idling())
        {
            //切换回空闲状态
            ChangeState<EnemyIdleState>(fsm);
        }

        if(m_movement.Swiming()){

        }
    }

    protected override void OnLeave(ProcedureOwner fsm, bool isShutdown)
    {
        base.OnLeave(fsm, isShutdown);
        m_Owner = null;
        m_movement = null;
    }

    protected override void OnDestroy(ProcedureOwner fsm)
    {
        base.OnDestroy(fsm);
    }

    public static EnemyMoveState Create()
    {
        EnemyMoveState state = ReferencePool.Acquire<EnemyMoveState>();
        return state;
    }

    public void Clear()
    {
        m_Owner = null;
        m_movement = null;
    }
}