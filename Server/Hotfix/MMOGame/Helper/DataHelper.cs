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

        public static RoleBase RoleFormat(Room room,SpriteConfig roleConfig)
		{
            Assembly assem = typeof(DataHelper).Assembly;
            RoleComponent roleComponent = room.GetComponent<RoleComponent>();

            Type t = assem.GetType("MMOGame." + roleConfig.Class);
            // Type转类型参数,创建Sprite
            // MethodInfo mi = spriteComponent.GetType().GetMethod("AddChildForType").MakeGenericMethod(new Type[] { t });
            // Sprite sprite = (Sprite)mi.Invoke(spriteComponent,new object[] { false });
            
            RoleBase role = roleComponent.AddChildForType<RoleBase>(t);
            roleComponent.Add(role);

            role.Class = roleConfig.Class;
            role.Name = roleConfig.Name;
            role.type = roleConfig.Type;
            role.mapId = roleConfig.MapId;
            role.Position = new Vector3(roleConfig.X,roleConfig.Y,roleConfig.Z);
            role.Rotation = Quaternion.Euler(new Vector3(0,roleConfig.Rotation,0));
            // ...
            return role;
        }

        public static SkillData SKillFormat(SkillConfig skillConfig)
		{
            Assembly assem = typeof(DataHelper).Assembly;
            SkillData skill = (SkillData)Activator.CreateInstance(assem.GetType("MMOGame." + skillConfig.Class));

            skill.SkillId = (int)skillConfig.Id;
            skill.Name = skillConfig.Name;
            skill.type = skillConfig.Type;
            skill.isPassive = skillConfig.IsPassive==1?true:false;
            skill.learnDefault = skillConfig.LearnDefault==1?true:false;
            skill.LearnPoint = skillConfig.LearnPoint;
            skill.requiredLevel = new LinearInt(){baseValue = 0,bonusPerLevel = skillConfig.requiredLevel};
            skill.requiredWeaponCategory = skillConfig.requiredWeapon;
            skill.maxLevel = skillConfig.maxLevel;
            skill.costs = new LinearInt(){baseValue = 0,bonusPerLevel = skillConfig.costs};
            skill.castTime = new LinearFloat(){baseValue = skillConfig.castTime,bonusPerLevel =0};
            skill.cooldown = new LinearFloat(){baseValue = skillConfig.cooldown,bonusPerLevel = 0};
            skill.skillValue = new LinearInt(){baseValue = skillConfig.skillValue,bonusPerLevel = skillConfig.bonusPerLevel};
            // ...
            return skill;
        }
    }
}