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

            // 向服务端发送一条打招呼消息
            TestMessage_S2C serverMessage = (TestMessage_S2C)await NetMgr.CallRealm(
                new TestMessage_C2S(){  Info = "初次见面，你好Server..."});
            Log.Info(serverMessage.Message);

            // 向服务端发送获取指定用户id，角色id的角色信息数据
            TestCharacter_G2C charaMsg = (TestCharacter_G2C)await NetMgr.CallRealm(
                new TestGetCharacter_C2G(){
                    UserId = 101656316712,
                    CharaId = 101656316731
                }
            );

            
            Game.EventSystem.Publish(new EventType.AppStartInitFinish() { ZoneScene = zoneScene });
        }
    }
}
