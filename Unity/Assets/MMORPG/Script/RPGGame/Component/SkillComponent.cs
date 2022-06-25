using System;
using UnityEngine;
using UnityEngine.Events;
using Mirror;
using System.Collections.Generic;

/// 用于实体对象的技能组件基础类

[Serializable] public class UnityEventSkill : UnityEvent<Skill> {}

[DisallowMultipleComponent]
public abstract class SkillComponent : NetworkBehaviourNonAlloc, ICombat
{
    [Header("Components")]
    [HideInInspector]public Entity entity;
    // 角色等级
    [HideInInspector]public Level level;
    // 角色生命
    [HideInInspector]public Health health;
    // SkillAbility
    [HideInInspector]public Mana mana;
    [HideInInspector]public Rage rage;
    [HideInInspector]public Energy energy;

    [Header("Skill Experience")]
    public long skillExperience = 0;

    /// <summary>
    /// 角色当前技能
    /// </summary>
    [HideInInspector] public int currentSkill = -1;

    /// <summary>
    /// 角色挂起技能
    /// </summary>
    [HideInInspector] public int pendingSkill = -1;
    [HideInInspector] public Vector3 pendingDestination;
    [HideInInspector] public bool pendingDestinationValid;


    [Header("Skills & Buffs")]
    /***************************************************************************
    * 用于持有实体的技能Scriptable对象的数组                                     *
    *   ScriptableSkill[] skillTemplates                                       *
    * 技能的数据容器                                                            *
    *   SyncListSkill skills                                                   *
    * buff的数据容器                                                            *
    *   SyncListBuff buffs                                                     *
    *=========================================================================*/
    protected ScriptableSkill[] skillTemplates;

    [HideInInspector]public SyncListSkill skills = new SyncListSkill(); 
    [HideInInspector]public SyncListBuff buffs = new SyncListBuff(); 
    //[HideInInspector]public List<Skill> skills = new List<Skill>();
    //[HideInInspector]public List<Buff> buffs = new List<Buff>(); 


#pragma warning disable CS0649 
    [SerializeField] Transform _effectMount;
#pragma warning restore CS0649 
    public virtual Transform effectMount
    {
        get { return _effectMount; }
        set { _effectMount = value; }
    }

    [Header("Events")]
    public UnityEventSkill onSkillCastStarted;
    public UnityEventSkill onSkillCastFinished;

    void Awake(){
        entity = GetComponent<Entity>();
        level = GetComponent<Level>();
        health = GetComponent<Health>();

        if(GetComponent<Mana>()!=null) mana = GetComponent<Mana>();
        if(GetComponent<Rage>()!=null) rage = GetComponent<Rage>();
        if(GetComponent<Energy>()!=null) energy = GetComponent<Energy>();
    }

    void Update(){
        // 暂时本地调用，实际是由服务端刷新调用
        CleanupBuffs();
    }

    public int GetIntBonus(ItemValueType type)
    {
        return GetBuffIntBonus(type);
    }

    public float GetFloatBonus(ItemValueType type)
    {
        return GetBuffFloatBonus(type);
    }

    private int GetBuffIntBonus(ItemValueType type){
        int buffBonus = 0;
        foreach (Buff buff in buffs)
            buffBonus += BuffHelper.GetBuffIntValue(type,buff);
        return buffBonus;
    }
    private float GetBuffFloatBonus(ItemValueType type){
        float buffBonus = 0;
        foreach (Buff buff in buffs)
            buffBonus += BuffHelper.GetBuffFloatValue(type,buff);
        return buffBonus;
    }

    public int GetSkillIndexById(int skillId)
    {
        for (int i = 0; i < skills.Count; ++i)
            if (skills[i].skillId == skillId)
                return i;
        return -1;
    }

    // helper function 取得 skill index
    public int GetSkillIndexByName(string skillName)
    {
        for (int i = 0; i < skills.Count; ++i)
            if (skills[i].name == skillName)
                return i;
        return -1;
    }

    // helper function to find a buff index
    public int GetBuffIndexByName(string buffName)
    {
        // (avoid FindIndex to minimize allocations)
        for (int i = 0; i < buffs.Count; ++i)
            if (buffs[i].name == buffName)
                return i;
        return -1;
    }

    public bool CastCheckSelf(Skill skill, bool checkSkillReady = true) =>
        skill.CheckSelf(entity, checkSkillReady);

    public bool CastCheckTarget(Skill skill) =>
        skill.CheckTarget(entity);

    public bool CastCheckDistance(Skill skill, out Vector3 destination) =>
        skill.CheckDistance(entity, out destination);

    
    /// <summary>还没有服务端这里模仿一个施放技能的方法 </summary>
    public void StartCast(Skill skill,int currentSkill)
    {
        // 开始施放技能并设置施放结束时间
        skill.castTimeEnd = NetworkTime.time + skill.castTime;
        // skill属性改变，保存到List中的引用
        skills[currentSkill] = skill;

        // 这里是直接调用前端要执行的方法，实际在服务端这是向前端发消息
        RpcCastStarted(skill);
    }

    /// <summary>还没有服务端这里模仿一个完成施放技能的方法 </summary>
    public void FinishCast(Skill skill,int currentSkill,int damage)
    {
        if (CastCheckSelf(skill, false) && CastCheckTarget(skill))
        {
            // 执行技能方法
            skill.Apply(entity,damage);

            RpcCastFinished(skill);

            // decrease mana in any case
            entity.skillAbility.current -= skill.skillCosts;

            // skill属性改变，保存到List中的引用
            // start the cooldown
            skill.cooldownEnd = NetworkTime.time + skill.cooldown;
            skills[currentSkill] = skill;
        }
        else
        {
            currentSkill = -1;
        }
    }

    /// <summary>取消技能施放的方法，到后面课时这也只是服务端才需要的方法 </summary>
    public void CancelCast(bool resetCurrentSkill = true)
    {
        if (currentSkill != -1)
        {
            Skill skill = skills[currentSkill];

            // skill属性改变，保存到List中的引用
            skill.castTimeEnd = NetworkTime.time - skill.castTime;
            skills[currentSkill] = skill;
            
            // reset current skill
            if (resetCurrentSkill)
                currentSkill = -1;
        }
    }

    /// <summary>前端施放技能调用的方法 </summary>
    public void RpcCastStarted(Skill skill)
    {
        // 判断是否活着
        if (health.current > 0)
        {
            // call scriptableskill event
            skill.data.OnCastStarted(entity);

            // call event
            onSkillCastStarted.Invoke(skill);
        }
    }

    /// <summary>前端结束施放技能调用的方法 </summary>
    public void RpcCastFinished(Skill skill)
    {
        // 判断是否活着
        if (health.current > 0)
        {
            // call scriptableskill event
            skill.data.OnCastFinished(entity);

            // call event
            onSkillCastFinished.Invoke(skill);
        }
    }

    // helper function to add or refresh a buff
    public void AddOrRefreshBuff(Buff buff)
    {
        // reset if already in buffs list, otherwise add
        int index = GetBuffIndexByName(buff.name);
        if (index != -1) buffs[index] = buff;
        else buffs.Add(buff);
    }

    public bool HasPassiveBuff(Buff buff){
        int index = GetBuffIndexByName(buff.name);
        if (index != -1) return true;
        else return false;
    }

    // helper function to remove all buffs that ended
    public void CleanupBuffs()
    {
        for (int i = 0; i < buffs.Count; ++i)
        {
            if (buffs[i].BuffTimeRemaining() == 0 && !buffs[i].isPassive)
            //if (buffs[i].BuffTimeRemaining() == 0)
            {
                buffs.RemoveAt(i);
                --i;
            }
        }
    }

}