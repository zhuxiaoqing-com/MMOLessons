// 背动技能
using UnityEngine;
using Mirror;

[CreateAssetMenu(menuName="uMMORPG Skill/Passive Buff Skill", order=999)]
public class PassiveBuffSkill : BuffSkill
{
    public override bool CheckTarget(Entity caster) { return false; }
    public override bool CheckDistance(Entity caster, int skillLevel, out Vector3 destination)
    {
        destination = caster.transform.position;
        return true;
    }
    public override void Apply(Entity caster,int damage, int skillLevel) {
        Buff buff = new Buff(this, skillLevel);
        bool hasBuff = caster.skillComponent.HasPassiveBuff(buff);

        // 添加buff或者刷新已经存在的此种buff
        caster.skillComponent.AddOrRefreshBuff(buff);

        // 背动技能特效已生成就不再需要生成
        if(!hasBuff) SpawnEffect(caster,caster);
    }

}
