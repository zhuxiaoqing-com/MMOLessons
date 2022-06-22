// 生命能力 全系
// 蓝量能力 法系
// 能量能力 盗贼 Rogue energy
// 怒气能力 战士 Warrior rage

using ET;
namespace MMOGame
{
    public interface IAbility
    {
        int GetIntBonus(ItemValueType type);
        float GetFloatBonus(ItemValueType type);
    }
}

