using System;
using System.Net;
using System.Collections.Generic;
using MongoDB.Bson;

using ET;
namespace MMOGame
{
    [MessageHandler]
    public class LogoutHandler : AMHandler<Logout_C2G>
    {
        protected override void Run(Session session, Logout_C2G message)
        {
            RunAsync(session,message).Coroutine();
        }
        protected async ETTask RunAsync(Session session, Logout_C2G message)
        {
            //玩家退出登录
            await RealmHelper.KickOutPlayer1(session.DomainScene(),message.UserId);
        }
    }
}