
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

            // 要发布到服务器上时，把realm,gate的ip绑定到0.0.0.0
            //IPEndPoint outIPPort = new IPEndPoint(IPAddress.Parse("0.0.0.0"),startSceneConfig.OuterIPPort.Port);

            switch (scene.SceneType)
            {
                case SceneType.Realm:
                    
                    Entity kcpRealm = scene.AddComponent<NetKcpComponent, IPEndPoint, int>(startSceneConfig.OuterIPPort, SessionStreamDispatcherType.SessionStreamDispatcherServerOuter);
                    NetMgr.NetComponents.Add(name,kcpRealm);
                    scene.AddComponent<OnlineComponent>().Clear();
                    break;
                case SceneType.Gate:
                    Entity kcpGate = scene.AddComponent<NetKcpComponent, IPEndPoint, int>(startSceneConfig.OuterIPPort, SessionStreamDispatcherType.SessionStreamDispatcherServerOuter);
                    NetMgr.NetComponents.Add(name,kcpGate);
                    scene.AddComponent<SessionKeyComponent>();
                    scene.AddComponent<UserComponent>();
                    break;
                case SceneType.Map:
                    scene.AddComponent<PlayerComponent>();
                    scene.AddComponent<RoomManagerComponent>();
                    scene.AddComponent<MMOConfigComponent>();
                    scene.AddComponent<AOIManagerComponent>();
                    break;
                case SceneType.Location:
                    scene.AddComponent<LocationComponent>();
                    break;
            }

            return scene;
        }
    }
}