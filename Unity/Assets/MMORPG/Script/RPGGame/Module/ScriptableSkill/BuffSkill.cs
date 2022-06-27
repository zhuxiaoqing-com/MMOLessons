using System.Text;
using UnityEngine;
using Mirror;

public abstract class BuffSkill : BonusSkill
{
    
    [Tooltip("死亡后 buff是否保留")]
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

            // 创建物体的网络身份
            // NetworkServer.Spawn(go);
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
