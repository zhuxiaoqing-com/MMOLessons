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
			// self.LoadSkillData();
            // self.LoadItemData();
            // sefl.LoadEquipData();

            // 初始服务器地图（没做专门的地图服务器，先在这里简单加载地图数据功能）
            self.InitMapServer();
		}

        public static void InitMapServer(this MMOConfigComponent self){
            self.LoadMapSprites(7001);
            // 其它需要加载初始的地图数据
            // ...
        }

        public static void LoadMapSprites(this MMOConfigComponent self,int mapId){
            // 简化一下，mapList 直接只写7001,怪物创建到黎明镇
            int[] maplist = new int [1]{7001};

            var spriteConfigs = SpriteConfigCategory.Instance.GetAll();
            List<Sprite> allSprites = new List<Sprite>();
            for (int k = 0;k<maplist.Length;k++){
                List<Sprite> roomSprites = new List<Sprite>();
                foreach (var item in spriteConfigs)
                {
                    Sprite sprite = DataHelper.SpriteFormat(self.DomainScene(),item.Value);
                    // 组件包装
                    MapHelper.WrapSprite(sprite); 

                    // 各地图的精灵（npc,怪物）添加到对应mapId的集合中
                    if(sprite.mapId == maplist[k]) roomSprites.Add(sprite);

                    allSprites.Add(sprite);
                }
                
                self.mapSprites.Add(maplist[k],roomSprites);
            }
            MMOConfigComponent.AllSprites = allSprites.ToArray();
        }
		
	}
}