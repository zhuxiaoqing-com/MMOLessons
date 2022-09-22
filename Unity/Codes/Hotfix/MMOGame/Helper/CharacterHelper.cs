using System.Collections.Generic;
using UnityEngine;
using MMOGame;
using Mirror;

namespace ET
{
    public static class CharacterHelper
    {
        public static async ETTask UnitLeaveScene(long unitId)
        {
            // 如果角色不存在，跳过
            Unit unit = NetMgr.mapRoom.Get(unitId);
            if (unit == null) return;

            // 回收unit.GameObject
            Mgr.RPG.PushUnit(unit.GameObject);
            // GlobalComponent.Instance.RemoveUnit(unit.GameObject);
            
            // 删除unit
            NetMgr.mapRoom.Remove(unit);
            unit.Dispose();

            Log.Info("----------------->>>unit leave scene");

            await ETTask.CompletedTask;
        }

        public static async ETTask LocalCharacterToScene(Unit_Info unitInfo)
        {
            Room room = NetMgr.roomMgr.GetMapRoom(unitInfo.MapId); 
            // !>>> 更新本地角色所在房间
            NetMgr.mapRoom = room;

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
            chara.UnitId = unitInfo.UnitId;
            chara.NetId = (uint)unitInfo.NetId;
            
            // !>>> 创建本地角色
            GameObject go = Mgr.RPG.CreateNetPlayer(chara,true);
            Unit unit = UnitFactory.Create(room, unitInfo, go);
            unit.UserId = unitInfo.UserId;
            unit.GameObject = go;
            go.transform.SetParent(GlobalComponent.Instance.Unit);

            // 开始pingmap
            NetMgr.pingMap = true;
            
            // !>>> 更新本地角色MyUnit
            room.unitComponent.MyUnit = unit;	

            // 调用本地角色进入场景方法
            Mgr.RPG.LocalPlayerToScene(go);
            
            // !>>> 添加到房间，房间同步也将开始
            room.Add(unit);
            
            unit.AddComponent<OperaComponent>();
            unit.AddComponent<NumericComponent>();

            await ETTask.CompletedTask;
        }

        public static async ETTask OtherCharacterToScene(Unit_Info unitInfo)
        {
            Room room = NetMgr.mapRoom; 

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
            chara.UnitId = unitInfo.UnitId;
            chara.NetId = (uint)unitInfo.NetId;

            // !>>> 创建非本地其它网络角色
            GameObject go = Mgr.RPG.CreateNetPlayer(chara);
            Unit unit = UnitFactory.Create(room, unitInfo, go);
            unit.UserId = unitInfo.UserId;
            unit.GameObject = go;
            go.transform.SetParent(GlobalComponent.Instance.Unit);

            // 调用非本地角色进入场景方法
            Mgr.RPG.OtherPlayerToScene(go,unit.Position);
            
            // !>>> 添加到房间，房间同步也将开始
            room.Add(unit);
            Log.Info("----------------->>>other");

            UnitState unitState = new UnitState{
                Position = unit.Position,
                Rotation = unit.Rotation,
                MoveSpeed = 5f,
                MoveState = MMOGame.MoveState.IDLE
            };

            MoveComponent moveComponent = unit.AddComponent<MoveComponent>();
            // !>>> 指定moveComponent的transform
            moveComponent.transform = go.transform;
            moveComponent.MoveTo(unitState);
            unit.AddComponent<NumericComponent>();
        }

    }
}