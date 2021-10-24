
using System.Net;
using MMOGame;
namespace ET
{
    public static class SceneFactory
    {
        public static async ETTask<Scene> Create(Entity parent, string name, SceneType sceneType)
        {
            long instanceId = IdGenerater.Instance.GenerateInstanceId();
            return await Create(parent, instanceId, instanceId, parent.DomainZone(), name, sceneType);
        }
        
        public static async ETTask<Scene> Create(Entity parent, long id, long instanceId, int zone, string name, SceneType sceneType, StartSceneConfig startSceneConfig = null)
        {
            await ETTask.CompletedTask;
            Scene scene = EntitySceneFactory.CreateScene(id, instanceId, zone, sceneType, name, parent);

            scene.AddComponent<MailBoxComponent, MailboxType>(MailboxType.UnOrderMessageDispatcher);
            // db组件
			scene.AddComponent<MMOGame.DBComponent,string,string>("mongodb://127.0.0.1:27017/","MMOGame01");

            switch (scene.SceneType)
            {
                case SceneType.Realm:
                    scene.AddComponent<NetInnerComponent>();
                    Entity kcpRealm = scene.AddComponent<NetKcpComponent, IPEndPoint>(startSceneConfig.OuterIPPort);
                    NetMgr.NetComponents.Add(name,kcpRealm);
                    scene.AddComponent<OnlineComponent>().Clear();
                    break;
                case SceneType.Gate:
                    scene.AddComponent<NetInnerComponent>();
                    Entity kcpGate = scene.AddComponent<NetKcpComponent, IPEndPoint>(startSceneConfig.OuterIPPort);
                    NetMgr.NetComponents.Add(name,kcpGate);
                    scene.AddComponent<SessionKeyComponent>();
                    scene.AddComponent<UserComponent>();
                    //scene.AddComponent<MMOComponent>();
                    break;
                case SceneType.Map:
                    scene.AddComponent<NetInnerComponent>();
                    scene.AddComponent<UnitComponent>();
                    scene.AddComponent<RoomComponent>();
                    //scene.AddComponent<RecastPathComponent>();
                    break;
                case SceneType.Location:
                    scene.AddComponent<LocationComponent>();
                    break;
            }

            return scene;
        }
    }
}