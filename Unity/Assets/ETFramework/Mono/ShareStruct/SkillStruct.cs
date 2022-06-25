using System;
namespace MMOGame
{
    // 技能信息结构
    [Serializable]
    public struct SkillInfo {
        public string name{get;set;}
        public int skillId{get;set;}
        public float distance {get;set;}
        public int level {get;set;}
        public float castTime {get;set;}
        public float cooldown {get;set;}
    }

    [Serializable]
    public struct UseSkillInfo
    {
        public int skillId;
        public int skillLevel;
        public bool send;
        public UseSkillInfo(int skillId, int skillLevel)
        {
            this.skillId = skillId;
            this.skillLevel = skillLevel;
            this.send = false;
        }
    }
}