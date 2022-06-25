using MMOGame;
namespace ET
{
    public static class SceneFactory
    {
        public static Scene CreateZoneScene(int zone, string name, Entity parent)
        {
            Scene zoneScene = EntitySceneFactory.CreateScene(Game.IdGenerater.GenerateInstanceId(), zone, SceneType.Zone, name, parent);
            zoneScene.AddComponent<ZoneSceneFlagComponent>();
            NetMgr.NetKcp = zoneScene.AddComponent<NetKcpComponent, int>(SessionStreamDispatcherType.SessionStreamDispatcherClientOuter);

            zoneScene.AddComponent<ObjectWait>();
            zoneScene.AddComponent<UserComponent>();
            NetMgr.roomMgr = zoneScene.AddComponent<RoomManagerComponent>();
            NetMgr.zoneScene = zoneScene;
            
            //Game.EventSystem.Publish(new EventType.AfterCreateZoneScene() {ZoneScene = zoneScene});
            return zoneScene;
        }
    }
}