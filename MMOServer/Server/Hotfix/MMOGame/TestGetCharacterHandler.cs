using System;
using System.IO;
using System.Collections.Generic;
using ProtoBuf;
using ET;

namespace MMOGame
{
    //客户端请求在当前账号下创建的角色
    [MessageHandler]
    public class TestGetCharacter : AMRpcHandler<TestGetCharacter_C2G, TestCharacter_G2C>
    {
        protected override async ETTask Run(Session session, TestGetCharacter_C2G request, TestCharacter_G2C response, Action reply)
        {
            
            DBComponent db = NetMgr.db(session);
            List<CharacterInfo> characters = await db.QueryJson<CharacterInfo>($"{{UserId:{request.UserId},_id:{request.CharaId}}}");
            
            if(characters.Count>0){
                CharacterInfo character = characters[0] as CharacterInfo;
                // 数据对象转消息对象
                response.Character = CharacterMsgByData(character);
            }
            
            
            reply();
            await ETTask.CompletedTask;
        }

        public static ET.CharacterInfo CharacterMsgByData(CharacterInfo character){
            ET.CharacterInfo charaMsg = new ET.CharacterInfo(){
                Name = character.Name,
                UserId = character.UserId,
                Class = character.Class,
                Level = character.Level,
                Experience = character.Experience,
                Money = character.Money,
                Mail = character.Mail,
                Title = character.Title,
                Map = character.Map,
                Region = character.Region,
                X = character.X,
                Y = character.Y,
                Z = character.Z,
            };
            if(character.Equipments!=null) {
                MemoryStream ms = new MemoryStream();
            	Serializer.Serialize(ms, character.Equipments);
                charaMsg.Equipments.Add(Serializer.Deserialize<EquipInfo>(ms));
            }
            return charaMsg;
        }
    }
}