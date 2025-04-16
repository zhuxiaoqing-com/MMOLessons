
using System;

using ET;
namespace MMOGame
{
    [ActorMessageHandler]
    public class PlayerOnline : AMActorHandler<Scene,PlayerOnline_G2R>
    {
        protected override async ETTask Run(Scene scene, PlayerOnline_G2R message)
        {
            Log.Info($">>>>>>>>>>>>>>>>>>>>>{scene.Name}");
            /*OnlineComponent onlineComponent = scene.GetComponent<OnlineComponent>();
            string gateApp = onlineComponent.GetGateApp(message.UserId);

            //检查玩家是否在线 如不在线则添加
            if ( string.IsNullOrEmpty(gateApp))
            {
                onlineComponent.Remove(message.UserId);
            }
            else
            {
                Log.Error("玩家已在线 Realm服务器收到重复上线请求的异常");
            }
            onlineComponent.Add(message.UserId, message.GateApp);*/
            await ETTask.CompletedTask;
        }
    }
}
