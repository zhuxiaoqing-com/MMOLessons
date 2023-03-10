using System;
using System.Collections.Generic;
using UnityEngine;
/// <summary>Class <c>SkillsComponet</c> 
/// 用于实体对象的技能组件基础类,其它类似的还有:</summary>
using ET;
namespace MMOGame
{
    public abstract class SkillsComponent : ET.Entity, ICombat
    {
        public RoleBase entity;
        public Level level;
        public Health health;
        public Mana mana;

        protected SkillData[] skillTemplates;

        public long skillExperience = 0;

        /// <summary>
        /// 角色当前技能
        /// </summary>
        public int currentSkill = -1;

        /// <summary>
        /// 角色挂起技能
        /// </summary>
        public int pendingSkill = -1;

        /***************************************************************************
        * 用于持有实体的技能Scriptable对象的数组                                     *
        *   ScriptableSkill[] skillTemplates                                       *
        * 技能的数据容器                                                   *
        *   SyncListSkill skills                                                   *
        * buff的数据容器                                                   *
        *   SyncListBuff buffs                                                     *
        *=========================================================================*/
        public List<Skill> skills = new List<Skill>();
        
        public List<Buff> buffs = new List<Buff>(); 
        // public SyncListBuff buffs = new SyncListBuff(); 

        public override void Start(){
            entity = GetParent<RoleBase>();
            health = entity.GetComponent<Health>();
            level = entity.GetComponent<Level>();
            mana = entity.GetComponent<Mana>();
        }

        public void Update(){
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

        // helper function 取得 skill index
        public int GetSkillIndexByName(string skillName)
        {
            for (int i = 0; i < skills.Count; ++i)
                if (skills[i].name == skillName)
                    return i;
            return -1;
        }
        public int GetSkillIndexById(int skillId)
        {
            for (int i = 0; i < skills.Count; ++i)
                if (skills[i].skillId == skillId)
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
}