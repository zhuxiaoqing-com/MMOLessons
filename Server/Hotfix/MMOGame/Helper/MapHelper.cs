
using System.Net;
using System.Collections.Generic;
using ET;
namespace MMOGame
{
    public static class MapHelper
    {
        public static void WrapRole(RoleBase role){
            role.AddComponent<NetworkIdentity>();
            role.GetComponent<NetworkIdentity>().OnSpawned();
            role.netId = role.GetComponent<NetworkIdentity>().netId;

            // 组件
            role.AddComponent<Level>();
            role.AddComponent<Mana>();
            role.AddComponent<Health>();
            role.AddComponent<CombatComponent>();
            role.Start();

            // 属性
            role.GetComponent<Mana>().canRecover = false;
            role.GetComponent<Health>().canRecover = false;
            role.level = role.GetComponent<Level>();
			role.mana = role.GetComponent<Mana>();
			role.health = role.GetComponent<Health>();
			
            //role.combat = role.GetComponent<CombatComponent>();
            //role.AddComponent<CharacterMoveComponent>();
        }

        /// <summary>
        /// 获取Map 配置信息
        /// </summary>
        /// <returns></returns>
        public static RoomConfig GetMapConfig(long roomId)
        {
            RoomConfig config = new RoomConfig();

            // 获取配置文件 此区域地图配置信息，这里暂时没实现，用写死的数据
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