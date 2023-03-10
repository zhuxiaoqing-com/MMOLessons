using UnityEngine;
/// 普通的近战攻击技能
using ET;
namespace MMOGame
{
    public class TargetDamageSkill : DamageSkill
    {
        public override bool CheckTarget(RoleBase caster)
        {
            // 目标存在, 存活, not self, 可攻击?
            return caster.target != null && caster.CanAttack(caster.target);
        }

        public override bool CheckDistance(RoleBase caster, int skillLevel, out Vector3 destination)
        {
            // 目标还在附近?
            if (caster.target != null)
            {
                destination = Utils.ClosestPoint(caster.target, caster.Position);
                return Utils.ClosestDistance(caster, caster.target) <= castRange.Get(skillLevel);
            }
            destination = caster.Position;
            return false;
        }

        public override void Apply(RoleBase caster,int skillId, int skillLevel)
        {
            // damage.Get(skillLevel)为技能等级基础伤害
            // d 为外传总伤害
            // c 为技能属性伤害
            int c = 0;
            if(attackType == AttackType.physical) c = c + physicalDamage;
            else c = c + magicDamage;

            // 造成基础伤害（装备属性形成）+ 技能伤害
            caster.combat.DealDamageAt(caster,
                                    attackType,
                                    out int d,
                                    skillValue.Get(skillLevel)+c,                      
                                    stunChance.Get(skillLevel),
                                    stunTime.Get(skillLevel));

            // 广播技能伤害消息
            SkillFinishCast_M2C msg = new SkillFinishCast_M2C{
                UnitId = caster.Unit.Id,
                // TargetUnitId = caster.target.Unit.Id,
                SkillId = skillId,
                State = caster.state,
                Damage = d,
            };
            
            MessageHelper.Broadcast(caster.Unit,msg);
        }
    }
}