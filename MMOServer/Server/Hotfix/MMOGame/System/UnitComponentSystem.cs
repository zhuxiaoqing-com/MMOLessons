using System.Linq;
using ET;
namespace MMOGame
{   
    [ObjectSystem]
    public class UnitComponentDestroySystem: DestroySystem<UnitComponent>
    {
        public override void Destroy(UnitComponent self)
        {
            self.idUnits.Clear();
        }
    }
    
    public static class UnitComponentSystem
    {
        public static void RemoveNoDispose(this UnitComponent self, long id)
        {
            self.idUnits.Remove(id);
        }
    }
}