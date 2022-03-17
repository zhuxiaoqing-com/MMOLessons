using System.Text;
using UnityEngine;

// 药剂类道具资源数据对象

[CreateAssetMenu(menuName="uMMORPG Item/Potion", order=999)]
public class PotionItem : UsableItem
{
    [Header("Potion")]
    public int usageHealth;
    public int usageMana;
    public int usageRage;
    public int usageEnergy;
    public int usageExperience;

    // 重写药剂类道具Use方法
    public override void Use(Player player, int index,int from=0)
    {
        // 调用基类Use方法
        base.Use(player, index,from);

        // 增加 health/mana/etc.
        foreach(BaseAbility ability in player.abilitys){
            switch(ability){
                case Health health:
                    health.current += usageHealth;
                break;
                case Mana mana:
                    mana.current += usageMana;
                break;
                case Rage rage:
                    rage.current += usageRage;
                break;
                case Energy energy:
                    energy.current += usageEnergy;
                break;
            }
        }

        player.experience.current += usageExperience;
        // ...

        // 减少道具数量
        ItemSlot slot = player.inventory.slots[index];
        slot.DecreaseAmount(1);
        player.inventory.slots[index] = slot;
    }

    // PotionItem重写药剂类道具的tooltip
    public override string ToolTip()
    {
        StringBuilder tip = new StringBuilder(base.ToolTip());
        tip.Replace("{USAGEHEALTH}", usageHealth.ToString());
        tip.Replace("{USAGEMANA}", usageMana.ToString());
        tip.Replace("{USAGEEXPERIENCE}", usageExperience.ToString());
        return tip.ToString();
    }
}