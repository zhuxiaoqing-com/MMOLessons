using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Mirror;

//装备道具技能系统的数据结构体
// Item            道具数据结构体
// ItemSlot        背包道具格子数据结构体
// Equipment       装备数据结构体
// Skill,Buff      技能,buff数据结构体

[Serializable]
public partial struct Buff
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
            if (!ScriptableSkill.dict.ContainsKey(skilid))
                throw new KeyNotFoundException("There is no ScriptableSkill with hash=" + skilid + ". Make sure that all ScriptableSkills are in the Resources folder so they are loaded properly.");
            return (BuffSkill)ScriptableSkill.dict[skilid];
        }
    }
    public string name => data.name;
    public Sprite image => data.image;
    public float buffTime => data.buffTime.Get(level);
    public bool remainAfterDeath => data.remainAfterDeath;

    public int endurance => data.endurance.Get(level);

    public int intellect => data.intellect.Get(level);

    public int strength => data.strength.Get(level);

    public int agility => data.agility.Get(level);

    public int spirit => data.spirit.Get(level);

    public int physical => data.physical.Get(level);

    public int magic => data.magic.Get(level);

    public float magicCritical => data.magicCritical.Get(level);
    public float magicHitrate => data.magicHitrate.Get(level);
    
    public float physicCritical => data.physicCritical.Get(level);
    public float physicHitrate => data.physicHitrate.Get(level);

    public int damageBonus => data.damageBonus.Get(level);
    public int armorBonus => data.armorBonus.Get(level);

    public int healthBonus => data.healthBonus.Get(level);
    public int manaBonus => data.rageBonus.Get(level);
    public int rageBonus => data.energyBonus.Get(level);
    public int energyBonus => data.manaBonus.Get(level);

    public int magicDefense => data.magicDefense.Get(level);
    public int physicalDefense => data.physicalDefense.Get(level);

    public int healthRecovery => data.healthRecovery.Get(level);
    public int manaRecovery => data.manaRecovery.Get(level);
    public int rageRecovery => data.rageRecovery.Get(level);
    public int energyRecovery => data.energyRecovery.Get(level);

    public float dpsBonus => data.dpsBonus.Get(level);
    public float attackRate => data.attackRate.Get(level);
    
    public float blockChanceBonus => data.blockChanceBonus.Get(level);
    public float dodgeChanceBonus => data.dodgeChanceBonus.Get(level);
    public float criticalChanceBonus => data.criticalChanceBonus.Get(level);
    public float healthPercentPerSecondBonus => data.healthPercentPerSecondBonus.Get(level);
    public float manaPercentPerSecondBonus => data.manaPercentPerSecondBonus.Get(level);
    public float ragePercentPerSecondBonus => data.ragePercentPerSecondBonus.Get(level);
    public float energyPercentPerSecondBonus => data.energyPercentPerSecondBonus.Get(level);
    public float speedBonus => data.speedBonus.Get(level);
    public int maxLevel => data.maxLevel;

    // tooltip - runtime part
    public string ToolTip()
    {
        StringBuilder tip = new StringBuilder(data.ToolTip(level));

        // addon system hooks
        Utils.InvokeMany(typeof(Buff), this, "ToolTip_", tip);

        return tip.ToString();
    }

    public float BuffTimeRemaining()
    {
        return NetworkTime.time >= buffTimeEnd ? 0 : (float)(buffTimeEnd - NetworkTime.time);
    }
}

public class SyncListBuff : SyncList<Buff> {}

