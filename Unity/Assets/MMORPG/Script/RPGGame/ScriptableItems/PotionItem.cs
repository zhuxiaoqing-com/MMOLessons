using System.Text;
using UnityEngine;

// 药剂类道具资源数据对象

[CreateAssetMenu(menuName="uMMORPG Item/Potion", order=999)]
public class PotionItem : UsableItem
{
    // 重写药剂类道具Use方法
    public override void Use(Player player, int index,ItemValue itemValue,int from=0)
    {
        // 调用基类Use方法
        base.Use(player, index,itemValue,from);

        // 药剂使用效果
        ItemHelper.UseItem(player,itemValue);

        // 减少道具数量
        ItemSlot slot = player.inventory.slots[index];
        slot.DecreaseAmount(1);
        player.inventory.slots[index] = slot;
    }

}