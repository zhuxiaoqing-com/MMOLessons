using UnityEngine;
using ET;
namespace MMOGame
{
    public class PlayerStateComponent : ET.Entity, IUpdate
    {
        public bool continueCastAfterStunned = true;

        // events //////////////////////////////////////////////////////////////////
        public bool EventCancelAction(Player player)
        {
            bool result = player.cancelActionRequested;
            player.cancelActionRequested = false; // reset
            return result;
        }
        public bool EventRespawn(Player player)
        {
            bool result = player.respawnRequested;
            player.respawnRequested = false; // reset
            return result;
        }

        public void UseNextTargetIfAny(Player player)
        {
            if (player.nextTarget != null)
            {
                player.target = player.nextTarget;
                player.nextTarget = null;
            }
        }

        public bool EventAggro(RoleBase entity) =>
            entity.target != null && entity.target.health.current > 0;

        public bool EventDied(RoleBase entity) =>
            entity.health.current == 0;

        public bool EventMoveEnd(RoleBase entity) =>
            entity.state == "MOVING" && !entity.movement.IsMoving;

        public bool EventMoveStart(RoleBase entity) =>
            entity.state != "MOVING" && entity.movement.IsMoving;

        public bool EventSkillFinished(RoleBase entity) =>
            0 <= entity.skillsComponent.currentSkill && entity.skillsComponent.currentSkill < entity.skillsComponent.skills.Count &&
            entity.skillsComponent.skills[entity.skillsComponent.currentSkill].CastTimeRemaining() == 0;

        public bool EventSkillRequest(RoleBase entity) =>
            0 <= entity.skillsComponent.currentSkill && entity.skillsComponent.currentSkill < entity.skillsComponent.skills.Count;


        public bool EventTargetDied(RoleBase entity) =>
            entity.target != null && entity.target.health.current == 0;

        public bool EventTargetDisappeared(RoleBase entity) =>
            entity.target == null;
            
        public bool EventTargetTooFarToAttack(RoleBase entity) =>
            entity.target != null &&
            0 <= entity.skillsComponent.currentSkill && entity.skillsComponent.currentSkill < entity.skillsComponent.skills.Count &&
            !entity.skillsComponent.CastCheckDistance(entity.skillsComponent.skills[entity.skillsComponent.currentSkill], out Vector3 destination);
    }
}