using UnityEngine;
using System;
using System.Reflection;
using ET;
namespace MMOGame
{
    public static class DataHelper
    {
        public static ET.CharacterInfo CharacterMsgByData(CharacterInfo info){
            string json = JsonHelper.ToJson(info);
            ET.CharacterInfo chara = JsonHelper.FromJson<ET.CharacterInfo>(json);
            return chara;
        }

        public static Sprite SpriteFormat(Scene scene,SpriteConfig spriteConfig)
		{
            Assembly assem = typeof(DataHelper).Assembly;
            SpriteComponent spriteComponent = scene.GetComponent<SpriteComponent>();

            Type t = assem.GetType("MMOGame." + spriteConfig.Class);
            // Type转类型参数,创建Sprite
            // MethodInfo mi = spriteComponent.GetType().GetMethod("AddChildForType").MakeGenericMethod(new Type[] { t });
            // Sprite sprite = (Sprite)mi.Invoke(spriteComponent,new object[] { false });
            
            Sprite sprite = spriteComponent.AddChildForType<Sprite>(t);
            spriteComponent.Add(sprite);

            sprite.Class = spriteConfig.Class;
            sprite.Name = spriteConfig.Name;
            sprite.type = spriteConfig.Type;
            sprite.mapId = spriteConfig.MapId;
            sprite.Position = new Vector3(spriteConfig.X,spriteConfig.Y,spriteConfig.Z);
            sprite.Rotation = Quaternion.Euler(new Vector3(0,spriteConfig.Rotation,0));
            // ...
            return sprite;
        }

        
    }
}