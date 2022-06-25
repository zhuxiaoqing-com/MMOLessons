// Base component for skill effects.
using UnityEngine;
using Mirror;

public abstract class SkillEffect : NetworkBehaviourNonAlloc
{
    public DamageType damageType;
    GameObject _target;
    public Entity target
    {
        get { return _target != null  ? _target.GetComponent<Entity>() : null; }
        set { _target = value != null ? value.gameObject : null; }
    }

    GameObject _caster;
    public Entity caster
    {
        get { return _caster != null  ? _caster.GetComponent<Entity>() : null; }
        set { _caster = value != null ? value.gameObject : null; }
    }
}
