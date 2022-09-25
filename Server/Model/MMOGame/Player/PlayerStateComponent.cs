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

        public bool EventAggro(Entity entity) =>
            entity.target != null && entity.target.health.current > 0;

        public bool EventDied(Entity entity) =>
            entity.health.current == 0;

        public bool EventMoveEnd(Entity entity) =>
            entity.state == "MOVING" && !entity.movement.IsMoving;

        public bool EventMoveStart(Entity entity) =>
            entity.state != "MOVING" && entity.movement.IsMoving;

        public bool EventSkillFinished(Entity entity) =>
            0 <= entity.skillsComponent.currentSkill && entity.skillsComponent.currentSkill < entity.skillsComponent.skills.Count &&
            entity.skillsComponent.skills[entity.skillsComponent.currentSkill].CastTimeRemaining() == 0;

        public bool EventSkillRequest(Entity entity) =>
            0 <= entity.skillsComponent.currentSkill && entity.skillsComponent.currentSkill < entity.skillsComponent.skills.Count;


        public bool EventTargetDied(Entity entity) =>
            entity.target != null && entity.target.health.current == 0;

        public bool EventTargetDisappeared(Entity entity) =>
            entity.target == null;
            
        public bool EventTargetTooFarToAttack(Entity entity) =>
            entity.target != null &&
            0 <= entity.skillsComponent.currentSkill && entity.skillsComponent.currentSkill < entity.skillsComponent.skills.Count &&
            !entity.skillsComponent.CastCheckDistance(entity.skillsComponent.skills[entity.skillsComponent.currentSkill], out Vector3 destination);
    }
}