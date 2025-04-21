
using System;
using ET;
namespace MMOGame
{
    [ActorMessageHandler]
    public class GetLoginKeyHandler : AMActorRpcHandler<Scene,GetLoginKey_R2G, GetLoginKey_G2R>
    {
        protected override async ETTask Run(Scene scene, GetLoginKey_R2G request, GetLoginKey_G2R response,Action reply)
        {

           // KickOutPlayer.kick(scene, request.Account);
            
            long key = RandomHelper.RandInt64();
            scene.GetComponent<SessionKeyComponent>().Add(key, request.Account);
            response.Key = key;
            response.GateApp = scene.Name;
            reply();

            await ETTask.CompletedTask;
        }
        
    }
}