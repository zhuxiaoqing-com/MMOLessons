// 各模块提供额外能力值的IAbility接口
public interface IAbility
{
    int GetHealthBonus(int baseHealth);
    int GetHealthRecoveryBonus();
    int GetEnduranceBonus();

    int GetManaBonus(int baseMana);
    int GetManaRecoveryBonus();
    int GetIntellectBonus();

    int GetEnergyBonus(int baseHealth);
    int GetEnergyRecoveryBonus();

    int GetRageBonus(int baseHealth);
    int GetRageRecoveryBonus();
}



