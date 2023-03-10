using System.Collections.Generic;
using System.Linq;
using UnityEngine;

using ET;
namespace MMOGame
{
	public abstract class SkillData 
	{
		public int SkillId { get; set; }
        public string Class ;
		public string Name;
        public string type;
		public bool isPassive;
        public bool learnDefault;
        public int LearnPoint;
        public LinearInt requiredLevel;
        public int maxLevel;

        public LinearInt costs;
		public LinearFloat castTime;
		public LinearFloat cooldown;

        public LinearInt skillValue;

        public int physicalDamage;
        public int magicDamage;
        public LinearInt healthMaxBonus;
        public LinearInt manaMaxBonus;

        public string pType;

        public SkillData predecessor; 
        public int predecessorLevel = 1; 
		public LinearFloat castRange;
        public bool cancelCastIfTargetDied;
        public bool followupDefaultAttack = true;
        public bool allowMovement;
        
        public string requiredWeaponCategory;
        public LinearLong requiredExperience;
        
        public bool showCastBar; 

        bool CheckWeapon(RoleBase caster)
        {

            // 对武器的要求
            if (string.IsNullOrWhiteSpace(requiredWeaponCategory))
                return true;

            // 对武器类型的要求
            // if (caster.baseEquipment.GetEquippedWeaponCategory().StartsWith(requiredWeaponCategory))
            // {
            //     // 耐久度检查
            //     int weaponIndex = caster.baseEquipment.GetEquippedWeaponIndex();
            //     if (weaponIndex != -1)
            //     {
            //         return caster.baseEquipment.slots[weaponIndex].item.CheckDurability();
            //     }
            // }
            return false;
        }


        public virtual bool CheckSelf(RoleBase caster, int skillLevel)
        {
            // 有武器,hp, mp?
            return caster.health.current > 0 &&
                caster.mana.current >= costs.Get(skillLevel);
                // && CheckWeapon(caster);
        }

        // 2. 目标检查
        public abstract bool CheckTarget(RoleBase caster);

        // 3. 距离检查
        public abstract bool CheckDistance(RoleBase caster, int skillLevel, out Vector3 destination);

        // 4. 执行技能: deal damage, heal, launch projectiles, etc.
        public abstract void Apply(RoleBase caster,int skillId, int skillLevel);


        // caching /////////////////////////////////////////////////////////////////
        static Dictionary<int, SkillData> cache;
        public static Dictionary<int, SkillData> dict
        {
            get
            {
                // not loaded yet?
                if (cache == null)
                {
                    SkillData[] skills = MMOConfigComponent.AllSkill;

                    // 检查重复项，然后添加到缓存
                    List<string> duplicates = skills.ToList().FindDuplicates(skill => skill.Name);
                    if (duplicates.Count == 0)
                    {
                        cache = skills.ToDictionary(skill => skill.SkillId, skill => skill);
                    }
                    else
                    {
                        foreach (string duplicate in duplicates)
                            Log.Error("存在重复的技能数据 name " + duplicate + ". ");
                    }
                }
                return cache;
            }
        }

	}
}
