using System.Text;
using UnityEngine;
using MMOGame;

[CreateAssetMenu(menuName="uMMORPG Item/Equipment", order=999)]
public class EquipmentItem : UsableItem
{   
    [Header("Equipment Attributes")]
    /// 装备位置
    public string category; // 装倍部位
    
    /// 装备模型预制体
    public GameObject modelPrefab;

    // Use /////////////////////////////////////////////////////////////
    /// -><summary>  使用道具的方法
    /// 在背包中点击调用使用道具方法，会装备到装备界面上对应的装备格子上
    /// 将已装备的道具拖到工具条上，点击使用此道具激活道具方法也定义在装备的Use方法中，比如饰品</summary>
    public override void Use(Player player, int index,ItemValue itemValue,int from=0)
    {
        // 调用基类Use方法
        base.Use(player, index,itemValue,from);

        // 装备使用效果
        ItemHelper.UseItem(player,itemValue);

        // 找到一个接受这个类别的装备格子，然后装备它
        ItemSlot inventorySlot = player.inventory.slots[index];
        int equipmentIndex = FindEquipSlot(player);
        //Debug.Log("-----"+equipmentIndex);
        
        if (equipmentIndex != -1)
        {
            ItemSlot equipmentSlot = player.equipment.slots[equipmentIndex];
            if(from==1 && equipmentSlot.item.equiped) return;
            
            // => merge 比如把箭矢，弹丸放到投射类弹药的格子
            // 是合并还是交换判断的标准: 同种道具，且可堆叠
            if (inventorySlot.amount > 0 && equipmentSlot.amount > 0 
                && inventorySlot.item.maxStack >1 
                && inventorySlot.item.Equals(equipmentSlot.item))
            {
                player.equipment.MergeInventoryEquip(index, equipmentIndex);
            }
            // 从背包到装备界面交换装备
            else
            {
                player.equipment.SwapInventoryEquip(index, equipmentIndex);
                Debug.Log("换上装备");
            }  
        }
    }

    // CanUse /////////////////////////////////////////////////////////////
    /// -><summary>  检测背包能否放入指定数量的某种道具。
    /// 判断装备道具是否可用的方法,
    /// 需要判断装备界面是否有匹配他的装备界面位置,
    /// 需要判断装备是否有冷却时间和耐久度（有些饰品装备需要主动使用才对属性生效的道具，是有冷却时间的）。</summary>
    public override bool CanUse(Player player, int index, Item item)
    {
        return FindEquipableSlotFor(player, index) != -1;
    }
    
    // 能否把装备放到equipmentIndex位置的装备格子
    public bool CanEquip(Player player, int inventoryIndex, int equipmentIndex)
    {
        EquipSlotInfo slotInfo = player.equipment.slotInfos[equipmentIndex];
        string requiredCategory = slotInfo.CatType;

        return requiredCategory != "" &&
               category.StartsWith(requiredCategory);
    }

    // 查找可让道具，装备上去的装备界面格子index
    int FindEquipableSlotFor(Player player, int inventoryIndex)
    {
        for (int i = 0; i < player.equipment.slots.Count; ++i)
            if (CanEquip(player, inventoryIndex, i))
                return i;
        return -1;
    }

    // 遍历装备界面的各category位置，找到与此装备category匹配的格子
    public int FindEquipSlot(Player player,bool hand=false){
        SyncListItemSlot slots = player.equipment.slots;
        EquipSlotInfo[] slotInfos = player.equipment.slotInfos;
        for (int i = 0; i < slots.Count; ++i)
            if (category.StartsWith(slotInfos[i].CatType))
                return i;
        return -1;
    }

}

