// 各模块提供额外能力值的IAbility接口
public interface IAbility
{
    int GetIntBonus(ItemValueType type);
    float GetFloatBonus(ItemValueType type);
}

public interface ICombat : IAbility
{
}



