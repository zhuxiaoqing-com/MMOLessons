using System;
using System.Collections.Generic;

using ET;
namespace MMOGame
{
    //客户端请求在当前账号下创建的角色
    [MessageHandler]
    public class GetCharacter : AMRpcHandler<GetCharacter_C2G, CharacterMessage_G2C>
    {
        protected override async ETTask Run(Session session, GetCharacter_C2G request, CharacterMessage_G2C response, Action reply)
        {
            User user = session.GetComponent<SessionUserComponent>().User;
            // 验证Session
            if (!GateHelper.SignSession(session.DomainScene(),user.Id))
            {
                response.Error = ErrorCode.ERR_UserNotOnline;
                reply();
                return;
            }

            DBComponent db = NetMgr.db(session);
            List<CharacterInfo> characters = await db.QueryJson<CharacterInfo>($"{{UserId:{request.UserId},_id:{request.CharaId}}}");
            List<InventoryInfo> inventorys = await db.QueryJson<InventoryInfo>($"{{CharaId:{request.CharaId}}}");
            
            CharacterInfo character = characters[0];
            if(inventorys.Count>0) character.Inventory = inventorys[0];

            response.Character = DataHelper.CharacterToMessage(character);
        
            reply();
            await ETTask.CompletedTask;
        }
    }
}