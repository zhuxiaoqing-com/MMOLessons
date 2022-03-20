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

        public static SpriteInfo SpriteByData(ET.SpriteInfo info){
            // 将类转换为结构
            string json = JsonHelper.ToJson(info);
            SpriteInfo sprite = JsonHelper.FromJson<SpriteInfo>(json);
            return sprite;
        }

    }
}