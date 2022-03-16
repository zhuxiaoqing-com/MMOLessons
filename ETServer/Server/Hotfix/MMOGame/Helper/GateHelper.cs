using System.IO;
using System.Collections.Generic;
using ProtoBuf;
using System.Net;

using ET;
namespace MMOGame
{
    public static class GateHelper
    {
        /// <summary>
        /// 验证Session是否绑定了玩家
        /// </summary>
        /// <param name="session"></param>
        /// <returns></returns>
        public static bool SignSession(Scene scene,long userId)
        {
            if (scene.GetComponent<UserComponent>().Get(userId) == null)
            {
                return false;
            }
            return true;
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