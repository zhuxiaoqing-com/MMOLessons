using UnityEngine;

// 从其它组件获得的额外能力值
public class Ability<T> where T : BaseAbility
{
    public T m_ability;
    public int bonus;
    public Ability(T ability, int bonus)
    {
        this.m_ability = ability;
        this.bonus = bonus;
    }

    // public static Ability<T> Create(T obj)
    // {
    //     Ability<T> internalObject = ReferencePool.Acquire<Object<T>>();
    //     internalObject.m_ability = obj;
    //     return internalObject;
    // }
}

public abstract class BaseAbility : Ability
{
    public GameObject target;
    // 能力值的UI预制体组件
    public UIAbilitySlot abilitySlot;
    
    // 数值是衰减还是增长
    public bool reduce = false;
    // 数值是不是受等级影响
    public bool baseOnLevel = false;

    // 基础能力值，默认为100
    public LinearInt baseAbility = new LinearInt{baseValue=100};

    // 从其它组件获得的额外能力值（装备，技能，buff）
    protected IAbility[] _bonusComponents;
    protected IAbility[] bonusComponents =>
        _bonusComponents ?? (_bonusComponents = GetComponents<IAbility>());
    
    // 基础的单位时间回复量
    public int baseRecovery = 2;
    
}