using ET;
namespace MMOGame
{
    /// <summary>
    /// 用户信息
    /// </summary>
    public class CharacterInfo : Data
    {
        public long UserId {get; set;}

        public int Zone {get;set;}

        //性别
        public string Sex { get; set;}

        //种族
        public string Class {get; set;}

        //职业
        public string Race {get; set;}

        //等级
        public int Level {get; set;}

        //经验
        public long Experience {get; set;}

        //金钱 
        public int Money { get; set; }

        //未读邮件个数
        public int Mail { get; set; }

        //称号头衔
        public string Title { get; set; }

        //地图
        public long Map { get; set; }

        //区域编号
        public long Region { get; set; }

        //坐标 
        public float X;
        public float Y;
        public float Z;
        
        // 技能点
        public long SkillExperience { get; set; }

        public int Health { get;set;}
        public int Mana {get;set;}

        // 装备
        public ItemInfo[] Equipments {get; set; }

        // 背包
        public InventoryInfo Inventory {get; set; }

        public long UnitId {get;set;}
		public uint NetId {get;set;}
    }
}