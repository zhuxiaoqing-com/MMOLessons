using System;
using System.Collections.Generic;
using UnityEngine;
using MMOGame;
using Mirror;
using ET;
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(PlayerInventory))]
public class PlayerEquipment : Equipment
{
    [HideInInspector]public Player player;
    [HideInInspector]public Animator animator;
    [HideInInspector]public PlayerInventory inventory;

    bool loading = false;

    [Header("Equipment Info")]
    public EquipSlotInfo[] slotInfos;

    Dictionary<string, Transform> skinBones = new Dictionary<string, Transform>();

    void Awake()
    {
        slotInfos = ItemHelper.InitEquipSlotInfo();
        player = GetComponent<Player>();
        animator = GetComponent<Animator>();
        inventory = GetComponent<PlayerInventory>();
        
    }

    void Start()
    {
        slots.Callback += OnEquipmentChanged;
        
    }


    // LoadPlayerEquipDatas /////////////////////////////////////////////////
    /// -><summary> <para>加载角色装备道具数据。</para>
    /// 角色初始时加载角色装备道具数据，生成装备界面的装备道具格子。</summary>
    // 装备与背包之间切换的就是这个格子ItemSlot，
    // 背包里面不同位置道具的切换，也就是切换不同位置的格子ItemSlot（理解这一点很重要！！）
    public void LoadPlayerEquipDatas(ItemInfo[] datas){
        loading = true;
        
        // 添加装备界面格子和格子中的装备道具，并添加到角色装备数据属性中（player.equipment.slots）
        for(int k = 0; k < slotInfos.Length; ++k){
            EquipSlotInfo slotInfo = player.equipment.slotInfos[k];
            ItemInfo equipInfo = TryEquipDatas(slotInfo.CatType,datas);

            ItemSlot slot;
            if(equipInfo.ItemId>0){
                Item item = new Item(ScriptableItem.dict[equipInfo.ItemId]);

                // 设置道具属性值
                string json = JsonHelper.ToJson(equipInfo);
                item.itemValue = JsonHelper.FromJson<ItemValue>(json);

                slot = new ItemSlot(item, equipInfo.Amount);
            }
            else{
                slot = new ItemSlot();
            }

            slot.item.equiped = true;
            player.equipment.slots.Add(slot);
        }

        loading = false;
    }

    
    ItemInfo TryEquipDatas(string Category,ItemInfo[] datas)
    {
        ItemInfo data = new ItemInfo();
        for (int i = 0; i < datas.Length; ++i){
            if(datas[i].CatType==Category){
                return data = datas[i];
            }
        }
        return data;
    }

    // 设置指定部位装备的耐久属性
    public void SetEquipDurability(string type,int val){
        int index = GetEquipIndex(type);
        if(index<0) return;

        ItemSlot itemSlot = slots[index];

        // 结构体属性发生改变
        itemSlot.item.durability = val;
        // 要更新到他所在的数据容器，结构体是值类型而不是引用类型。
        slots[index] = itemSlot;
    }

    // 获取指定部位装备index
    public int GetEquipIndex(string type){
        int index = -1;
        for (int i = 0; i < slots.Count; ++i){
            if(slots[i].amount>0) {
                EquipmentItem item = slots[i].item.data as EquipmentItem;
                if(item.category == type){
                    index = i;
                    break;
                }
            } 
        }
        return index;
    }


    // OnEquipmentChanged /////////////////////////////////////////////////////////////
    // -><summary> 角色装备变化的回调方法。 </summary>
    void OnEquipmentChanged(SyncListItemSlot.Operation op, int index, ItemSlot oldSlot, ItemSlot newSlot)
    {
        if(loading) return; // 正在加载角色装备数据时，不能因为这种变化而向网络提交
        ScriptableItem oldItem = oldSlot.amount > 0 ? oldSlot.item.data : null;
        ScriptableItem newItem = newSlot.amount > 0 ? newSlot.item.data : null;
        if (oldItem != newItem)
        {
            // 更新装备模型
            // RefreshLocation(index);

            // 请求网络保存装备数据
            // ...
        }
    }

    public bool InventoryOperationsAllowed()
    {
        return player.state == "IDLE" ||
               player.state == "MOVING" ||
               player.state == "CASTING";
    }

    // CmdUseItem /////////////////////////////////////////////////////////////
    /// -><summary> 判断装备是否可用和使用装备的方法。</summary>
    public void CmdUseItem(int index)
    {
        // 判断装备道具是否可用
        if (InventoryOperationsAllowed() &&
            0 <= index && index < slots.Count && slots[index].amount > 0 &&
            slots[index].item.data is UsableItem usable)
        {
            Item item = slots[index].item;
            usable.Use(player, index,item.itemValue,1);
        }
    }

}


