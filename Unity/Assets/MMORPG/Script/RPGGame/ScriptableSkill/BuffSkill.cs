// buff skill 基类
// => 可用于有目标buff，无目标buff，aoe buff等。
using System.Text;
using UnityEngine;
using Mirror;

public abstract class BuffSkill : BonusSkill
{
    
    [Tooltip("Some buffs should remain after death, e.g. exp scrolls.")]
    public bool remainAfterDeath;
    public BuffSkillEffect effect;

    // 帮助函数来产生对目标的buff技能效果
    public void SpawnEffect(Entity caster, Entity spawnTarget)
    {
        if (effect != null)
        {
            GameObject go = Instantiate(effect.gameObject, spawnTarget.transform.position, Quaternion.identity);
            BuffSkillEffect effectComponent = go.GetComponent<BuffSkillEffect>();
            effectComponent.caster = caster;
            effectComponent.target = spawnTarget;
            effectComponent.buffName = name;

            NetworkServer.Spawn(go);
        }
    }

    // tooltip
    public override string ToolTip(int skillLevel, bool showRequirements = false)
    {
        StringBuilder tip = new StringBuilder(base.ToolTip(skillLevel, showRequirements));
        tip.Replace("{BUFFTIME}", Utils.PrettySeconds(buffTime.Get(skillLevel)));
        return tip.ToString();
    }
}
