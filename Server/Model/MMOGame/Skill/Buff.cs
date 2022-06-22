using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

//装备道具技能系统的数据结构体
// Item            道具数据结构体
// ItemSlot        背包道具格子数据结构体
// Equipment       装备数据结构体
// Skill,Buff      技能,buff数据结构体

using ET;
namespace MMOGame
{
    public struct Buff
    {
        public int skilid;
        public int level;
        public double buffTimeEnd;  
        public bool isPassive;

        // constructors
        public Buff(BuffSkill data, int level)
        {
            skilid = data.SkillId;
            this.level = level;
            buffTimeEnd = NetworkTime.time + data.buffTime.Get(level);
            isPassive = data.isPassive;
        }

        // wrappers for easier access
        public BuffSkill data
        {
            get
            {
                if (!SkillData.dict.ContainsKey(skilid))
                    throw new KeyNotFoundException("没有这个技能数据SkillData， hash==" + skilid + ".");
                return (BuffSkill)SkillData.dict[skilid];
            }
        }
        public string name => data.Name;
        public float buffTime => data.buffTime.Get(level);
        public bool remainAfterDeath => data.remainAfterDeath;
        public int Endurance => data.endurance.Get(level);

        public int Intellect => data.intellect.Get(level);

        public int Strength => data.strength.Get(level);

        public int Agility => data.agility.Get(level);

        public int Spirit => data.spirit.Get(level);

        public int physical => data.physical.Get(level);

        public int magic => data.magic.Get(level);

        public float magicCritical => data.magicCritical.Get(level);
        public float magicHitrate => data.magicHitrate.Get(level);
        
        public float physicCritical => data.physicCritical.Get(level);
        public float physicHitrate => data.physicHitrate.Get(level);

        public int damage => data.damageBonus.Get(level);
        public int armor => data.armorBonus.Get(level);

        public int Health => data.healthBonus.Get(level);
        public int Mana => data.rageBonus.Get(level);
        public int Rage => data.energyBonus.Get(level);
        public int Energy => data.manaBonus.Get(level);

        public int magicDefense => data.magicDefense.Get(level);
        public int physicalDefense => data.physicalDefense.Get(level);

        public int healthRecovery => data.healthRecovery.Get(level);
        public int manaRecovery => data.manaRecovery.Get(level);
        public int rageRecovery => data.rageRecovery.Get(level);
        public int energyRecovery => data.energyRecovery.Get(level);

        public float dps => data.dpsBonus.Get(level);
        public float attackRate => data.attackRate.Get(level);

        public float blockChance => data.blockChance.Get(level);
        public float dodgeChance => data.dodgeChance.Get(level);
        public float criticalChance => data.criticalChance.Get(level);
        public float healthPercentPerSecondBonus => data.healthPercentPerSecondBonus.Get(level);
        public float manaPercentPerSecondBonus => data.manaPercentPerSecondBonus.Get(level);
        public float speedBonus => data.speedBonus.Get(level);
        public int maxLevel => data.maxLevel;

        public float BuffTimeRemaining()
        {
            return NetworkTime.time >= buffTimeEnd ? 0 : (float)(buffTimeEnd - NetworkTime.time);
        }
    }
}

