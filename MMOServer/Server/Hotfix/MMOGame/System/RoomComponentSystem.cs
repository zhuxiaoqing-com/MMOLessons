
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
        public static async ETVoid InitWorldMapRoom(this RoomComponent self)
        {
            // 获取所有世界地图map数据列表
            // 这样可以在另一个循环,异步的创建所有的世界地图房间,完成怪物，世界boss,Npc,世界任务,场景中产物的刷新。
            // foreach(MapInfo map in mapInfos){
            //     self.worldMapQueue.Enqueue(map.id);
            // }

            // 这里暂时只初始化 黎明镇的地图房间
            RoomConfig config = GateHelper.GetMapConfig(1001);
            Room daybreak = EntityFactory.CreateWithId<Room,RoomConfig>(self.DomainScene(),config.roomId,config);

            // await daybreak.AddComponent<MailBoxComponent>().AddLocation();
            self.mapRooms.Add(daybreak.roomId, daybreak);

            // 本地图刷新
            // await daybreak.RefreshMap().Coroutine();
            await ETTask.CompletedTask;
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

        /// <summary>
        /// 匹配队列广播
        /// </summary>
        public static void QueueBroadcast(this RoomComponent self,Queue<Unit> matchingQueue, IActorMessage message)
        {
            foreach (Unit player in matchingQueue)
            {
                //向客户端User发送Actor消息
                MessageHelper.SendActor(player.CActorId,message);
                Log.Debug("转发给了客户端一条消息，客户端Session：" + player.CActorId.ToString());
            }
        }
    }
}
