using UnityEngine;

public class ProjectileSkillEffect : SkillEffect
{
    public float speed = 35;
    [HideInInspector] public int damage = 1; // set by skill
    [HideInInspector] public float stunChance; // set by skill
    [HideInInspector] public float stunTime; // set by skill


    void FixedUpdate()
    {
        // 远程技能会一直朝目标飞去，即使它已经死了。
        // 比如，飞到一半的火球被取消的话，看起来很奇怪。
        if (target != null && caster != null)
        {
            Vector3 goal = target.collider.bounds.center;
            transform.position = Vector3.MoveTowards(transform.position, goal, speed * Time.fixedDeltaTime);
            transform.LookAt(goal);

            if (transform.position == goal)
            {
                if (target.health.current > 0)
                {
                    caster.combat.DealDamageAt(caster, 
                                               damageType,
                                               damage,
                                               stunChance, stunTime);
                }
                Destroy(gameObject);
            }
        }
        
    }
}
