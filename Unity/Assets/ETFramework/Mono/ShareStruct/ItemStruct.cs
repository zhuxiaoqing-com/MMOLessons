using System;
using UnityEngine;
namespace MMOGame
{
    // 道具信息结构
    [Serializable]
    public struct ItemInfo
    {
        public int ItemId { get; set; }
        public string Name { get; set; }
        public string CatType { get; set; }
        public int Amount { get; set; }
        public int Durability { get; set; }
        public int Index { get; set; }

        public int Endurance { get; set; }
        public int Strength { get; set; }
        public int Intellect { get; set; }
        public int Agility { get; set; }
        public int Spirit { get; set; }

        public int Health{ get; set; }
        public int Mana{ get; set; }
        public int Rage{ get; set; }
        public int Energy{ get; set; }

        public int Experience{ get; set; }

        public int physical{ get; set; } 
        public int magic{ get; set; }
        public float magicCritical{ get; set; }
        public float magicHitrate{ get; set; }
        
        public float physicCritical{ get; set; }
        public float physicHitrate{ get; set; }

        public float dodgeChance{ get; set; }
        public float blockChance{ get; set; }
        
        public float dps{ get; set; }
        public float attackRate{ get; set; }

        public int damage{ get; set; }

        public int armor{ get; set; }
        public int magicDefense{ get; set; }
        public int physicalDefense{ get; set; }

        public int healthRecovery{ get; set; }
        public int manaRecovery{ get; set; }
        public int rageRecovery{ get; set; }
        public int energyRecovery{ get; set; }
    }

    public struct InventoryInfo
    {
        public long CharaId {get; set;}

        public int Gold {get; set;}

        public int SlotNum {get; set;}

        // 装备
        public ItemInfo[] Items {get; set; }

    }

    public enum ItemCat {Item,Equipment,HandEquipment,PotionItem}
}