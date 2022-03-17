using UnityEngine;
using Mirror;
using MMOGame;

/// 角色的可学或已学技能
[RequireComponent(typeof(Level))]
[DisallowMultipleComponent]
public class PlayerSkills : SkillComponent
{   
    [HideInInspector]public NetworkScene networkScene = null;
    public void Start()
    {
        networkScene = NetworkScene.singleton;

        // 暂时写死一份技能信息数据在此
        SkillInfo[] charaSkills = new SkillInfo[4]{
            new SkillInfo{name="Normal Attack_Warrior",skillId=1001},
            new SkillInfo{name="Strong Hit",skillId=1002},
            new SkillInfo{name="Health Aura",skillId=1003},
            new SkillInfo{name="Health Aura",skillId=1005}
        };

        // SkillInfo[] charaSkills = new SkillInfo[2]{
        //     new SkillInfo{name="Normal Attack (Archer)",skillId=3012001},
        //     new SkillInfo{name="Precise Shot",skillId=3012002}
        // };

        LoadPlayerSkills(charaSkills);

        // 测试发送一个技能到服务器
        // CmdUseSkill(new UseSkill(skills[0].skilid,skills[0].level));
    }

    // 加载角色技能
    public void LoadPlayerSkills(SkillInfo[] datas){
        skillTemplates = new ScriptableSkill[datas.Length];
        for(int i=0;i<datas.Length;++i){
            skillTemplates.SetValue(ScriptableSkill.dict[datas[i].skillId],i);
        }
        foreach (ScriptableSkill skillData in skillTemplates)
            skills.Add(new Skill(skillData));
    }

    public ScriptableSkill CreateSkill(int skillID){
        ScriptableSkill skill = ScriptableSkill.dict[skillID];
        return skill;
    }

    /// <summary>尝试使用技能 </summary>
    public void TryUse(int skillIndex, bool ignoreState=false)
    {
        // 当施放技能后切换到默认的0号技能时，需要ignoreState为ture
        // 这样即使state为其它状态，也能切换到默认技能攻击
        if (entity.state != "CASTING" || ignoreState)
        {
            Skill skill = skills[skillIndex];
            if (CastCheckSelf(skill) && CastCheckTarget(skill))
            {
                // 检测自己与攻击目标之间的距离
                Vector3 destination;
                if (CastCheckDistance(skill, out destination))
                {
                    // cast
                    CmdUse(skillIndex);
                }
            }
        }
        // 并不取消当前技能，在施放技能的过程中施放的其它技能
        // 有的技能是可以移动中施放的，这样就可以不中断此技能的施放再施放另一个技能，
        // 这样就会挂起一个技能，当此技能施放完后，施放挂起的技能
        else
        {
            pendingSkill = skillIndex;
        }
    }

    /// <summary>执行技能</summary>
    public void CmdUse(int skillIndex,bool auto = false)
    {
        // validate
        if ((entity.state == "IDLE" || entity.state == "MOVING" || entity.state == "CASTING") &&
            0 <= skillIndex && skillIndex < skills.Count)
        {
            // 检测施放的技能是已经学会的
            if (skills[skillIndex].level > 0)
            {
                currentSkill = skillIndex;
                Debug.Log($"currentSkill-----{currentSkill}");

                // 向服务器Send Useskill
                CmdUseSkill(new UseSkillInfo(skills[skillIndex].skillId,skills[skillIndex].level));
            }
        }
    }

    public void RpcStartSkill(int skillId){
        currentSkill = GetSkillIndexById(skillId);
        Skill skill = skills[currentSkill];
        StartCast(skill,currentSkill);
    }
    public void RpcFinishSkill(int skillId,int damage){
        currentSkill = GetSkillIndexById(skillId);
        Skill skill = skills[currentSkill];
        FinishCast(skill,currentSkill,damage);
    }

    void CmdUseSkill(UseSkillInfo useSkill)
    {
        // 调用网络层RpcSendSkilloServer方法,向附近所有玩家广播
        if(networkScene!=null) networkScene.NetworkAttack(useSkill);
    }

    public bool HasLearned(string skillName)
    {
        // 至少达到1级为已学会
        return HasLearnedWithLevel(skillName, 1);
    }
    public bool HasLearnedWithLevel(string skillName, int skillLevel)
    {
        // 是否已经学会技能到指定等级
        foreach (Skill skill in skills)
            if (skill.level >= skillLevel && skill.name == skillName)
                return true;
        return false;
    }

    /// <summary>是否能学习或升级技能</summary>
    public bool CanUpgrade(Skill skill)
    {
        return skill.level < skill.maxLevel &&
               level.current >= skill.upgradeRequiredLevel &&
               skillExperience >= skill.upgradeRequiredSkillExperience &&
               (skill.predecessor == null || (HasLearnedWithLevel(skill.predecessor.name, skill.predecessorLevel)));
    }

    /// <summary>执行升级技能</summary>
    public void CmdUpgrade(int skillIndex)
    {
        // validate
        if ((entity.state == "IDLE" || entity.state == "MOVING" || entity.state == "CASTING") &&
            0 <= skillIndex && skillIndex < skills.Count)
        {
            // 判断能否升级?
            Skill skill = skills[skillIndex];
            if (CanUpgrade(skill))
            {
                // 扣除技能经验
                skillExperience -= skill.upgradeRequiredSkillExperience;

                // upgrade
                ++skill.level;
                skills[skillIndex] = skill;

                // 背动技能学习
                if(skill.data.isPassive) skill.Apply(entity,0);
            }
        }
    }

}