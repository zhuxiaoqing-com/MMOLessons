
using System;
using ET;
namespace MMOGame
{
    [ActorMessageHandler]
    public class GetLoginKeyHandler : AMActorRpcHandler<Scene,GetLoginKey_R2G, GetLoginKey_G2R>
    {
        protected override async ETTask Run(Scene scene, GetLoginKey_R2G request, GetLoginKey_G2R response,Action reply)
        {
            // 随机生成一个key，与账号id也就是UserId进行绑定，返回这个key
            // key可能重复的问题，自行解决这里不偏题了
            long key = RandomHelper.RandInt64();
            scene.GetComponent<SessionKeyComponent>().Add(key, request.Account);
            response.Key = key;
            response.GateApp = scene.Name;
            reply();

            await ETTask.CompletedTask;
        }
    }
}