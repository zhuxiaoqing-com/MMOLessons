using UnityEngine;
using ET;
namespace MMOGame
{
    public static class UnitFactory
    {
        public static Unit Create(long id, GameObject go)
        {
	        Unit unit = EntityFactory.CreateWithId<Unit, GameObject>(id, go);
			UnitComponent unitComponent = Game.Scene.GetComponent<UnitComponent>();
            unitComponent.Add(unit);
            return unit;
        }

        public static void Remove(Unit unit){
            UnitComponent unitComponent = Game.Scene.GetComponent<UnitComponent>();
            unitComponent.Remove(unit.Id);
            unit.Dispose();
        }
    }
}