using System.Collections.Generic;
using UnityEngine;
using ET;
using Mirror;

// 地图服务帮助，进入退出游戏地图，地图场景数据同步
namespace MMOGame
{
    public static class MapHelper
    {
        public static ET.ItemInfo ItemToMessage(ItemInfo info){
            // 将类转换为结构
            string json = JsonHelper.ToJson(info);
            ET.ItemInfo data = JsonHelper.FromJson<ET.ItemInfo>(json);
            return data;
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