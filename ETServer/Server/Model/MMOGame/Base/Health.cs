using UnityEngine;

// 角色生命组件

using ET;
namespace MMOGame
{
    [ObjectSystem]
    public class HealthAwakeSystem : AwakeSystem<Health>
    {
        public override void Awake(Health self)
        {
            
        }
    }

    [ObjectSystem]
    public class HealthUpdateComponent : UpdateSystem<Health>
    {
        public override void Update(Health self)
        {
            self.Update();
        }
    }

    public class Health : Ability
    {
        public LinearInt baseHealth = new LinearInt{baseValue=100};
        public int perHealth = 30;

        // 计算总蓝量
        // 这里定每点耐力30生命
        public override int max
        {
            get
            {
                int bonus = 0;
                int baseThisLevel = baseHealth.Get(level.current);
                foreach (IAbility bonusComponent in bonusComponents)
                    bonus += bonusComponent.GetIntBonus(ItemValueType.Health);
                return baseThisLevel + bonus + endurance*perHealth;
            }
        }

        //获取耐力总量
        public int endurance
        {
            get
            {
                int bonus = 0;
                foreach (IAbility bonusComponent in bonusComponents)
                    bonus += bonusComponent.GetIntBonus(ItemValueType.Endurance);
                return bonus;
            }
        }
        
        // 基础的单位时间回血量
        public int baseRecovery = 2;
        // 获取总单位时间回血量
        public override int recovery
        {
            get
            {
                int bonus = 0;
                foreach (IAbility bonusComponent in bonusComponents)
                    bonus += bonusComponent.GetIntBonus(ItemValueType.healthRecovery);
                return baseRecovery + bonus;
            }
        }

        // 如果设置为非重生满能力值，这里设置重生血量为20
        public override void Start(){  
            base.Start();
            if(spawnFull) current = max;
        }

    }
}