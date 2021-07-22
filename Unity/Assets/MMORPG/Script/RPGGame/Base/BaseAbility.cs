//角色能力父类，从其它组件获得的额外能力值
public abstract class BaseAbility : Ability
{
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
    
    // 基础的单位时间回复量
    public int baseRecovery = 2;
    // 获取总单位时间回复量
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