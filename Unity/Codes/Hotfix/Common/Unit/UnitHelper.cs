using System.Collections.Generic;
using UnityEngine;
using MMOGame;
#if !NOT_UNITY
using Mirror;
#endif
namespace ET
{
    public static class UnitHelper
    {
#if !NOT_UNITY
        public static async ETTask LocalUnitToScene(Unit_Info unitInfo)
        {
            Room room = NetMgr.roomMgr.GetMapRoom(unitInfo.MapId); 

            // 如果是已经存在的角色，跳过
			if (room.Get(unitInfo.UnitId) != null) return;
				
            // 获取角色信息
            CharacterMessage_G2C charaMessage = (CharacterMessage_G2C)await NetMgr.Gate.Call(
                new GetCharacter_C2G(){
                    UserId = unitInfo.UserId,
                    CharaId = unitInfo.CharaId
                }
            );

            MMOGame.CharacterInfo chara = GateHelper.CharacterFromMessage(charaMessage.Character);
            
            GameObject go = Mgr.RPG.CreateNetPlayer(chara,unitInfo.UnitId,(uint)unitInfo.NetId);
            Unit unit = UnitFactory.Create(room,unitInfo,go);
            unit.UserId = unitInfo.UserId;
            unit.GameObject = go;
            go.transform.SetParent(GlobalComponent.Instance.Unit);

            // !>>> 更新本地角色所在房间
            NetMgr.roomMgr.mapRoom = room;
            NetMgr.mapRoom = room;
            NetMgr.pingMap = true;
            
            // !>>> 更新本地角色MyUnit
            room.unitComponent.MyUnit = unit;	

            // 调用本地角色进入场景方法
            Mgr.RPG.LocalPlayerToScene(go);
            
            // !>>> 添加到房间，房间同步也将开始
            room.Add(unit);
            
            unit.AddComponent<OperaComponent>();
            unit.AddComponent<NumericComponent>();
        }
#endif

        public static Unit_Info CreateUnitInfo(Unit unit)
        {
            Unit_Info unitInfo = new Unit_Info();
#if NOT_UNITY
            NumericComponent nc = unit.GetComponent<NumericComponent>();
            NetworkIdentity identity = unit.GetComponent<NetworkIdentity>();
            unitInfo.NetId = (int)identity.netId;
            foreach ((int key, long value) in nc.NumericDic)
            {
                unitInfo.Ks.Add(key);
                unitInfo.Vs.Add(value);
            }
#endif
            unitInfo.UnitId = unit.Id;
            unitInfo.ConfigId = unit.ConfigId;
			unitInfo.UserId = unit.UserId;
			unitInfo.CharaId = unit.CharaId;
            
            //unitInfo.Type = (int)unit.Type;
            Vector3 position = unit.Position;
            unitInfo.X = position.x;
            unitInfo.Y = position.y;
            unitInfo.Z = position.z;

            return unitInfo;
        }

#if NOT_UNITY      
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
            M2C_RemoveUnits removeUnits = new M2C_RemoveUnits();
            removeUnits.Units.Add(sendUnit.Id);
            MessageHelper.SendActor(unit, removeUnits);
        }
#endif
    }
}