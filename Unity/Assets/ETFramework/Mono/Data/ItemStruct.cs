using System;
using UnityEngine;
namespace MMOGame
{
    // 道具信息结构
    [Serializable]
    public struct ItemInfo
    {
        public int id { get; set; }
        public string name { get; set; }
        public int amount { get; set; }
        public int durability { get; set; }
        public int index { get; set; }
    }

    public enum ItemCat {Item,Equipment,HandEquipment,PotionItem}
}