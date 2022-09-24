using System;
using System.Collections.Generic;
using UnityEngine;

public partial class Boss : Entity
{
    /// <summary>
    /// 角色职业图标
    /// </summary>
    public Sprite classIcon; 
    /// <summary>
    /// 角色头像
    /// </summary>
    public Sprite portraitIcon;

    // death /////////////////////////////////////////////////////////////
    /// -><summary><c>OnDeath</c> Boss死亡时调用的方法，重写了基类方法。</summary>
    public override void OnDeath()
    {
        //调用基类方法
        base.OnDeath();
        //输出自己的死亡宣言
        Debug.Log("你不可能战胜我，我已经侵蚀你的灵魂，你将永远成为我的奴隶，哈哈哈...");
    }

    public override void UpdateClient()
    {
        
    }

    // interaction /////////////////////////////////////////////////////////////
    protected override void OnInteract()
    {
        
        // 是否可被攻击
        if (Player.localPlayer.CanAttack(this) && Player.localPlayer.skillComponent.skills.Count > 0)
        {
            // 使用技能
            ((PlayerSkills)Player.localPlayer.skillComponent).TryUse(0);
        }
        // 否则只是寻路走过去
        else
        {
            Vector3 destination = Utils.ClosestPoint(this, Player.localPlayer.transform.position);
            Player.localPlayer.movement.Navigate(destination, Player.localPlayer.interactionRange);
        }
        
    }

    protected override void AddFsmState()
    {
        StateList.Add(EnemyMoveState.Create());
        StateList.Add(EnemyIdleState.Create());
    }

    protected override void StartFsm(){
        Fsm.Start<EnemyIdleState>();
    }
}
