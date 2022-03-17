using System;
using UnityEngine;
using UnityEngine.Events;
using Mirror;
using System.Collections.Generic;

[Serializable] public class UnityEventSkill : UnityEvent<Skill> {}

/// 用于实体对象的技能组件基础类,其它类似的还有:</summary>
[DisallowMultipleComponent]
public abstract class SkillComponent : MonoBehaviour, IAbility, ICombat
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
    [HideInInspector]public List<Skill> skills = new List<Skill>();
    
    [HideInInspector]public List<Buff> buffs = new List<Buff>(); 
    // public SyncListBuff buffs = new SyncListBuff(); 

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

    /**************************************************************************
    * 获取技能提升生命，蓝，能量，怒气的自动回复属性                              *
    *=========================================================================*/
    public int GetHealthRecoveryBonus() 
    {
        int bonus = 0;
        return bonus+=GetBuffIntBonus("healthRecovery");
    }
    public int GetManaRecoveryBonus() 
    {
        int bonus = 0;
        return bonus+=GetBuffIntBonus("manaRecovery");
    }
    public int GetRageRecoveryBonus() 
    {
        int bonus = 0;
        return bonus+=GetBuffIntBonus("rageRecovery");
    }
    public int GetEnergyRecoveryBonus() 
    {
        int bonus = 0;
        return bonus+=GetBuffIntBonus("energyRecovery");
    }

    /***************************************************************************
    * 获取技能基本能力属性的接口方法                                                *
    *=========================================================================*/
    public int GetHealthBonus(int baseHealth)
    {
        int bonus = 0;
        return bonus += GetBuffIntBonus("healthBonus");;
    }
    public int GetManaBonus(int baseMana)
    {
        int bonus = 0;
        return bonus += GetBuffIntBonus("manaBonus");
    }
    public int GetEnduranceBonus(){
        int bonus = 0;
        return bonus += GetBuffIntBonus("endurance");
    }
    public int GetIntellectBonus(){
        int bonus = 0;
        return bonus+=GetBuffIntBonus("intellect");
    }
    public int GetRageBonus()
    {
        int bonus = 0;
        return bonus+=GetBuffIntBonus("rageBonus");
    }
    public int GetEnergyBonus()
    {
        int bonus = 0;
        return bonus+=GetBuffIntBonus("energyBonus");
    }

    /***************************************************************************
    * 获取装备攻防相关基础属性的接口方法                                             *
    *=========================================================================*/
    public int GetAgilityBonus(){
        int bonus = 0;
        return bonus+=GetBuffIntBonus("agility");
    }
    public int GetStrengthBonus(){
        int bonus = 0;
        return bonus+=GetBuffIntBonus("strength");
    }
    public int GetSpiritBonus(){
        int bonus = 0;
        return bonus+=GetBuffIntBonus("spirit");
    }

    /***************************************************************************
    * 获取装备伤害属性的接口方法                                                   *
    *=========================================================================*/
    /// <summary>秒伤,从武器装备获得的dps值</summary>
    public float GetDpsBonus()
    {
        float bonus = 0;
        return bonus+=GetBuffFloatBonus("dpsBonus");
    }
    /// <summary>从武器装备获得的攻速值</summary>
    public float GetAttackRateBonus()
    {
        float bonus = 0;
        return bonus+=GetBuffFloatBonus("attackRate");
    }
    /// <summary>武器伤害值,当有些技能可以产生武器伤害时可以调用</summary>
    public int GetDamageBonus()
    {
        int bonus = 0;
        return bonus+=GetBuffIntBonus("damageBonus");
    }
    public int GetMagicBonus()
    {
        int bonus = 0;
        return bonus+=GetBuffIntBonus("magic");
    }
    /// 除从秒伤得来的物理伤害外，额外产生的的物理伤害加成</summary>
    public int GetPhysicalBonus()
    {
        int bonus = 0;
        return bonus+=GetBuffIntBonus("physical");
    }

    /***************************************************************************
    * 获取装备防御属性的接口方法                                                   *
    *=========================================================================*/
    /// <summary> 获得装备防御护甲属性值 </summary>
    public int GetArmorBonus()
    {
        int bonus = 0;
        return bonus+=GetBuffIntBonus("armorBonus");
    }
    /// <summary> 获得装备的法术抗性值 </summary>
    public int GetMagicDefenseBonus()
    {
        int bonus = 0;
        return bonus+=GetBuffIntBonus("magicDefense");
    }
     /// <summary> 获得装备的物理抗性值 </summary>
    public int GetPhysicalDefenseBonus()
    {
        int bonus = 0;
        return bonus+=GetBuffIntBonus("physicalDefense");
    }
    /// <summary> 获得装备的闪避机率 </summary>
    public float GetDodgeBonus(){
        float bonus = 0;
        return bonus+=GetBuffFloatBonus("dodgeChanceBonus");
    }
    /// <summary> 获得装备的抵抗伤害比率 </summary>
    public float GetBlockBonus()
    {
        float bonus = 0;
        return bonus+=GetBuffFloatBonus("blockChanceBonus");
    }


    /***************************************************************************
    * 获取装备命中属性的接口方法                                                   *
    *=========================================================================*/
    /// <summary> 获得装备的法术命中 </summary>
    public float GetMagicHitrateBonus()
    {
        float bonus = 0;
        return bonus+=GetBuffFloatBonus("magicHitrate");
    }
    /// <summary> 获得装备的物理命中 </summary>
    public float GetPhysicHitrateBonus()
    {
        float bonus = 0;
        return bonus+=GetBuffFloatBonus("physicHitrate");
    }


    /***************************************************************************
    * 获取装备暴击属性的接口方法                                                   *
    *=========================================================================*/
    /// <summary> 获得装备的法术暴击 </summary>
    public float GetMagicCriticalBonus()
    {
        float bonus = 0;
        return bonus+=GetBuffFloatBonus("magicCritical");
    }
    /// <summary> 获得装备的物理暴击 </summary>
    public float GetPhysicCriticalBonus()
    {
        float bonus = 0;
        return bonus+=GetBuffFloatBonus("physicCritical");
    }


    private int GetBuffIntBonus(string name){
        int buffBonus = 0;
        foreach (Buff buff in buffs)
            buffBonus += BuffHelper.GetBuffIntValue(name,buff);
        return buffBonus;
    }
    private float GetBuffFloatBonus(string name){
        float buffBonus = 0;
        foreach (Buff buff in buffs)
            buffBonus += BuffHelper.GetBuffFloatValue(name,buff);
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