using System.Collections.Generic;
using System;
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
            ExitMap_M2C g2cEntmap = (ExitMap_M2C)await NetMgr.Gate.Call(
                new ExitMap_C2M());

            // 重设当前角色，移除Unit
            NetMgr.zoneScene.GetComponent<UnitComponent>().Remove(UnitComponent.Instance.MyUnit.Id);
        }

        public static async ETTask SendTargetMessage(uint netId)
        {
            NetMgr.Gate.Send(new SelectTarget_C2M(){
                TargetNetId = (int)netId
            });
            await ETTask.CompletedTask;
        }

        static Move last;
        public static void SendMoveMessage(Move move)
        {
            if(!last.Equals(move)){
                NetMgr.Gate.Send(new InputMove_C2M(){
                    State = (ET.StateInfo)move.state,
                    MovePosition = move.position.ToV3Info(),
                    YRotation = move.yRotation,
                    NSpeed = move.nSpeed,
                    JumpLeg = move.jumpLeg
                });
            }
            last = move;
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

    }
}