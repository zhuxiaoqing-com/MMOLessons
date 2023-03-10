
using System.Linq;
using System.Collections.Generic;
using ET;
namespace MMOGame
{
    public static class RoomSystem
    {
#if NOT_UNITY
        public static void SendSprits(this Room self,Unit unit){
            CreateSprites_M2C createRoles = new CreateSprites_M2C();
            if(self.mapRoles.TryGetValue(self.roomId,out List<RoleBase> roles)){
                foreach (RoleBase role in roles){
                    createRoles.SpriteInfos.Add(role.ToRoleInfo());
                }
            }
            
            // 向进入地图的玩家发送初始场景中的网络实体（小怪，npc等）
            if(createRoles.SpriteInfos.Count>0){
                MessageHelper.SendActor(unit.CActorId,createRoles);
            }
        }

        public static void LoadMapRoles(this Room self,int mapId){
            var spriteConfigs = SpriteConfigCategory.Instance.GetAll();
            
            List<RoleBase> roomRoles = new List<RoleBase>();
            foreach (var config in spriteConfigs)
            {
                RoleBase role = DataHelper.RoleFormat(self,config.Value);
                // 组件包装
                MapHelper.WrapRole(role); 

                // 各地图的精灵（npc,怪物）添加到对应mapId的集合中
                if(role.mapId == mapId) roomRoles.Add(role);
            }
            
            self.mapRoles.Add(mapId,roomRoles);
        }

        /// 向整个房间广播消息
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
    
        /// 向unit附近广播消息
        public static void Broadcast(this Room self, IActorMessage message,long unitId)
        {
            MessageHelper.Broadcast(self.Get(unitId),message);
        }
#endif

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
    }
}
