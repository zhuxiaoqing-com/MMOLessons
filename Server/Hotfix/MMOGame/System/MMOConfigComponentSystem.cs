using System;
using System.Reflection;
using System.Collections.Generic;
using UnityEngine;
using ET;
namespace MMOGame
{
    [ObjectSystem]
    public class MMOConfigComponentAwakeSystem : AwakeSystem<MMOConfigComponent>
    {
        public override void Awake(MMOConfigComponent self)
        {
            self.Awake();
        }
    }
    
    public static class MMOConfigComponentHelper
	{
		public static void Awake(this MMOConfigComponent self)
		{
			self.LoadSkillData();

            // 初始服务器地图（没做专门的地图服务器，先在这里简单加载地图数据功能）
            self.InitMapServer().Coroutine();
		}

        public static async ETTask InitMapServer(this MMOConfigComponent self){
            RoomManagerComponent roomComponent = self.DomainScene().GetComponent<RoomManagerComponent>();

            // 简化一下，mapList 直接只写7001,怪物创建到黎明镇
            int[] maplist = new int [1]{7001};
            for (int k = 0;k<maplist.Length;k++){
                int mapId = maplist[k];

                // 初始化地图房间
                await roomComponent.InitWorldMapRoom(mapId);

                // 从配置文件加载地图怪物数据
                Room room = roomComponent.GetMapRoom(mapId); 
                room.LoadMapSprites(mapId);
                // 其它需要加载初始的地图数据
                // ...
            }
			
        }

        // 加载游戏的全部技能数据配置
        public static void LoadSkillData(this MMOConfigComponent self)
        {
            var skillConfigs = SkillConfigCategory.Instance.GetAll();
            List<SkillData> allSkills = new List<SkillData>();
            foreach (var item in skillConfigs)
            {
                SkillData skill = DataHelper.SKillFormat(item.Value);
                allSkills.Add(skill);
            }
            MMOConfigComponent.AllSkill = allSkills.ToArray();
        }

	}
}