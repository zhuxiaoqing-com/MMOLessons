
using System.Collections.Generic;
using System.Net;
using System.Linq;

using ET;
namespace MMOGame
{
    [ObjectSystem]
    public class RoomComponetAwakeSystem : AwakeSystem<RoomComponent>
    {
        public override void Awake(RoomComponent self)
        {
            self.InitWorldMapRoom().Coroutine();
        }
    }

    public static class RoomComponentSystem
    {
        public static async ETTask InitWorldMapRoom(this RoomComponent self)
        {
            // 实例会通过配置文件，遍历一一去创建所有地图的room，这里略过。

            // 示例，直接创建黎明镇的地图房间
            RoomConfig config = GateHelper.GetMapConfig(7001);
            Room daybreak = self.AddChildWithId<Room,RoomConfig>(config.roomId,config);

            await daybreak.AddComponent<MailBoxComponent>().AddLocation();
            self.mapRooms.Add(daybreak.roomId, daybreak);
        }

        /// <summary>
        /// 返回地图房间
        /// </summary>
        public static Room GetMapRoom(this RoomComponent self, long roomId)
        {
            Room room;
            if (!self.mapRooms.TryGetValue(roomId, out room))
            {
                Log.Error("玩家不在游戏的房间中");
            }
            return room;
        }

        /// <summary>
        /// 返回副本房间
        /// </summary>
        public static MapArea GetCopyRoom(this RoomComponent self, long roomId)
        {
            MapArea room;
            if (!self.copyRooms.TryGetValue(roomId, out room))
            {
                Log.Error("玩家不在待机的房间中");
            }
            return room;
        }

    }
}
