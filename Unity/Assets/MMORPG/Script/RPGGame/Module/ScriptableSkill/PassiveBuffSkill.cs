// 背动技能
using UnityEngine;
using Mirror;

[CreateAssetMenu(menuName="uMMORPG Skill/Passive Buff Skill", order=999)]
public class PassiveBuffSkill : BuffSkill
{
    // 背动技能目标检查直接返回false，这样背动技能都不能通过按钮或点击释放
    // 技能面板学过了就具有了，角色进入场景时加载了技能数据，就会创建背动技能buff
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
