using System.Collections.Generic;
using System.Linq;
using UnityEngine;

using ET;
namespace MMOGame
{
	public abstract class BonusSkill : SkillData
	{        
        public LinearInt healthBonus;
    public LinearInt manaBonus;
    public LinearInt rageBonus;
    public LinearInt energyBonus;

    public LinearInt endurance;

    public LinearInt intellect;

    public LinearInt strength;

    public LinearInt agility; 

    public LinearInt spirit; 

    public LinearInt physical; 

    public LinearInt magic; 

    public LinearFloat magicCritical;
    public LinearFloat magicHitrate;
    
    public LinearFloat physicCritical;
    public LinearFloat physicHitrate;

    public LinearInt damageBonus;
    public LinearInt armorBonus;

    public LinearInt magicDefense;
    /// 装备物理防御值
    public LinearInt physicalDefense;

    /// 装备生命回复值
    public LinearInt healthRecovery;
    /// 装备回蓝值
    public LinearInt manaRecovery;
    public LinearInt rageRecovery;
    public LinearInt energyRecovery;

    public LinearFloat dpsBonus;
    public LinearFloat attackRate;
        public LinearFloat blockChance; // range [0,1]
        public LinearFloat dodgeChance; // range [0,1]
        public LinearFloat criticalChance; // range [0,1]
        public LinearFloat healthPercentPerSecondBonus; // 0.1=10%; can be negative too
        public LinearFloat manaPercentPerSecondBonus; // 0.1=10%; can be negative too
        public LinearFloat speedBonus; // 也可能是负面的
        
    }
}