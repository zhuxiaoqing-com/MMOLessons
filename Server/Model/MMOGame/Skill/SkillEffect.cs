// Base component for skill effects.
using UnityEngine;

using ET;
namespace MMOGame
{
    public abstract class SkillEffect : Sprite
    {
        public DamageType damageType;
        public Entity caster;

    }
}
