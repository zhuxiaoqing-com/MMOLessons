using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System;
using ET;
namespace MMOGame
{
    public class GlobalInfo : Data
    {
        //类型
        public string Type { get; set; }

        // item
        public EquipInfo[] Equipments { get; set; }
    }
}