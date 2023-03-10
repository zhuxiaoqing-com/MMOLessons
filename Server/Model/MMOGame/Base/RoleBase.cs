using System;
using UnityEngine;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using ET;
namespace MMOGame
{
    public class RoleBase : Entity
    {
        public Unit Unit;
        public RoleBase entity;
        public RoleBase target;
		public uint netId;

        // 角色配置信息
        public string Name;
        public string Class;
        public string type;
		public int mapId;
        public int taskId;
        public long pickingsId;


        // 角色能力相关
        public MoveComponent movement;
        public SkillsComponent skillsComponent;
        public CombatComponent combat;
        public Level level;
        public Health health;
        public Mana mana;

        /// 角色状态相关
        public double stunTimeEnd;
        public bool inbattle = false; 
        string _state = "IDLE";
        public string state{
            get { return _state; } 
            set { _state = value; }
        }

        // 角色变换相关
        [BsonIgnore]
        public Bounds bounds;
        [BsonIgnore]
        public Vector3 Position { get; set; }
        [BsonIgnore]
		public Quaternion Rotation { get; set; } 

        // CanAttack /////////////////////////////////////////////////////////////
        /// -><summary>判断是否可攻击目标。主要是判断双方都存活，并且不是攻击自己</summary>
        public virtual bool CanAttack(RoleBase entity)
        {
            if(entity.health.current<=0){
                Log.Info("目标死亡");
            }
            return health.current > 0 && 
                entity.health.current > 0 &&
                entity != this ;
        }

        // death /////////////////////////////////////////////////////////////
        /// -><summary><c>OnDeath</c> 角色死亡时可以被子类调用的虚方法,
        /// 清除角色的目标属性值。</summary>
        public virtual void OnDeath()
        {
            //调用死亡动画，声音，躺了
            Log.Info("啊!我躺了"); //暂时用在输出面板打印一句话代替
            // 清除目标
            target = null;
        }

        // Revive ///////////////////////////////////////////////////////////////////
        public void Revive(float healthPercentage = 1,float manaPercentage = 1)
        {
            health.current = Mathf.RoundToInt(health.max * healthPercentage);
            mana.current = Mathf.RoundToInt(health.max * manaPercentage);
        }

        public void AwakeFinished(){
            this.Start();
            this.childrenStart();
        }
    }
}
