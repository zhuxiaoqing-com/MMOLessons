using System.Collections.Generic;
using UnityEngine;
using ET;
using Mirror;

// 地图服务帮助，进入退出游戏地图，地图场景数据同步
namespace MMOGame
{
    public static class MapHelper
    {
        public static async ETTask EnterMapAsync()
        {
            // 向服务器请求进入地图场景，从map服务返回到前端CreateUnitsHandler
            EnterMap_G2C g2cEntmap = await NetMgr.Gate.Call(
                new EnterMap_C2G(){CharaId = Mgr.MMO.CharaId,MapId = 7001}) as EnterMap_G2C;
            
            // >>process map  进入地图场景
            Mgr.RPG.EnterMapScene();
        }

        public static async ETTask Back2LobbyAsync()
        {
            NetMgr.pingMap = false;
            
            ExitMap_M2C g2cEntmap = (ExitMap_M2C)await NetMgr.Gate.Call(
                new ExitMap_C2M());

            // 清除全局unit下的子物体
            GlobalComponent.Instance.RemoveUnit();

            // 重设当前角色，移除Unit
            NetMgr.mapRoom.Remove(NetMgr.roomMgr.mapRoom.unitComponent.MyUnit);
        }

        public static async ETTask SendTargetMessage(uint netId)
        {
            NetMgr.Gate.Send(new SelectTarget_C2M(){
                TargetNetId = (int)netId
            });
            await ETTask.CompletedTask;
        }


        public static void AddMoveCmdToSendQueue(Move move)
        {
            Unit unit = NetMgr.mapRoom.unitComponent.MyUnit;

            LSF_MoveCmd moveCmd =
                ReferencePool.Acquire<LSF_MoveCmd>().Init(unit.Id) as LSF_MoveCmd;
            moveCmd.IsMoveStartCmd = false;
            moveCmd.TargetPosX = move.position.x;
            moveCmd.TargetPosY = move.position.y;
            moveCmd.TargetPosZ = move.position.z;

            Quaternion rotation = Quaternion.Euler(0, move.yRotation, 0);
            moveCmd.RotA = rotation.x;
            moveCmd.RotB = rotation.y;
            moveCmd.RotC = rotation.z;
            moveCmd.RotW = rotation.w;
            moveCmd.Speed = move.nSpeed;

            if(unit.lastMoveCmd==null) unit.lastMoveCmd = moveCmd;
            bool result = moveCmd.CheckConsistency(unit.lastMoveCmd);
            if(result) return;

            moveCmd.IsMoveStartCmd = true;

            unit.room.GetComponent<LSF_Component>().AddCmdToSendQueue(moveCmd);
            unit.lastMoveCmd = moveCmd;
        }

        public static void AddSkillCmdToSendQueue(int skillId)
        {
            Unit unit = NetMgr.mapRoom.unitComponent.MyUnit;

            LSF_AttackCmd attackCmd =
                ReferencePool.Acquire<LSF_AttackCmd>().Init(unit.Id) as LSF_AttackCmd;
            attackCmd.SkillId = skillId;

            unit.room.GetComponent<LSF_Component>().AddCmdToSendQueue(attackCmd);
        }

        public static async ETTask SaveCharacterEquipment(ItemInfo[] equipments,long charaId)
        {
            List<ET.ItemInfo> datas = new List<ET.ItemInfo>();
            foreach (ItemInfo itemInfo in equipments)
			{
				ET.ItemInfo data = MapHelper.ItemToMessage(itemInfo);
                datas.Add(data);
			}

            SaveEquipment_M2C saveEquip = (SaveEquipment_M2C)await NetMgr.Gate.Call(
                new SaveEquipment_C2M(){
                    CharaId = charaId,
                    Equipments = datas,
                });
        }

        public static async ETTask SaveCharatcerInventory(ItemInfo[] items,long charaId)
        {
            List<ET.ItemInfo> datas = new List<ET.ItemInfo>();
            foreach (ItemInfo itemInfo in items)
			{
				ET.ItemInfo data = MapHelper.ItemToMessage(itemInfo);
                datas.Add(data);
			}
            
            SaveInventory_M2C g2cEntmap = (SaveInventory_M2C)await NetMgr.Gate.Call(
                new SaveInventory_C2M(){
                    CharaId = charaId,
                    Items = datas,
                });
        }

        public static ET.ItemInfo ItemToMessage(ItemInfo info){
            // 将类转换为结构
            string json = JsonHelper.ToJson(info);
            ET.ItemInfo data = JsonHelper.FromJson<ET.ItemInfo>(json);
            return data;
        }
        
        public static SpriteInfo SpriteFromMessage(ET.SpriteInfo info){
            // 将类转换为结构
            string json = JsonHelper.ToJson(info);
            SpriteInfo sprite = JsonHelper.FromJson<SpriteInfo>(json);
            return sprite;
        }

        /// <summary>
        /// 获取Map 配置信息
        /// </summary>
        /// <returns></returns>
        public static RoomConfig GetMapConfig(long roomId)
        {
            RoomConfig config = new RoomConfig();

            // 获取配置文件 此区域地图配置信息，这里暂时没实现，用写死的数据
            config.roomNmae = "黎明镇";
            config.roomId = roomId;
            config.BaseLevel = 5;
            config.MinLevel = 1;
            config.MaxLevel = 10;
            config.removable = false;
            config.reloadMapScene = 7001;
            config.Multiples = 1;
            config.maps = new long[3]{7001,7002,7003};
            config.minNumber = 0; //0为不限最大人数
            config.maxNumber = 0; //0为不限最少人数
            return config;
        }
    }
}