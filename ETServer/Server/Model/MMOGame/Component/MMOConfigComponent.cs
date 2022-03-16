using System.Net;
using System.Collections.Generic;
using ET;
namespace MMOGame
{
    /// <summary>
    /// 在线User对象管理组件
    /// </summary>
    public class MMOConfigComponent : Component
    {
        public Dictionary<long, List<Sprite>> mapSprites = new Dictionary<long, List<Sprite>>();
        public static Sprite[] AllSprites;
        
        //public static SkillData[] AllSkill;
        // public static EquipData[] AllEquip;
        // public static ItemData[] AllItem;

        
    }
}