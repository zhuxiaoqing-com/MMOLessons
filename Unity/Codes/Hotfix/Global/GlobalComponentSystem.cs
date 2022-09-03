using UnityEngine;

namespace ET
{
    [ObjectSystem]
    public class GlobalComponentAwakeSystem: AwakeSystem<GlobalComponent>
    {
        public override void Awake(GlobalComponent self)
        {
            GlobalComponent.Instance = self;
            
            self.Global = GameObject.Find("/Global").transform;
            self.Unit = GameObject.Find("/Global/Unit").transform;
            self.UI = GameObject.Find("/Global/UI").transform;
        }
    }

    public static class GlobalComponentSystem
    {
        public static void RemoveUnits(this GlobalComponent self)
        {
            for (int i = self.Unit.childCount - 1; i >= 0; i--) {
                GameObject go = self.Unit.GetChild(i).gameObject;
                if(go!=null) GameObject.Destroy(go);
            }
        }

        public static void RemoveUnit(this GlobalComponent self,GameObject go)
        {
            if(go!=null) GameObject.Destroy(go);
        }
    }
}