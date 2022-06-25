// 对目标释放的buff
using UnityEngine;
using Mirror;

[CreateAssetMenu(menuName="uMMORPG Skill/Target Buff", order=999)]
public class TargetBuffSkill : BuffSkill
{
    public bool canBuffSelf = true;
    public bool canBuffOthers = false;  
    public bool canBuffEnemies = false;  

    // helper function 
    Entity CorrectedTarget(Entity caster)
    {
        // 没有目标？那就试着释放给自己
        if (caster.target == null)
            return canBuffSelf ? caster : null;

        // targeting self?
        if (caster.target == caster)
            return canBuffSelf ? caster : null;

        // 同一类型的目标？
        if (caster.target.GetType() == caster.GetType())
        {
            if (canBuffOthers)
                return caster.target;
            else if (canBuffSelf)
                return caster;
            else
                return null;
        }

        // 敌对目标
        if (caster.CanAttack(caster.target))
        {
            if (canBuffEnemies)
                return caster.target;
            else if (canBuffSelf)
                return caster;
            else
                return null;
        }

        // 没有效目标？试着施展自己或者根本不施展
        return canBuffSelf ? caster : null;
    }

    public override bool CheckTarget(Entity caster)
    {
        caster.target = CorrectedTarget(caster);
        return caster.target != null && caster.target.health.current > 0;
    }

    public override bool CheckDistance(Entity caster, int skillLevel, out Vector3 destination)
    {
        Entity target = CorrectedTarget(caster);

        // target still around?
        if (target != null)
        {
            destination = Utils.ClosestPoint(target, caster.transform.position);
            return Utils.ClosestDistance(caster, target) <= castRange.Get(skillLevel);
        }
        destination = caster.transform.position;
        return false;
    }

    public override void Apply(Entity caster,int damage, int skillLevel)
    {
        if (caster.target != null && caster.target.health.current > 0)
        {
            // 添加buff或者刷新已经存在的此种buff
            caster.target.skillComponent.AddOrRefreshBuff(new Buff(this, skillLevel));

            // show effect on target
            SpawnEffect(caster, caster.target);
        }
    }
}
