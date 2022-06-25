using System;
using UnityEngine;
namespace MMOGame
{
    // 装备格子信息结构
    [Serializable]
    public partial struct EquipSlotInfo
    {
        public string CatType;
        public string catName;
        public Transform location;
    }
}