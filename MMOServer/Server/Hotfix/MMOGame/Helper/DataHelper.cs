using System.IO;
using System.Collections.Generic;
using ProtoBuf;
using System.Net;

using ET;
namespace MMOGame
{
    public static class DataHelper
    {
        public static ET.CharacterInfo CharacterMsgByData(CharacterInfo character){
            // 将类转换为结构
            string json = JsonHelper.ToJson(character);
            ET.CharacterInfo charaMsg = JsonHelper.FromJson<ET.CharacterInfo>(json);
            return charaMsg;
        }
    }
}