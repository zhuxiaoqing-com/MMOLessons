using System;
using UnityEngine;
using MMOGame;
namespace ET
{
    public static class UnitFactory
    {
        public static Unit CreateUnit(Room room, long id)
        {
            UnitComponent unitComponent = room.GetComponent<UnitComponent>();
            Unit unit = unitComponent.AddChildWithId<Unit, int>(id,1001);
            unit.room = room;
            return unit;
        }

#if !NOT_UNITY
        // 本课程前端使用的Unit Create
        public static Unit Create(Room room,Unit_Info unitInfo, GameObject go)
        {
	        Unit unit = CreateUnit(room, unitInfo.UnitId);
            unit.Position = new Vector3(unitInfo.X, unitInfo.Y, unitInfo.Z);
			unit.AddComponent<NumericComponent>();
            unit.AddComponent<LSF_TickComponent>();
            unit.AddComponent<MoveComponent>();
            
            return unit;
        }

        public static Unit Create(Scene currentScene, UnitInfo unitInfo)
        {
	        UnitComponent unitComponent = currentScene.GetComponent<UnitComponent>();
	        Unit unit = unitComponent.AddChildWithId<Unit, int>(unitInfo.UnitId, unitInfo.ConfigId);
	        unitComponent.Add(unit);
	        
	        unit.Position = new Vector3(unitInfo.X, unitInfo.Y, unitInfo.Z);
	        unit.Forward = new Vector3(unitInfo.ForwardX, unitInfo.ForwardY, unitInfo.ForwardZ);
	        
	        NumericComponent numericComponent = unit.AddComponent<NumericComponent>();
	        for (int i = 0; i < unitInfo.Ks.Count; ++i)
	        {
		        numericComponent.Set(unitInfo.Ks[i], unitInfo.Vs[i]);
	        }
	        
	        // MoveComponent
			// unit.AddComponent<MoveComponent>();

	        unit.AddComponent<ObjectWait>();

            return unit;
        }
#else
        // 本课程服务端使用的Unit Create
        public static Unit Create(Room room, long id, UnitType unitType)
        {
            switch (unitType)
            {
                case UnitType.Player:
                {
                    Unit unit = CreateUnit(room, id);
                    unit.Position = new Vector3(-10, 0, -10);

                    unit.AddComponent<LSF_TickComponent>();
                    unit.AddComponent<MoveComponent>();
			
                    NumericComponent numericComponent = unit.AddComponent<NumericComponent>();
                    numericComponent.Set(NumericType.Speed, 6f); // 速度是6米每秒
                    numericComponent.Set(NumericType.AOI, 15000); // 视野15米

                    // 加入aoi
                    unit.AddComponent<AOIEntity, int, Vector3>(9 * 1000, unit.Position);
                    return unit;
                }
                default:
                    throw new Exception($"not such unit type: {unitType}");
            }
        }
#endif

    }
}