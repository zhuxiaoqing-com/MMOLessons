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
            return baseThisLevel + bonus;
        }
    }

    public override int recovery
    {
        get
        {
            int bonus = 0;
            if(reduce) return -baseRecovery + bonus;
            else return baseRecovery + bonus;
        }
    }

}