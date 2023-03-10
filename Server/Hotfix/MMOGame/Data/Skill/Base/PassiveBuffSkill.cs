using UnityEngine;
/// 施放背运buff技能
using ET;
namespace MMOGame
{
    public class PassiveBuffSkill : BuffSkill
    {
        public override bool CheckTarget(RoleBase caster) { return false; }
        public override bool CheckDistance(RoleBase caster, int skillLevel, out Vector3 destination)
        {
            destination = caster.Position;
            return true;
        }
        public override void Apply(RoleBase caster,int damage, int skillLevel) {
            Buff buff = new Buff(this, skillLevel);
            bool hasBuff = caster.skillsComponent.HasPassiveBuff(buff);

            // 添加buff或者刷新已经存在的此种buff
            caster.skillsComponent.AddOrRefreshBuff(buff);

            // 向客户端发送buff技能消息
            // (这里没有传目标id,但最好是传,要以服务端当前的目标为准)
            // M2C_BuffSkill buffSkill = new M2C_BuffSkill();
            // buffSkill.UnitId = caster.Unit.Id;
            // buffSkill.SkillId = skillId;
            // buffSkill.BuffTime = -1;
            // buffSkill.State = caster.state;
            
            // // 广播技能消息
            // MapHelper.Broadcast(buffSkill,caster.Unit.Id);
        }
    }
}
