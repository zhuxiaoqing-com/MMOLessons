using System;
using System.IO;
using System.Collections.Generic;
using ProtoBuf;
using ET;
namespace MMOGame
{
    //客户端请求在当前账号下创建新的角色
    [MessageHandler]
    public class CreateNewCharacter : AMRpcHandler<CreateNewCharacter_C2G, CharacterMessage_G2C>
    {
        protected override async ETTask Run(Session session, CreateNewCharacter_C2G request, CharacterMessage_G2C response, Action reply)
        {
            User user = session.GetComponent<SessionUserComponent>().User;
            // Log.Info($"Create chara sessionId:................{session.InstanceId}");
            //验证Session
            if (!GateHelper.SignSession(session.DomainScene(),user.UserId))
            {
                response.Error = ErrorCode.ERR_UserNotOnline;
                reply();
                return;
            }

            // 限制最多可创建多少角色处理
            // int max =  10;
            // if(request.Index > max){
            //     response.Error = ErrorCode.ERR_CannotCreateMoreCharacter;
            //     reply();
            //     return;
            // }
            
            DBComponent db = NetMgr.db(session);
            GamerInfo gamerInfo = await db.Query<GamerInfo>(user.UserId);
            int zone = session.DomainZone();

            //检查角色名是否可用
            //得到全区服的此名称角色，需遍历排除不能同zone
            List<CharacterInfo> result = await db.QueryJson<CharacterInfo>($"{{Name:'{request.Name}'}}");
            foreach(var a in result)
            {
                if(a.Zone == zone)
                {
                    //出现同名角色
                    response.Error = ErrorCode.ERR_CreateNewCharacter;
                    reply();
                    return;
                }
            }

            //新建角色数据 
            CharacterInfo character = DataFactory.CreateWithId<CharacterInfo>(request.Name);
            character.UserId = gamerInfo.Id;
            character.Id = character.Id;
            character.Zone = zone;
            character.Race = request.Race;
            character.Class = request.Class;
            character.Name = request.Name;
            character.Level = 1;
            character.Map = 1001;
            character.Region = 03; 
            character.X = request.X; 
            character.Y = request.Y;
            character.Z = request.Z;
            character.Money = 0;
            character.Mail = 0;

            //新角色默认装备
            List<GlobalInfo> equipInfo = await db.QueryJson<GlobalInfo>($"{{Type:'{request.Class}Equip'}}");
            foreach(GlobalInfo row in equipInfo)
            {
                character.Equipments = Serializer.DeepClone(row.Equipments);
                
                //构建同样的返回数据,减少前端再查询一次此角色数据
                response.Character = DataHelper.CharacterMsgByData(character);
            }

            // 更新用户数据,最近一次在玩角色，所在区所
            gamerInfo.LastZone = zone;
            gamerInfo.LastChrara = character.Id;

            //存储数据
            await db.Save(character);
            await db.Save(gamerInfo);

            reply();
            await ETTask.CompletedTask;
            
        }
    }
}