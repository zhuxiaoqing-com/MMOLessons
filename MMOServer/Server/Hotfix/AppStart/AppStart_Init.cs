
using System.Collections.Generic;
using System.Net;
using MMOGame;
namespace ET
{
    public class AppStart_Init: AEvent<EventType.AppStart>
    {
        protected override async ETTask Run(EventType.AppStart args)
        {
            Game.Scene.AddComponent<ConfigComponent>();
            await ConfigComponent.Instance.LoadAsync();

            // 通过命令行参数指定进程id,获取StartProcessConfig
            StartProcessConfig processConfig = StartProcessConfigCategory.Instance.Get(Game.Options.Process);
            
            Game.Scene.AddComponent<TimerComponent>();
            Game.Scene.AddComponent<OpcodeTypeComponent>();
            Game.Scene.AddComponent<MessageDispatcherComponent>();
            Game.Scene.AddComponent<CoroutineLockComponent>();
            // 发送普通actor消息
            Game.Scene.AddComponent<ActorMessageSenderComponent>();
            // 发送location actor消息
            Game.Scene.AddComponent<ActorLocationSenderComponent>();
            // 访问location server的组件
            Game.Scene.AddComponent<LocationProxyComponent>();
            Game.Scene.AddComponent<ActorMessageDispatcherComponent>();
            // 数值订阅组件
            Game.Scene.AddComponent<NumericWatcherComponent>();
            
            Game.Scene.AddComponent<NetThreadComponent>();

            // int zone = 1;
            // 练习从SceneConfig查区编号的所有网关，及外网端口
            // 从SceneConfig查区编号的所有realm，及外网端口
            // var realmConfig = StartSceneConfigCategory.Instance.Realms[zone];
            // var gateConfig = StartSceneConfigCategory.Instance.Gates[zone];
            // foreach(StartSceneConfig realm in realmConfig){
            //     Log.Info($"Realm Name:{realm.Name}..........OuterPort: {realm.OuterPort}");
            // }
            // foreach(StartSceneConfig gate in gateConfig){
            //     Log.Info($"Realm Name:{gate.Name}...........OuterPort: {gate.OuterPort}");
            // }

            // 练习从SceneConfig查区编号的所有Map，及外网端口
            // var mapSceneConfig = StartSceneConfigCategory.Instance.Maps[zone];
            // foreach(StartSceneConfig mapScene in mapSceneConfig){
            //     Log.Info($"Map Name:{mapScene.Name}...........OuterPort: {mapScene.OuterPort}");
            // }

            // 练习从MapConfig查地图区域的MapIndex,获取目标mapSceneConfig
            // var mapConfig = StartMapConfigCategory.Instance.Get(1002);
            // var tarMapSceneConfig = mapSceneConfig[mapConfig.MapIndex];
            // Log.Info($"Map Name:{tarMapSceneConfig.Name}...........InnerIPOutPort: {tarMapSceneConfig.InnerIPOutPort}");

            // 从ZoneConfig查区编号的数据库地址与库名
            // var zoneConfig = StartZoneConfigCategory.Instance.Get(zone);
            // Log.Info($"Zone DB:{zoneConfig.DBConnection}........... {zoneConfig.DBName}");

            // var proccesConfig = StartProcessConfigCategory.Instance.Get(gateConfig[0].Process);
            // 拿到进程号，从ProccesConfig查出内网端口
            //Log.Info($"procces InnerPort............... {proccesConfig.InnerPort}");

            // 拿到进程号，从ProccesConfig查出主机号，从StartMachineConfig查出内外网ip地址
            // var machineConfig = StartMachineConfigCategory.Instance.Get(proccesConfig.MachineId);
            // Log.Info($"Machine InnerIP:{machineConfig.InnerIP}........OuterIP {machineConfig.OuterIP}");

            switch (Game.Options.AppType)
            {
                case AppType.Server:
                {
                    Game.Scene.AddComponent<NetInnerComponent, IPEndPoint>(processConfig.InnerIPPort);

                    var startConfigs = StartSceneConfigCategory.Instance.GetByProcess(Game.Options.Process);
                    foreach (StartSceneConfig startConfig in startConfigs)
                    {
                        // Log.Info($"server Zone........................ {startConfig.Zone}");
                        Scene scene = await SceneFactory.Create(Game.Scene, startConfig.Id, startConfig.InstanceId, startConfig.Zone, startConfig.Name,
                            startConfig.Type, startConfig);
                        NetMgr.Scenes.Add(scene);
                    }
                    break;
                }
                case AppType.Watcher:
                {
                    StartMachineConfig startMachineConfig = WatcherHelper.GetThisMachineConfig();
                    WatcherComponent watcherComponent = Game.Scene.AddComponent<WatcherComponent>();
                    watcherComponent.Start(Game.Options.CreateScenes);
                    Game.Scene.AddComponent<NetInnerComponent, IPEndPoint>(NetworkHelper.ToIPEndPoint($"{startMachineConfig.InnerIP}:{startMachineConfig.WatcherPort}"));
                    break;
                }
                case AppType.GameTool:
                    break;
            }

            if (Game.Options.Console == 1)
            {
                Game.Scene.AddComponent<ConsoleComponent>();
            }
        }
    }
}