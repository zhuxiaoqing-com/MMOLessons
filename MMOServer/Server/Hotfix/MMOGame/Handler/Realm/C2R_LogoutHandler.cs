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
        protected override async ETVoid Run(Session session, Logout_C2G message)
        {
            //玩家退出登录
            await RealmHelper.KickOutPlayer(session.DomainScene(),message.UserId);
        }
    }
}