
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
