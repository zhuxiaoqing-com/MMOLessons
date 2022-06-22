using System.Collections.Generic;
using ET;
namespace MMOGame
{
    public static class SkillComponentSystem
    {

        public static void StartCast(this SkillsComponent self,Skill skill,int currentSkill)
        {
            // 开始施放技能并设置施放结束时间
            skill.castTimeEnd = NetworkTime.time + skill.castTime;
            // skill属性改变，保存到List中的引用
            self.skills[currentSkill] = skill;
        }

        public static void FinishCast(this SkillsComponent self,Skill skill)
        {
            if (self.CastCheckSelf(skill, false) && self.CastCheckTarget(skill))
            {
                // 执行技能方法
                skill.Apply(self.entity);

                // decrease mana in any case
                self.mana.current -= skill.manaCosts;

                // skill属性改变，保存到List中的引用
                // start the cooldown
                skill.cooldownEnd = NetworkTime.time + skill.cooldown;
                self.skills[self.currentSkill] = skill;
            }
            else
            {
                self.currentSkill = -1;
            }
        }

        public static void CancelCast(this SkillsComponent self,bool resetCurrentSkill = true)
        {
            if (self.currentSkill != -1)
            {
                Skill skill = self.skills[self.currentSkill];

                // skill属性改变，保存到List中的引用
                skill.castTimeEnd = NetworkTime.time - skill.castTime;
                self.skills[self.currentSkill] = skill;
                
                // reset current skill
                if (resetCurrentSkill)
                    self.currentSkill = -1;
            }
        }

    }
}