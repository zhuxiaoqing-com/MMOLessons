
using System.Linq;
using System.Collections.Generic;
using ET;
namespace MMOGame
{
    public static class RoomSystem
    {
#if NOT_UNITY
        public static void SendSprits(this Room self,Unit unit){
            CreateSprites_M2C createSprites = new CreateSprites_M2C();
            if(self.mapSprites.TryGetValue(self.roomId,out List<Sprite> sprites)){
                foreach (Sprite sprite in sprites){
                    createSprites.SpriteInfos.Add(sprite.ToSpriteInfo());
                }
            }
            
            // 向进入地图的玩家发送初始场景中的网络实体（小怪，npc等）
            if(createSprites.SpriteInfos.Count>0){
                MessageHelper.SendActor(unit.CActorId,createSprites);
            }
        }

        public static void LoadMapSprites(this Room self,int mapId){
            var spriteConfigs = SpriteConfigCategory.Instance.GetAll();
            
            List<Sprite> roomSprites = new List<Sprite>();
            foreach (var config in spriteConfigs)
            {
                Sprite sprite = DataHelper.SpriteFormat(self,config.Value);
                // 组件包装
                MapHelper.WrapSprite(sprite); 

                // 各地图的精灵（npc,怪物）添加到对应mapId的集合中
                if(sprite.mapId == mapId) roomSprites.Add(sprite);
            }
            
            self.mapSprites.Add(mapId,roomSprites);
        }
#endif

        public static void Add(this Room self, Unit unit)
        {
            self.unitComponent.Add(unit);
#if NOT_UNITY
            self.SendSprits(unit);
#endif
            
            // 有第一个玩家开始同步
            if(self.Count == 1) {
                self.GetComponent<LSF_Component>().StartSync = true;
                self.GetComponent<LSF_Component>().StartFrameSync();
            }
        }

        public static void Remove(this Room self, Unit unit)
        {
            Log.Info($"将{unit.UserId}unit从房间移除");
            self.unitComponent.Remove(unit.Id);

            // 无玩家不再同步
            if(self.Count < 1){
                self.GetComponent<LSF_Component>().StartSync = false;
            }
        }

        public static Unit Get(this Room self, long id)
        {
            return self.unitComponent.Get(id);
        }

    }
}
