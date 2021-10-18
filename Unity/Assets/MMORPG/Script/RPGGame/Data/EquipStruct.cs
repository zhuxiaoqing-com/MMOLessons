using System;
using UnityEngine;

// 装备信息结构
[Serializable]
public struct EquipInfo {
    public string CatType{get;set;}
    public int ItemId{get;set;}
    public int Endurance {get;set;}
    public int Strength {get;set;}
    public int Intellect {get;set;}
    public int Agility {get;set;}
    public int Amount { get; set; }
    public int Spirit {get;set;}
    public int Physical {get;set;}
}


// 装备格子信息结构
[Serializable]
public struct EquipSlotInfo
{
    public string CatType;
    public string catName;
    public Transform location;
}