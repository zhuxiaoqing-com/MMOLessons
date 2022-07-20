using UnityEngine;

// 角色生命组件
[DisallowMultipleComponent]
public class Health : BaseAbility
{
    public int perHealth;

    // 计算总血量
    // 这里定每点耐力30生命
    public override int max
    {
        get
        {
            int bonus = 0;
            int baseThisLevel =  baseOnLevel? baseAbility.Get(level.current):baseAbility.Get();
            foreach (IAbility bonusComponent in bonusComponents)
                bonus += bonusComponent.GetIntBonus(ItemValueType.Health);
            return baseThisLevel + bonus + endurance*perHealth;
        }
    }

    //获取耐力总量
    public int endurance
    {
        get
        {
            int bonus = 0;
            foreach (IAbility bonusComponent in bonusComponents)
                bonus += bonusComponent.GetIntBonus(ItemValueType.Endurance);
            return bonus;
        }
    }
    public override int recovery
    {
        get
        {
            int bonus = 0;
            foreach (IAbility bonusComponent in bonusComponents)
                bonus += bonusComponent.GetIntBonus(ItemValueType.healthRecovery);
            if(reduce) return -baseRecovery + bonus;
            else return baseRecovery + bonus;
        }
    }

}