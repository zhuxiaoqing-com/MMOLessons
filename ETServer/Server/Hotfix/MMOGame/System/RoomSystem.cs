
using System.Linq;
using System.Collections.Generic;
using ET;
namespace MMOGame
{
    public static class RoomSystem
    {
        public static void InitRoom(this Room self)
        {
            // 添加一些组件
            // ...
        }

        public static void BroadcastSprits(this Room self){
            MMOConfigComponent mmoCC = self.DomainScene().GetComponent<MMOConfigComponent>();
            CreateSprites_M2C createSprites = new CreateSprites_M2C();
            if(mmoCC.mapSprites.TryGetValue(self.roomId,out List<Sprite> sprites)){
                foreach (Sprite sprite in sprites){
                    createSprites.SpriteInfos.Add(sprite.ToSprInfo());
                }
            }
            
            // 向进入地图的玩家发送初始场景中的网络实体（小怪，npc等）
            if(createSprites.SpriteInfos.Count>0){
                self.Broadcast(createSprites);
            }
        }

        public static void Add(this Room self, Unit unit)
        {
            if (!self.units.TryGetValue(unit.UserId, out Unit _unit))
            {
                self.units.Add(unit.UserId,unit);
                self.BroadcastSprits();
            }
            else
            {
                Log.Error("玩家已存在");
            }
        }
        public static void Remove(this Room self, Unit unit)
        {
            Log.Info($"将{unit.UserId}unit从房间移除");
            if (self.units.TryGetValue(unit.UserId, out Unit _unit))
            {
                self.units.Remove(unit.UserId);
            }
        }

        /// <summary>
        /// 广播消息
        /// </summary>
        /// <param name="message"></param>
        public static void Broadcast(this Room self, IActorMessage message)
        {
            foreach (KeyValuePair<long,Unit> kp in self.units)
            {
                Unit unit = kp.Value;
                //如果玩家不存在或者不在线
                if (unit == null) continue;
                
                //向客户端User发送Actor消息
                MessageHelper.SendActor(unit.CActorId,message);
            }
        }

        public static void ClearRoom(this Room self){
            // RoomComponent roomComponet = Game.Scene.GetComponent<RoomComponent>();
            for(int i=0;i<self.units.Count;i++)
            {
                ET.Entity entity = self.units[i];
                // roomComponet.rooms.Remove(rooms.roomId);
                entity.Dispose();
                self.Dispose();
            }
        }
    }
}
