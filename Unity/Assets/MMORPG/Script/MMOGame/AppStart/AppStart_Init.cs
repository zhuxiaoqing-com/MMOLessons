using System;
using ProtoBuf;
using System.IO;
using System.Collections.Generic;
using Mirror;
using ET;
using EventType = ET.EventType;
// AppStart_Init对象，决定ET前端程序的全局场景 Game.Scene 添加哪些组件
// 也在这里创建ET程序的局部 zoneScene
// SceneFactory.CreateZoneScene方法中，决定zoneScene添加哪些组件
namespace MMOGame
{
    public class AppStart_Init: AEvent<EventType.AppStart>
    {
        protected override async ETTask Run(EventType.AppStart args)
        {
            Game.Scene.AddComponent<TimerComponent>();
            Game.Scene.AddComponent<CoroutineLockComponent>();

            // 加载配置
            Game.Scene.AddComponent<ResourcesComponent>();
            ResourcesComponent.Instance.LoadBundle("config.unity3d");
            Game.Scene.AddComponent<ConfigComponent>();
            await ConfigComponent.Instance.LoadAsync();
            ResourcesComponent.Instance.UnloadBundle("config.unity3d");
            
            Game.Scene.AddComponent<OpcodeTypeComponent>();
            Game.Scene.AddComponent<MessageDispatcherComponent>();
            
            Game.Scene.AddComponent<NetThreadComponent>();
            Game.Scene.AddComponent<ZoneSceneManagerComponent>();
            Game.Scene.AddComponent<GlobalComponent>();
            Game.Scene.AddComponent<UnitComponent>();
            // Game.Scene.AddComponent<AIDispatcherComponent>();

            // 初始NetMgr
            Manager.Init();
            // 加载角色unit资源
            Manager.RPG.playerClasses = Manager.MMO.FindPlayerClasses();
            // Manager.RPG.entityClasses = Manager.MMO.FindEntityClasses();

            
            UnitConfig unitConfig = UnitConfigCategory.Instance.Get(1001);
			Log.Debug($"config {JsonHelper.ToJson(unitConfig)}");

            // 创建zoneScene
            Scene zoneScene = await SceneFactory.CreateZoneScene(1, "Game", Game.Scene);
            NetMgr.zoneScene = zoneScene;

            // 向服务端发送TestMessage消息测试
            // 练习C#的 byte,array,enum 转 protobuf的 ByteString,RepeatedField,enum
            // byte route = 1;
            // var attributes = new Dictionary<string, string>
            // {
            //     ["created_by"] = "Roubing",
            //     ["last_sended"] = DateTime.UtcNow.ToString(),
            // };
            // TestMessage_C2S callMessage = new TestMessage_C2S(){
            //     Info = "初次见面，你好Server...",
            //     Route = new byte[]{route},                       				// C# byte  -> netbuf bytes(byte[])
            //     Attributes = attributes                          				// C# Dictionary -> netbuf map(IDictionary)
            // };

            // Phones,Attributes两个字段是Repeated与Map类型，
            // 这两种没有公共setter，不能像Info,Route这样直接赋值
            // PhoneNumber[] phones = new PhoneNumber[]{           				  // enum类型强转
            //     new PhoneNumber{ Number= "1231231",Type = (PhoneType)Ptype.HOME},
            //     new PhoneNumber{ Number = "1277231",Type = (PhoneType)Ptype.WORK},
            // };
            
            // MemoryStream ms = new MemoryStream();
            // Serializer.Serialize(ms, phones);
            // callMessage.Phones.Add(Serializer.Deserialize<PhoneNumber>(ms));   // C# array -> netbuf repeated(List<T>)
            
            // TestMessage_S2C serverMessage = (TestMessage_S2C)await NetMgr.CallRealm(callMessage);
            // Log.Info(serverMessage.Message);

            // 向服务端发送获取指定用户id，角色id的角色信息数据
            // TestCharacter_G2C charaMsg = (TestCharacter_G2C)await NetMgr.CallRealm(
            //     new TestGetCharacter_C2G(){
            //         UserId = 101631490427,
            //         CharaId = 101631493434
            //     }
            // );
            // Log.Info(JsonHelper.ToJson(charaMsg.Character));


            // // 通信练习1 向realm 获取LoginKey的练习,只是通信练习服务端也不验证用户名密码的，随便账号，密码
            // Login_R2C messageRealm = (Login_R2C)await NetMgr.CallRealm(
            //     new Login_C2R { Account = "xxx", Password = "111" });
            // Log.Info($"gateAddress:{messageRealm.Address}..............gateKey:{messageRealm.Key}");
            
            // // 通信练习2 向网关请求进入1001地图并在1001所在的地图服务器上创建unit的练习
            // // 创建与保存网关session
            // NetMgr.gateAddress = messageRealm.Address;
            // EnterMap_G2C g2cEntermap = (EnterMap_G2C)await NetMgr.NewGate.Call(
            //      new EnterMap_C2G(){MapId = 1001});
            // Log.Info($"{g2cEntermap.Message}");

            // // 通信练习3 向网关请求将unit转换到地图1002
            // Actor_TransferResponse_M2C transer = (Actor_TransferResponse_M2C)await NetMgr.Gate.Call(
            //     new Actor_TransferRequest_C2M(){MapId = 1002});
            // Log.Info($"{transer.Message}");
            
            // await Game.EventSystem.Publish(new EventType.AppStartInitFinish() { ZoneScene = zoneScene });
        }
    }
    enum  Ptype{HOME = 1,WORK = 2}
}
