
using System.Linq;
using System.Collections.Generic;
using ET;
namespace MMOGame
{
    public static class RoomSystem
    {
        public static void SendSprits(this Room self,Unit unit){
            
        }

        public static void Add(this Room self, Unit unit)
        {
            self.unitComponent.Add(unit);
#if NOT_UNITY
            self.SendSprits(unit);
#endif
            
        }

        public static void Remove(this Room self, Unit unit)
        {
            Log.Info($"将{unit.UserId}unit从房间移除");
            self.unitComponent.Remove(unit.Id);

        }

        public static Unit Get(this Room self, long id)
        {
            return self.unitComponent.Get(id);
        }

        /// <summary>
        /// 向整个房间广播消息
        /// </summary>
        /// <param name="message"></param>
        public static void Broadcast(this Room self, IActorMessage message)
        {
            foreach (Unit unit in self.unitComponent.GetAll())
            {
                //如果玩家不存在或者不在线
                if (unit == null) continue;
                
                //向客户端User发送Actor消息
                MessageHelper.SendActor(unit.CActorId,message);
            }
        }
    
        /// <summary>
        /// 向unit附近广播消息
        /// </summary>
        /// <param name="message"></param>
        public static void Broadcast(this Room self, IActorMessage message,long unitId)
        {
            MessageHelper.Broadcast(self.Get(unitId),message);
        }
    }
}
