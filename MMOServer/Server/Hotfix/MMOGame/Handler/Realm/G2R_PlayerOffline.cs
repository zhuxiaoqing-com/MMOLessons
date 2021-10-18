
using System;

using ET;
namespace MMOGame
{
    [ActorMessageHandler]
    public class PlayerOffline : AMActorHandler<Scene,PlayerOffline_G2R>
    {
        protected override async ETTask Run(Scene scene, PlayerOffline_G2R message)
        {
            Log.Info($">>>>>>>>>>>>>>>>>>>>>{scene.Name}");
            Scene gateScene = NetMgr.GetScene(message.GateApp);
            OnlineComponent onlineComponent = gateScene.GetComponent<OnlineComponent>();
            //玩家下线
            onlineComponent.Remove(message.UserId);
            Log.Info($"玩家{message.UserId}下线");

            await ETTask.CompletedTask;
        }
    }
}
