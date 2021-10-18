using System;
using System.Net;
using System.Collections.Generic;
using MongoDB.Bson;

using ET;
namespace MMOGame
{
    [MessageHandler]
    public class RegisterHandler : AMRpcHandler<Register_C2R, Register_R2C>
    {
        protected override async ETTask Run(Session session, Register_C2R request,Register_R2C response, Action reply)
        {
            DBComponent db = NetMgr.db(session);

            //验证假定的账号和密码
            List<AccountInfo> result = await db.QueryJson<AccountInfo>($"{{Account:'{request.Account}'}}");
            if (result.Count >= 1)
            {
                response.Error = ErrorCode.ERR_AccountAlreadyRegisted;
                reply();
                return;
            }

            // 前端请求有分区号,生成指定分区账号ID,否则生成随机分区账号ID
            AccountInfo newAccount = DataFactory.CreateWithId<AccountInfo>();
            
            newAccount.Account = request.Account;
            newAccount.Password = request.Password;
            await db.Save(newAccount);

            // 生成玩家的用户信息
            GamerInfo newGamer = DataFactory.CreateWithId<GamerInfo>(newAccount.Id, request.Account);

            await db.Save(newGamer);
            Log.Info($"realm:注册账号成功！..................{newAccount.Account}");

            reply();
            await ETTask.CompletedTask;
        }
    }
}