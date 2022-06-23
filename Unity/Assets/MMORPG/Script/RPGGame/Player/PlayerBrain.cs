using UnityEngine;
using Mirror;

[CreateAssetMenu(menuName="uMMORPG Brain/Brains/Player", order=999)]
public class PlayerBrain : CommonBrain
{
    public bool continueCastAfterStunned = true;

    public static string brainState = "IDLE";


    public void RpcNetState(string state){
        brainState = state;
    }

    public override string UpdateState(Entity entity)
    {
        Player player = (Player)entity;
        return brainState;
    }

    public override void UpdateClient(Entity entity)
    {
        Player player = (Player)entity;

        if (player.state == "IDLE" || player.state == "MOVING")
        {
            if (player == Player.localPlayer)
            {
                // cancel action if escape key was pressed
                if (Input.GetKeyDown(player.cancelActionKey))
                {
                    player.CmdCancelAction();
                }

                
                // 释放命令时TryUse技能，如果还有些距离没有CmdUse,
                // 当角色靠近并进入攻击范围时,仍然可以通过CmdUse攻击目标
                if(player.useSkillWhenCloser != -1){
                    if (player.target!=null && player.CanAttack(player.target))
                    {
                        if (player.CanAttack(player.target))
                        {
                            float range = player.skillComponent.skills[player.useSkillWhenCloser].castRange * player.attackToMoveRangeRatio;
                            if (Utils.ClosestDistance(player, player.target) <= range)
                            {
                                // 然后停止移动，开始攻击
                                ((PlayerSkills)player.skillComponent).CmdUse(player.useSkillWhenCloser);
                                 // reset
                                player.useSkillWhenCloser = -1;
                            }
                            else
                            {
                                //Debug.Log("walking closer to target...");
                                Vector3 destination = Utils.ClosestPoint(player.target, player.transform.position);
                                player.movement.Navigate(destination, range);
                            }
                        }
                        // otherwise reset
                        else player.useSkillWhenCloser = -1;
                    }
                }
                
            }
        }
        else if (player.state == "CASTING")
        {
            // 保持面向目标
            if (player.target && player.movement.DoCombatLookAt())
                player.movement.LookAtY(player.target.transform.position);

            if (player.isLocalPlayer)
            {
                // 如果escape键被按下，取消操作
                if (Input.GetKeyDown(player.cancelActionKey)) player.CmdCancelAction();
            }
        }
        else if (player.state == "STUNNED")
        {
            if (player.isLocalPlayer)
            {
                // 如果escape键被按下，取消操作
                if (Input.GetKeyDown(player.cancelActionKey)) player.CmdCancelAction();
            }
        }
        else if (player.state == "TRADING") {}
        else if (player.state == "CRAFTING") {}
        else if (player.state == "DEAD") {}
        else Debug.LogError("invalid state:" + player.state);
    }

    void UseNextTargetIfAny(Player player)
    {
        if (player.nextTarget != null)
        {
            player.target = player.nextTarget;
            player.nextTarget = null;
        }
    }
}
