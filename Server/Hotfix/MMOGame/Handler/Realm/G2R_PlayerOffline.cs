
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
            /*OnlineComponent onlineComponent = scene.GetComponent<OnlineComponent>();
            //玩家下线
            onlineComponent.Remove(message.UserId);*/
            Log.Info($"玩家{message.UserId}下线");

            await ETTask.CompletedTask;
        }
    }
}
