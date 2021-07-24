using UnityEngine;

// 角色能量组件
[DisallowMultipleComponent]
public class Energy : BaseAbility
{
    // 计算总总能力值
    public override int max
    {
        get
        {
            int bonus = 0;
            int baseThisLevel = baseOnLevel? baseAbility.Get(level.current):baseAbility.Get();
            foreach (IAbility bonusComponent in bonusComponents)
                bonus += bonusComponent.GetEnergyBonus(baseThisLevel);
            return baseThisLevel + bonus;
        }
    }

    public override int recovery
    {
        get
        {
            int bonus = 0;
            foreach (IAbility bonusComponent in bonusComponents)
                bonus += bonusComponent.GetEnergyRecoveryBonus();
            if(reduce) return -baseRecovery + bonus;
            else return baseRecovery + bonus;
        }
    }

    // 如果设置为非重生满能力值，这里设置重生能量为20
    void Start(){
        if(!spawnFull) current = 20;
    }

}