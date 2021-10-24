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
            DBComponent db = NetMgr.db(session);
            //有多种操作数据库的方式 Json字符串模式可以提供多个条件/ID查找模式可以以Entity.Id查找：
            //GamerInfo gamerInfo = await dbProxy.Query<GamerInfo>(gamer.UserID, false);
            //先声明一个数据库操作Entity对象AccountInfo

            //验证请求的账号和密码
            List<AccountInfo> result = await db.QueryJson<AccountInfo>($"{{Account:'{request.Account}',Password:'{request.Password}'}}");

            if (result.Count != 1)
            {
                response.Error = ErrorCode.ERR_AccountOrPasswordError;
                reply();
                return;
            }
            
            AccountInfo account = (AccountInfo)result[0];
            UserInfo userInfo = await db.Query<UserInfo>(account.Id);

            // realm 分配网关
            StartSceneConfig config = RealmGateAddressHelper.GetGate(session.DomainZone());
            Log.Info($"Gate OuterIPProt........................ {config.OuterIPPort}");

            // 已验证通过，可能存在其它地方有登录，要先踢下线
            // 判断用户是否在线，在线则踢下线
            string gateApp = session.DomainScene().GetComponent<OnlineComponent>().GetGateApp(account.Id);
            if (!string.IsNullOrEmpty(gateApp)){
                Scene scene = NetMgr.GetScene(config.Name);
                await RealmHelper.KickOutPlayer(scene,account.Id); //User以account.Id为UserId
            }

            GetLoginKey_G2R message = (GetLoginKey_G2R) await MessageHelper.CallActor(config.InstanceId,
                new GetLoginKey_R2G() { Account = account.Id });
            

            // *** 分配网关地址 *** //
            //可以根据网关服务器的负载分配网关地址给客户端，也可以随机分配，也可以指定分配
            string outerAddress = config.OuterIPPort.ToString();
            response.Address = outerAddress;
            response.Key = message.Key;
            response.GateApp = message.GateApp;
            reply();

            await ETTask.CompletedTask;
        }
    }
}