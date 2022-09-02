#if NOT_UNITY
using System.Collections.Generic;
using UnityEngine;
using MMOGame;

namespace ET
{
    public static class UnitHelper
    {
        public static Unit_Info CreateUnitInfo(Unit unit)
        {
            Unit_Info unitInfo = new Unit_Info();

            NumericComponent nc = unit.GetComponent<NumericComponent>();
            NetworkIdentity identity = unit.GetComponent<NetworkIdentity>();
            unitInfo.NetId = (int)identity.netId;
            foreach ((int key, long value) in nc.NumericDic)
            {
                unitInfo.Ks.Add(key);
                unitInfo.Vs.Add(value);
            }

            unitInfo.UnitId = unit.Id;
            unitInfo.ConfigId = unit.ConfigId;
			unitInfo.UserId = unit.UserId;
			unitInfo.CharaId = unit.CharaId;
            
            // unitInfo.Type = (int)unit.Type;
            Vector3 position = unit.Position;
            Quaternion rotation = unit.Rotation;
            unitInfo.X = position.x;
            unitInfo.Y = position.y;
            unitInfo.Z = position.z;
            unitInfo.RotA = rotation.x;
            unitInfo.RotB = rotation.y;
            unitInfo.RotC = rotation.z;
            unitInfo.RotW = rotation.w;

            return unitInfo;
        }

    
        // 获取看见unit的玩家，主要用于广播
        public static Dictionary<long, AOIEntity> GetBeSeePlayers(this Unit self)
        {
            return self.GetComponent<AOIEntity>().GetBeSeePlayers();
        }
        
        public static void NoticeUnitAdd(Unit unit, Unit sendUnit)
        {
            CreateUnits_M2C createUnits = new CreateUnits_M2C();
            createUnits.Units.Add(CreateUnitInfo(sendUnit));
            MessageHelper.SendActor(unit, createUnits);
        }
        
        public static void NoticeUnitRemove(Unit unit, Unit sendUnit)
        {
            RemoveUnits_M2C removeUnits = new RemoveUnits_M2C();
            removeUnits.Units.Add(sendUnit.Id);
            MessageHelper.SendActor(unit, removeUnits);
        }

    }
}
#endif