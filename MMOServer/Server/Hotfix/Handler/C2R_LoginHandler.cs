using System;
using System.Net;
using System.Collections.Generic;
using MongoDB.Bson;

using ET;
namespace MMOGame
{
    [MessageHandler]
    public class LoginHandler : AMRpcHandler<Login_C2R, Login_R2C>
    {
        protected override async ETTask Run(Session session, Login_C2R request,Login_R2C response,Action reply)
        {
            // 练习，直接跳过账号密码验证

            // realm 分配网关,可以随机分配，也可以指定分配,这里随机分配一个1区的网关
            StartSceneConfig gateConfig = RealmGateAddressHelper.GetGate(session.DomainZone());
            string outerAddress = gateConfig.OuterIPPort.ToString();
            Log.Info($"Gate OuterIPProt........................ {gateConfig.OuterIPPort}");
            
            GetLoginKey_G2R message = (GetLoginKey_G2R) await MessageHelper.CallActor(gateConfig.InstanceId,
                new GetLoginKey_R2G() { Account = 101631490427 });
            
            response.Address = outerAddress;
            response.Key = message.Key;
            response.GateApp = message.GateApp;
            reply();

            await ETTask.CompletedTask;
        }
    }
}