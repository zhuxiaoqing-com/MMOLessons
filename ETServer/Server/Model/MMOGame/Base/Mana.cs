using UnityEngine;

// 角色蓝量组件
using ET;
namespace MMOGame
{
    [ObjectSystem]
    public class ManaAwakeSystem : AwakeSystem<Mana>
    {
        public override void Awake(Mana self)
        {
            self.Start();
        }
    }

    [ObjectSystem]
    public class ManaUpdateComponent : UpdateSystem<Mana>
    {
        public override void Update(Mana self)
        {
            self.Update();
        }
    }

    public class Mana : Ability
    {
        public int perMana = 16;
        public LinearInt baseMana = new LinearInt{baseValue=100};

        // 计算总蓝量
        // 这里定每点智力16蓝
        public override int max
        {
            get
            {
                int bonus = 0;
                int baseThisLevel = baseMana.Get(level.current);
                foreach (IAbility bonusComponent in bonusComponents)
                    bonus += bonusComponent.GetIntBonus(ItemValueType.Mana);
                return baseThisLevel + bonus  + intellect*perMana;
            }
        }

        //获取智力总量
        public int intellect
        {
            get
            {
                int bonus = 0;
                foreach (IAbility bonusComponent in bonusComponents)
                    bonus += bonusComponent.GetIntBonus(ItemValueType.Intellect);
                return bonus;
            }
        }

        // 基础的单位时间回蓝量
        public int baseRecovery = 2;
        // 获取总单位时间回蓝量
        // 可以在这里增加通过装备，技能等提高单位时间的恢复量，但这一点功能的实现放到以后的课程
        public override int recovery
        {
            get
            {
                int bonus = 0;
                foreach (IAbility bonusComponent in bonusComponents)
                    bonus += bonusComponent.GetIntBonus(ItemValueType.manaRecovery);
                return baseRecovery + bonus;
            }
        }

        // 如果设置为非重生满能力值，这里设置重生蓝量为10
        public new void Start(){
            base.Start();
            if(!spawnFull) current = 50;
        }
    }
}