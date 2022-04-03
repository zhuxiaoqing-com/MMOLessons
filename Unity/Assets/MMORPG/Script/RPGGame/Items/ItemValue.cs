public enum ItemValueType {
    Endurance,Intellect,Strength,Agility,Spirit,physical,magic,magicCritical,magicHitrate,
    physicCritical,physicHitrate,dodgeChance,blockChance,Health,Mana,
    Energy,Rage,Experience,dps,attackRate,damage,armor,magicDefense,physicalDefense,
    healthRecovery,rageRecovery,manaRecovery,energyRecovery
}
public struct ItemValue 
{
    /// 装备耐力值
    public int Endurance{ get; set; }

    /// 装备智力值
    public int Intellect{ get; set; }

    /// 装备力量值
    public int Strength{ get; set; }

    /// 装备敏捷值
    public int Agility{ get; set; }

    /// 装备精神值
    public int Spirit{ get; set; }

    /// 装备物理攻击值
    public int physical{ get; set; }

    /// 装备法术攻击值
    public int magic{ get; set; }

    /// 装备法术暴击与命中值
    public float magicCritical{ get; set; } 
    public float magicHitrate{ get; set; }
    
    /// 装备物理暴击与命中值
    public float physicCritical{ get; set; }
    public float physicHitrate{ get; set; }

    /// 装备闪避率
    public float dodgeChance{ get; set; }
    /// 装备格挡/抵抗率
    public float blockChance{ get; set; }
    
    public int Health{ get; set; }
    public int Mana{ get; set; }
    public int Rage{ get; set; }
    public int Energy{ get; set; }

    public int Experience{ get; set; }

    /// 武器装备秒伤
    public float dps{ get; set; }
    /// 武器攻速
    public float attackRate{ get; set; }

    /// 装备武器伤害值
    public int damage{ get; set; }

    /// 装备护甲值
    public int armor{ get; set; }
    /// 装备法术防御值
    public int magicDefense{ get; set; }
    /// 装备物理防御值
    public int physicalDefense{ get; set; }

    /// 装备生命回复值
    public int healthRecovery{ get; set; }
    /// 装备回蓝值
    public int manaRecovery{ get; set; }
    public int rageRecovery{ get; set; }
    public int energyRecovery{ get; set; }
}
