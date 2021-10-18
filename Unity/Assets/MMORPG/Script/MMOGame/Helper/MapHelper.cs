using System;
using ET;
using Mirror;
using UnityEngine;
using ProtoBuf;
// 地图服务帮助，进入退出游戏地图，地图场景数据同步

namespace MMOGame
{
    public static class MapHelper
    {
        public static async ETVoid EnterMapAsync()
        {
            try
            {
                // // 加载场景资源
                // await Game.Scene.GetComponent<ResourcesComponent>().LoadBundleAsync("map.unity3d");
                
                // // 切换到map场景
                // using (SceneChangeComponent sceneChangeComponent = Game.Scene.AddComponent<SceneChangeComponent>())
                // {
                //     await sceneChangeComponent.ChangeSceneAsync(SceneType.Map+"1001");
                // }

                // 本课未采用加载其它场景进入地图（只有一个场景）
                

                // 向服务器请求进入地图场景
                // 进入场景后，再去请求服务器，会从map返回CreateUnits到前端
                // 再创建角色模型，这样不会让加载场景与创建角色模型卡在一起进行
                EnterMap_G2C g2cEntmap = await NetMgr.Gate.Call(
                    new EnterMap_C2G(){MapId = 1001,CharaId = Manager.RPG.CharaId}) as EnterMap_G2C;

                //Game.EventSystem.Publish(new EventIdType.EnterMapFinish());
            }
            catch (Exception e)
            {
                Log.Error(e);
            }	
        }

        public static async ETVoid Back2LobbyAsync()
        {
            try
            {
                // 切换到选角大厅场景
                using (SceneChangeComponent sceneChangeComponent = Game.Scene.AddComponent<SceneChangeComponent>())
                {
                    await sceneChangeComponent.ChangeSceneAsync(SceneType.Lobby.ToString());
                }

                // 重设当前角色，移除Unit
                // Manager.RPG.ResetPlayer();
                Game.Scene.GetComponent<UnitComponent>().Remove(UnitComponent.Instance.MyUnit.Id);
                
                // Game.EventSystem.Run(EventIdType.BackLobby);
            }
            catch (Exception e)
            {
                Log.Error(e);
            }	
        }
    }
}