using Mirror;
namespace ET
{
    [Event]
    public class AppStart_Init: AEvent<EventType.AppStart>
    {
        protected override void Run(EventType.AppStart args)
        {
            RunAsync(args).Coroutine();
        }
        
        private async ETTask RunAsync(EventType.AppStart args)
        {
            Game.Scene.AddComponent<TimerComponent>();
            Game.Scene.AddComponent<CoroutineLockComponent>();

            // 加载配置
            Game.Scene.AddComponent<ResourcesComponent>();
            await ResourcesComponent.Instance.LoadBundleAsync("config.unity3d");
            Game.Scene.AddComponent<ConfigComponent>();
            ConfigComponent.Instance.Load();
            ResourcesComponent.Instance.UnloadBundle("config.unity3d");
            
            Game.Scene.AddComponent<OpcodeTypeComponent>();
            Game.Scene.AddComponent<MessageDispatcherComponent>();
            
            Game.Scene.AddComponent<NetThreadComponent>();
            Game.Scene.AddComponent<SessionStreamDispatcher>();
            Game.Scene.AddComponent<ZoneSceneManagerComponent>();
            
            Game.Scene.AddComponent<GlobalComponent>();
            Game.Scene.AddComponent<NumericWatcherComponent>();
            Game.Scene.AddComponent<AIDispatcherComponent>();


            await ResourcesComponent.Instance.LoadBundleAsync("unit.unity3d");
            
            Scene zoneScene = SceneFactory.CreateZoneScene(1, "Game", Game.Scene);

            GlobalComponent.Instance.Global.gameObject.AddComponent<MMOManager>();
            Mgr.RPG.FindUnitPrefabs(MMOManager.Instance.FindUnitPrefabs());
            
            Log.Debug($"MMO localCharaId:{Mgr.MMO.CharaId}");

            // 通信练习1 向realm 获取LoginKey的练习,只是通信练习服务端也不验证用户名密码的，随便账号，密码
            Login_R2C messageRealm = (Login_R2C)await NetMgr.CallRealm(
                new Login_C2R { Account = "xxx", Password = "111" });
            Log.Info($"gateAddress:{messageRealm.Address}..............gateKey:{messageRealm.Key}");

            // 通信练习2 向网关请求进入1001地图并在1001所在的地图服务器上创建unit的练习
            // 创建与保存网关session
            NetMgr.gateAddress = messageRealm.Address;
            EnterMap_G2C g2cEntermap = (EnterMap_G2C)await NetMgr.NewGate.Call(
                 new EnterMap_C2G(){MapId = 1001});
            Log.Info($"{g2cEntermap.Message}");

            // 通信练习3 向网关请求将unit转换到地图1002
            Actor_TransferResponse_M2C transer = (Actor_TransferResponse_M2C)await NetMgr.Gate.Call(
                new Actor_TransferRequest_C2M(){MapId = 1002});
            Log.Info($"{transer.Message}");

            
            Game.EventSystem.Publish(new EventType.AppStartInitFinish() { ZoneScene = zoneScene });
        }
    }
}
