using System.Collections.Generic;
using ET;
using Mirror;

// 网关服务帮助，玩家账号中创建角色，获取角色，账号退出
namespace MMOGame
{
    public static class GateHelper
    {
        public static async ETTask Logout()
        {
            UserComponent userComponent =  NetMgr.zoneScene.GetComponent<UserComponent>();
            NetMgr.Gate.Send(new Logout_C2G(){UserId = userComponent.MyId});

            userComponent.Remove(userComponent.MyId);
            userComponent.MyId = 0;
            await ETTask.CompletedTask;
        }
        
        public static async ETTask GetCharacters()
        {
            // 请求角色列表
            GetCharacters_G2C message = (GetCharacters_G2C)await NetMgr.Gate.Call(new GetCharacters_C2G());
            
            // 还没有创建角色跳过
            if(message.Characters.Count>0){
                List<CharacterInfo> characters = new List<CharacterInfo>();
                foreach(ET.CharacterInfo info in message.Characters){
                    CharacterInfo character = CharacterByData(info);
                    characters.Add(character);
                }

                // >>CharaId 默认选择第一个角色为选中CharaId
                Mgr.MMO.CharaId = characters[0].Id;
                
                // >>process role 调用选角界面全部角色预览
                Mgr.RPG.LoadAllPreview(characters.ToArray());
            }
        }

        public static async ETTask CreateCharacter(string name,string className,int index=0)
        {
            Mgr.RPG.CreateCharaResponse(-1);

            UserComponent userCom =  NetMgr.zoneScene.GetComponent<UserComponent>();
            CharacterMessage_G2C message = (CharacterMessage_G2C)await NetMgr.Gate.Call(
                new CreateNewCharacter_C2G(){ UserId = userCom.MyId,Class = className,Name = name });
            
            Mgr.RPG.CreateCharaResponse(message.Error);
            if (message.Error == ErrorCode.ERR_CharacterAlreadyRegisted)
            {
                return;
            }
                            
            CharacterInfo chara = CharacterByData(message.Character);
        }

        public static CharacterInfo CharacterByData(ET.CharacterInfo info){
            // 将类转换为结构
            string json = JsonHelper.ToJson(info);
            CharacterInfo chara = JsonHelper.FromJson<CharacterInfo>(json);
            return chara;
        }
        
    }
}