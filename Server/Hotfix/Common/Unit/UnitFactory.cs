using System;
using UnityEngine;
using MMOGame;
namespace ET
{
    public static class UnitFactory
    {
        public static Unit CreateUnit(Room room, long id)
        {
            Unit unit = room.unitComponent.AddChildWithId<Unit, int>(id,1001);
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