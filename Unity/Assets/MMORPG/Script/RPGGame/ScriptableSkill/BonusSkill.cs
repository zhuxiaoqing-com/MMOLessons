// bonus skill 基类
// => 可用于被动技能、buff等。
using System.Text;
using UnityEngine;
using Mirror;
using UnityEngine.Serialization;

public abstract class BonusSkill : ScriptableSkill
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

    public LinearFloat blockChanceBonus; // range [0,1]
    public LinearFloat dodgeChanceBonus; // range [0,1]
    public LinearFloat criticalChanceBonus; // range [0,1]
    public LinearFloat healthPercentPerSecondBonus; // 0.1=10%; can be negative too
    public LinearFloat manaPercentPerSecondBonus; // 0.1=10%; can be negative too
    public LinearFloat ragePercentPerSecondBonus; // 0.1=10%; can be negative too
    public LinearFloat energyPercentPerSecondBonus; // 0.1=10%; can be negative too
    public LinearFloat speedBonus; // 也可能是负面的
    public LinearFloat buffTime = new LinearFloat{baseValue=60};
    

    // tooltip
    public override string ToolTip(int skillLevel, bool showRequirements = false)
    {
        StringBuilder tip = new StringBuilder(base.ToolTip(skillLevel, showRequirements));
        tip.Replace("{HEALTHMAXBONUS}", healthBonus.Get(skillLevel).ToString());
        tip.Replace("{MANAMAXBONUS}", manaBonus.Get(skillLevel).ToString());
        tip.Replace("{DAMAGEBONUS}", damageBonus.Get(skillLevel).ToString());
        tip.Replace("{DEFENSEBONUS}", armorBonus.Get(skillLevel).ToString());
        tip.Replace("{BLOCKCHANCEBONUS}", Mathf.RoundToInt(blockChanceBonus.Get(skillLevel) * 100).ToString());
        tip.Replace("{DODGECHANCEBONUS}", Mathf.RoundToInt(dodgeChanceBonus.Get(skillLevel) * 100).ToString());
        tip.Replace("{CRITICALCHANCEBONUS}", Mathf.RoundToInt(criticalChanceBonus.Get(skillLevel) * 100).ToString());
        tip.Replace("{HEALTHPERCENTPERSECONDBONUS}", Mathf.RoundToInt(healthPercentPerSecondBonus.Get(skillLevel) * 100).ToString());
        tip.Replace("{MANAPERCENTPERSECONDBONUS}", Mathf.RoundToInt(manaPercentPerSecondBonus.Get(skillLevel) * 100).ToString());
        tip.Replace("{SPEEDBONUS}", speedBonus.Get(skillLevel).ToString("F2"));
        return tip.ToString();
    }
}
