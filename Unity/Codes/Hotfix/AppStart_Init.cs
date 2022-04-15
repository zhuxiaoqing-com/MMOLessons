using Mirror;
namespace ET
{
    public class AppStart_Init: AEvent<EventType.AppStart>
    {
        protected override async ETTask Run(EventType.AppStart args)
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
            Game.Scene.AddComponent<AIDispatcherComponent>();

            // StateFrameSync
            Game.Scene.AddComponent<LSF_CmdDispatcherComponent>();
            Game.Scene.AddComponent<LSF_TickDispatcherComponent>();
            
            await ResourcesComponent.Instance.LoadBundleAsync("unit.unity3d");
            UnitConfig unitConfig = UnitConfigCategory.Instance.Get(1001);
			Log.Debug($"config {JsonHelper.ToJson(unitConfig)}");
            
            Scene zoneScene = SceneFactory.CreateZoneScene(1, "Game", Game.Scene);
            NetMgr.zoneScene = zoneScene;

            GlobalComponent.Instance.Global.gameObject.AddComponent<MMOManager>();
            Mgr.RPG.FindUnitPrefabs(MMOManager.Instance.FindUnitPrefabs());
            
            Log.Debug($"MMO localCharaId:{Mgr.MMO.CharaId}");
            
            await ETTask.CompletedTask;
            //await Game.EventSystem.PublishAsync(new EventType.AppStartInitFinish() { ZoneScene = zoneScene });
        }
    }
}
