using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System;
namespace ETModel
{
    /// <summary>
    /// 全局默认职业装备数据对象
    /// </summary>
    public class GlobalInfo : Entity
    {
        //类型
        public string Type { get; set; }

        // item
        public EquipInfo[] Equipments { get; set; }
    }
}