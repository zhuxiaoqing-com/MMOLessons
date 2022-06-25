// 范围目标释放的buff
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName="uMMORPG Skill/Area Buff", order=999)]
public class AreaBuffSkill : BuffSkill
{
    // OverlapSphereNonAlloc array 
    static Collider[] hitsBuffer = new Collider[10000];

    public override bool CheckTarget(Entity caster)
    {
        caster.target = caster;
        return true;
    }

    public override bool CheckDistance(Entity caster, int skillLevel, out Vector3 destination)
    {
        destination = caster.transform.position;
        return true;
    }

    public override void Apply(Entity caster,int damage, int skillLevel)
    {
        // 注意不要对角色多次应用范围技能，因为角色可能有多个碰撞体
        HashSet<Entity> candidates = new HashSet<Entity>();

        // 获得释放者一定范围内存在的所有entity
        int hits = Physics.OverlapSphereNonAlloc(caster.transform.position, castRange.Get(skillLevel), hitsBuffer);
        for (int i = 0; i < hits; ++i)
        {
            Collider co = hitsBuffer[i];
            Entity candidate = co.GetComponentInParent<Entity>();
            if (candidate != null &&
                candidate.health.current > 0 &&  
                candidate.GetType() == caster.GetType())  
            {
                candidates.Add(candidate);
            }
        }

        // apply 到所有的 选定目标
        foreach (Entity candidate in candidates)
        {
            // 添加buff或者刷新已经存在的此种buff
            candidate.skillComponent.AddOrRefreshBuff(new Buff(this, skillLevel));

            // show effect on target
            SpawnEffect(caster, candidate);
        }
    }
}
