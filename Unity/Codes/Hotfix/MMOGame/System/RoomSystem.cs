
using System.Linq;
using System.Collections.Generic;
using ET;
namespace MMOGame
{
    public static class RoomSystem
    {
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
