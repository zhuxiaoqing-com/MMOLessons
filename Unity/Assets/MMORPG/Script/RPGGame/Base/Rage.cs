using UnityEngine;

// 角色怒气组件
[DisallowMultipleComponent]
public class Rage : BaseAbility
{
    
    // 如果设置为非重生满能力值，这里设置重生怒气为20
    void Start(){
        if(!spawnFull) current = 20;
    }

    // 计算总总能力值
    public override int max
    {
        get
        {
            int bonus = 0;
            int baseThisLevel = baseOnLevel? baseAbility.Get(level.current):baseAbility.Get();
            foreach (IAbility bonusComponent in bonusComponents)
                bonus += bonusComponent.GetRageBonus(baseThisLevel);
            return baseThisLevel + bonus;
        }
    }

    public override int recovery
    {
        get
        {
            int bonus = 0;
            foreach (IAbility bonusComponent in bonusComponents)
                bonus += bonusComponent.GetRageRecoveryBonus();
            if(reduce) return -baseRecovery + bonus;
            else return baseRecovery + bonus;
        }
    }

}