using System;
using UnityEngine;
namespace MMOGame
{
    // 装备信息结构
    [Serializable]
    public struct EquipInfo {
        public int ItemId { get; set; }

        public string CatType { get; set; }

        public string Name { get; set; }

        public int Endurance { get; set; }

        public int Strength { get; set; }

        public int Intellect { get; set; }

        public int Agility { get; set; }

        public int Spirit { get; set; }

        public int Amount { get; set; }
    }


    // 装备格子信息结构
    [Serializable]
    public partial struct EquipSlotInfo
    {
        public string CatType;
        public string catName;
        public Transform location;
    }
}