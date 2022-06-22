using System.Text;
using UnityEngine;
using ET;
namespace MMOGame
{
    public abstract class DamageSkill : SkillData
    {
        public DamageType damageType;
        public AttackType attackType = AttackType.physical; 
        public LinearFloat stunChance; // range [0,1]
        public LinearFloat stunTime; // in seconds
    }
}