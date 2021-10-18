using UnityEngine;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System;
using System.IO;
using ProtoBuf;
using ET;
using Mirror;
// 网关服务帮助，玩家账号中创建角色，获取角色，账号退出

namespace MMOGame
{
    public static class GateHelper
    {
        public static async ETVoid Logout()
        {
            Manager.RPG.ClearPlayerList();
            NetMgr.Gate.Send(new Logout_C2G(){UserId = NetMgr.MyUser.GamerId});
            await ETTask.CompletedTask;
        }

        public static async ETVoid GetCharacters()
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
                
                // 调用选角界面全部角色预览
                Manager.RPG.LoadAllPreview(characters.ToArray());
            }
        }

        public static async ETVoid CreateCharacter(string name,string className,int index=0)
        {
            CreateRolePanel create = Manager.RPG.mUIFacade.GetUIPanel(StringManager.CreateRolePanel) as CreateRolePanel;
            // Max表示希望限制创建多少个角色，如果不传Max值最多可以创建100角色
            CharacterMessage_G2C message = (CharacterMessage_G2C)await NetMgr.Gate.Call(new CreateNewCharacter_C2G(){
                UserId = NetMgr.MyUser.GamerId,Class = className,Name = name,Max = 5});
            
            if (message.Error == ErrorCode.ERR_CharacterAlreadyRegisted)
            {
                create.prompt.text = CDesc.RegFailed;
                create.ResetCreate();
                return;
            }
                            
            CharacterInfo chara = CharacterByData(message.Character);
            
            // 返回选角界面
            create.BackToPanel();
            // Game.EventSystem.Run(EventIdType.CharaCreateFinish);
        }

        public static CharacterInfo CharacterByData(ET.CharacterInfo info){
            // 将类转换为结构
            string json = JsonHelper.ToJson(info);
            CharacterInfo chara = JsonHelper.FromJson<CharacterInfo>(json);

            return chara;
        }
    }
}