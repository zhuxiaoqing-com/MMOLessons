
using System.Net;
using System.Collections.Generic;
using ET;
namespace MMOGame
{
    public static class MapHelper
    {
        public static void Broadcast(IActorMessage message,long id)
        {
            // 这里是向整个房间发消息
            // AOI（Area Of Interest）十字链表或九宫格逻辑需要另外实现
            Unit unit = Game.Scene.GetComponent<UnitComponent>().Get(id);
            unit.room.Broadcast(message);
        }


    }
}