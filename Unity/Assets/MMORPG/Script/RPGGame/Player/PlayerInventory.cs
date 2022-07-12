using UnityEngine;
using MMOGame;
using Mirror;
using ET;
// 角色背包组件
// 主要是加载角色背包道具数据，创建道具格子，创建背包中的道具
// 插入道具到背包中指定的格子

public class PlayerInventory : Inventory
{
    [HideInInspector]public Player player;

    public int size = 30;
    
    public KeyCode[] splitKeys = { KeyCode.LeftShift, KeyCode.RightShift };


    void Awake(){
        player = GetComponent<Player>();

        // 写死一份默认背包道具信息数据在此用于练习
        ItemInfo[] itemsDefault = new ItemInfo[6]{
            new ItemInfo{ItemId = 12001,Amount = 30},
            new ItemInfo{ItemId = 12002,Amount = 15},
            new ItemInfo{ItemId = 12004,Amount = 10},
            new ItemInfo{ItemId = 12005,Amount = 6},
            
            // 测试交互装备和可堆叠装备
            new ItemInfo{ItemId = 10011,Amount = 16},
            new ItemInfo{ItemId = 20003,Amount = 1}
        };

        // 如果\Unity\Assets\MMORPG\Script\RPGGame\Network\NetDataHelper.cs
        // 没有加载背包道具数据，则在这里使用默认数据
        // 不练习的时候在NetDataHelper.cs中加载背包道具数据，把LoadPlayerInventoryDatas方法注释掉
        LoadPlayerInventory(itemsDefault);
    }

    // LoadPlayerInventory /////////////////////////////////////////////////
    /// -><summary> <para>加载角色的背包道具。</para>
    /// 角色初始时加载角色背包道具数据，生成背包的格子，再添加道具到格子中。</summary>
    // 装备与背包之间切换的就是这个格子ItemSlot，
    // 背包里面不同位置道具的切换，也就是切换不同位置的格子ItemSlot（理解这一点很重要！！）
    public void LoadPlayerInventory(ItemInfo[] datas){
        // 为角色背包数据属性添加空格（player.inventory.slots）
        for (int i = 0; i < player.inventory.size; ++i)
        {
            player.inventory.slots.Add(new ItemSlot());
        }

        // 添加格子中的道具
        for(int k=0;k<datas.Length;++k){
            ItemInfo itemInfo = datas[k];
            Item item = new Item(ScriptableItem.dict[itemInfo.ItemId]);
            
            // 设置道具属性值
            string json = JsonHelper.ToJson(itemInfo);
            item.itemValue = JsonHelper.FromJson<ItemValue>(json);

            if(itemInfo.Index >0){
                ItemSlot slot = new ItemSlot(item,itemInfo.Amount);
                // 用带道具的格子替换指定位置的格子
                Insert(slot,itemInfo.Index);
            }else{
                // 如果没有指定位置,将道具添加到下一个空格
                Add(item,itemInfo.Amount);
            }
        }
    }

    // Insert /////////////////////////////////////////////////////////////
    /// -><summary> <para>添加道具到背包的指定格子。</para>
    /// 这个方法只能添加道具到指定的空格,因为出判断指定的格子是不是空格外,并没有更多的判断,
    /// 不过使用Insert的情况,通常是加载背包数据,生成背包中的道具用到,要添加的位置肯定是空格 </summary>
    public void Insert(ItemSlot slot,int index){
        if(player.inventory.slots[index].item.itemId == 0)
            player.inventory.slots[index] = slot;
        else
             print("背包此格有物品！！");
    }

    public bool InventoryOperationsAllowed()
    {
        return player.state == "IDLE" ||
               player.state == "MOVING" ||
               player.state == "CASTING";
    }
    
    // CmdSwapInventoryInventory ////////////////////////////////////////////
    /// -><summary> 在背包中拖放道具,更换道具位置index调用的方法。</summary>
    public void CmdSwapInventoryInventory(int fromIndex, int toIndex)
    {
        if (InventoryOperationsAllowed() &&
            0 <= fromIndex && fromIndex < slots.Count &&
            0 <= toIndex && toIndex < slots.Count &&
            fromIndex != toIndex)
        {
            // swap them
            ItemSlot temp = slots[fromIndex];
            slots[fromIndex] = slots[toIndex];
            slots[toIndex] = temp;

            // 请求网络保存背包数据
            // ...
        }
    }

    // CmdInventorySplit ////////////////////////////////////////////////////
    /// -><summary> 在背包中拆分道具堆叠调用的方法。</summary>
    public void CmdInventorySplit(int fromIndex, int toIndex)
    {
        if (InventoryOperationsAllowed() &&
            0 <= fromIndex && fromIndex < slots.Count &&
            0 <= toIndex && toIndex < slots.Count &&
            fromIndex != toIndex)
        {
            ItemSlot slotFrom = slots[fromIndex];
            ItemSlot slotTo = slots[toIndex];
            if (slotFrom.amount >= 2 && slotTo.amount == 0)
            {
                slotTo = slotFrom; // copy the value

                slotTo.amount = slotFrom.amount / 2;
                slotFrom.amount -= slotTo.amount; 

                slots[fromIndex] = slotFrom;
                slots[toIndex] = slotTo;

                // 请求网络保存背包数据
                // ...
            }
        }
    }

    // CmdInventoryMerge ////////////////////////////////////////////////////
    /// -><summary> 在背包中合并道具堆叠调用的方法。</summary>
    public void CmdInventoryMerge(int fromIndex, int toIndex)
    {
        if (InventoryOperationsAllowed() &&
            0 <= fromIndex && fromIndex < slots.Count &&
            0 <= toIndex && toIndex < slots.Count &&
            fromIndex != toIndex)
        {
            ItemSlot slotFrom = slots[fromIndex];
            ItemSlot slotTo = slots[toIndex];
            if (slotFrom.amount > 0 && slotTo.amount > 0)
            {
                if (slotFrom.item.Equals(slotTo.item))
                {
                    // merge from -> to
                    int put = slotTo.IncreaseAmount(slotFrom.amount);
                    slotFrom.DecreaseAmount(put);

                    // put back into the list
                    slots[fromIndex] = slotFrom;
                    slots[toIndex] = slotTo;

                    // 请求网络保存背包数据
                    // ...
                }
            }
        }
    }
    
    // CmdUseItem /////////////////////////////////////////////////////////////
    /// -><summary> 判断道具是否可用和使用道具的方法。</summary>
    public void CmdUseItem(int index)
    {
        // 判断道具是否可用
        if (InventoryOperationsAllowed() &&
            0 <= index && index < slots.Count && slots[index].amount > 0 &&
            slots[index].item.data is UsableItem usable)
        {
            Item item = slots[index].item;
            usable.Use(player, index,item.itemValue);
        }
    }


    // drag & drop /////////////////////////////////////////////////////////////
    /// -><summary> 放下拖放道具到格子的事件方法。</summary>
    void OnDragAndDrop_InventorySlot_InventorySlot(int[] slotIndices)
    {
        if (slots[slotIndices[0]].amount > 0 && slots[slotIndices[1]].amount > 0 &&
            slots[slotIndices[0]].item.Equals(slots[slotIndices[1]].item))
        {
            CmdInventoryMerge(slotIndices[0], slotIndices[1]);
        }
        // split?
        else if (Utils.AnyKeyPressed(splitKeys))
        {
            CmdInventorySplit(slotIndices[0], slotIndices[1]);
        }
        // swap?
        else
        {
            CmdSwapInventoryInventory(slotIndices[0], slotIndices[1]);
        }
    }

}
