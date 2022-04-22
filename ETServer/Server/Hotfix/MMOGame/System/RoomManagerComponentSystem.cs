
using System.Collections.Generic;
using System.Net;
using System.Linq;

using ET;
namespace MMOGame
{
    public static class RoomComponentSystem
    {
        public static async ETTask InitWorldMapRoom(this RoomManagerComponent self,int mapId)
        {
            // 实例会通过配置文件，遍历一一去创建所有地图的room，这里略过。

            // 示例，直接创建黎明镇的地图房间
            Room daybreak = self.CreateMapRoom(mapId);

            await daybreak.AddComponent<MailBoxComponent>().AddLocation();
        }

        public static Room CreateMapRoom(this RoomManagerComponent self, long id)
        {
            RoomConfig config = MapHelper.GetMapConfig(id);
            Room room = self.AddChildWithId<Room,RoomConfig>(config.roomId,config);
            room.AddComponent<UnitComponent>();
            room.AddComponent<LSF_Component>();
            room.AddComponent<LSF_TickComponent>();
#if NOT_UNITY
            room.AddComponent<PlayerComponent>();
            room.AddComponent<SpriteComponent>();
#endif
            self.mapRooms.Add(room.Id, room);

            return room;
        }

        /// <summary>
        /// 返回地图房间
        /// </summary>
        public static Room GetMapRoom(this RoomManagerComponent self, long roomId)
        {
            Room room;
            if (!self.mapRooms.TryGetValue(roomId, out room))
            {
                // 还没有此id的房间，创建一个
                room = self.CreateMapRoom(roomId);
            }
            return room;
        }

        /// <summary>
        /// 返回副本房间
        /// </summary>
        public static MapArea GetCopyRoom(this RoomManagerComponent self, long roomId)
        {
            MapArea room;
            if (!self.copyRooms.TryGetValue(roomId, out room))
            {
                Log.Error("玩家不在副本房间中");
            }
            return room;
        }

        public static void RemoveRoom(this RoomManagerComponent self, Room room)
        {
            room.Dispose();
        }

    }
}
