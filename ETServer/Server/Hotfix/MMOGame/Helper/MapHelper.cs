
using System.Net;
using System.Collections.Generic;
using ET;
namespace MMOGame
{
    public static class MapHelper
    {
        public static void WrapSprite(Sprite sprite){
            sprite.AddComponent<NetworkIdentity>();
            sprite.GetComponent<NetworkIdentity>().OnSpawned();
            sprite.identity = sprite.GetComponent<NetworkIdentity>();
            sprite.netId = sprite.identity.netId;

            // 组件
            sprite.AddComponent<Level>();
            sprite.AddComponent<Mana>();
            sprite.AddComponent<Health>();
            //sprite.AddComponent<CombatComponent>();
            sprite.Start();

            // 属性
            sprite.GetComponent<Mana>().canRecover = false;
            sprite.GetComponent<Health>().canRecover = false;
            sprite.level = sprite.GetComponent<Level>();
			sprite.mana = sprite.GetComponent<Mana>();
			sprite.health = sprite.GetComponent<Health>();
			
            //sprite.combat = sprite.GetComponent<CombatComponent>();
            //sprite.AddComponent<CharacterMoveComponent>();
        }

        /// <summary>
        /// 获取Map 配置信息
        /// </summary>
        /// <returns></returns>
        public static RoomConfig GetMapConfig(long roomId)
        {
            RoomConfig config = new RoomConfig();

            // 查询数据库或配置文件 此区域地图配置信息，这里暂时没实现，用写死的数据
            config.roomNmae = "黎明镇";
            config.roomId = roomId;
            config.BaseLevel = 5;
            config.MinLevel = 1;
            config.MaxLevel = 10;
            config.removable = false;
            config.reloadMapScene = 7001;
            config.Multiples = 1;
            config.maps = new long[3]{7001,7002,7003};
            config.minNumber = 0; //0为不限最大人数
            config.maxNumber = 0; //0为不限最少人数
            return config;
        }

    }
}