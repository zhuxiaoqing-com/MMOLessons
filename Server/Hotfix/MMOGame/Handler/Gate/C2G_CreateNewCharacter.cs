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
        protected override async ETTask Run(Session session, CreateNewCharacter_C2G request,
            CharacterMessage_G2C response, Action reply)
        {
            User user = session.GetComponent<SessionUserComponent>().User;
            // Log.Info($"Create chara sessionId:................{session.InstanceId}");
            //验证Session
            if (!GateHelper.SignSession(session.DomainScene(), user.Id))
            {
                response.Error = ErrorCode.ERR_UserNotOnline;
                reply();
                return;
            }

            DBComponent db = NetMgr.db(session);
            UserInfo userInfo = await db.Query<UserInfo>(user.Id);
            int zone = session.DomainZone();

            //检查角色名是否可用
            //得到全区服的此名称角色，需遍历排除不能同zone
            List<CharacterInfo> result = await db.QueryJson<CharacterInfo>($"{{Name:'{request.Name}'}}");
            foreach (var a in result)
            {
                if (a.Zone == zone)
                {
                    //出现同名角色
                    response.Error = ErrorCode.ERR_CreateNewCharacter;
                    reply();
                    return;
                }
            }

            //新建角色数据 
            CharacterInfo character = DataFactory.CreateWithId<CharacterInfo>();
            character.UserId = userInfo.Id;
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
            if (equipInfo.Count > 0)
            {
                character.Equipments = Serializer.DeepClone(equipInfo[0].Items);
            }

            //构建同样的返回数据,减少前端再查询一次此角色数据
            // response.Character = DataHelper.CharacterMsgByData(character);


            //新角色默认背包
            List<GlobalInfo> inventoryInfo = await db.QueryJson<GlobalInfo>($"{{Type:'{request.Class}Inventory'}}");
            InventoryInfo inventory = DataFactory.CreateWithId<InventoryInfo>(character.Id);
            inventory.CharaId = character.Id;
            inventory.Gold = 100;
            inventory.Items = Serializer.DeepClone(inventoryInfo[0].Items);
            inventory.SlotNum = 50;

            // 更新用户数据,最近一次在玩角色，所在区所
            userInfo.LastZone = zone;
            userInfo.LastChrara = character.Id;

            //存储数据
            await db.Save(character);
            await db.Save(userInfo);
            await db.Save(inventory);

            reply();
            await ETTask.CompletedTask;
        }
    }
}