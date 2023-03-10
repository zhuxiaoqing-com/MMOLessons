// Base component for skill effects.
using UnityEngine;

using ET;
namespace MMOGame
{
    public abstract class SkillEffect : RoleBase
    {
        public DamageType damageType;
        public RoleBase caster;

    }
}
