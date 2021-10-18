using System;
using System.Collections.Generic;

using ET;
namespace MMOGame
{
    //客户端请求在当前账号下创建的角色
    [MessageHandler]
    public class GetCharacters : AMRpcHandler<GetCharacters_C2G, GetCharacters_G2C>
    {
        protected override async ETTask Run(Session session, GetCharacters_C2G request, GetCharacters_G2C response, Action reply)
        {
             User user = session.GetComponent<SessionUserComponent>().User;
            // 验证Session
            if (!GateHelper.SignSession(session.DomainScene(),user.UserId))
            {
                response.Error = ErrorCode.ERR_UserNotOnline;
                reply();
                return;
            }

            DBComponent db = NetMgr.db(session);
            List<CharacterInfo> characters = await db.QueryJson<CharacterInfo>($"{{UserId:{user.UserId}}}");
            foreach(CharacterInfo character in characters)
            {
                response.Characters.Add(DataHelper.CharacterMsgByData(character));
            }

            Log.Info($"返回角色列表................{characters.Count}");

            reply();
            await ETTask.CompletedTask;
            
            
        }
    }
}