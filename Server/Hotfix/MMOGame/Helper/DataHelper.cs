using UnityEngine;
using System;
using System.Reflection;
using ET;
namespace MMOGame
{
    public static class DataHelper
    {
        public static ET.CharacterInfo CharacterToMessage(CharacterInfo info){
            string json = JsonHelper.ToJson(info);
            ET.CharacterInfo chara = JsonHelper.FromJson<ET.CharacterInfo>(json);
            return chara;
        }

        
    }
}