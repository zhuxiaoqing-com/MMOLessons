using System;
using UnityEngine;
using UnityEngine.Events;
using Mirror;
//Player，NPC，Monster等实体的父对象类
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody))] 
[RequireComponent(typeof(AudioSource))]

[Serializable] public class UnityEventEntity : UnityEvent<Entity> {}
public abstract class Entity : NetworkBehaviourNonAlloc
{
    [Header("Entity Property")]
    public long UnitId;
    public string nickName;
    public string ClassName;

    public Animator animator;
    new public Collider collider;
    public AudioSource audioSource;


    // 角色等级
    [HideInInspector]public Level level;
    // 角色生命
    [HideInInspector]public Health health;
    // SkillAbility
    [HideInInspector]public BaseAbility skillAbility;

    /// 角色能力组件
    [HideInInspector]public BaseAbility[] abilitys;



    // 角色战斗或脱战状态  
    public bool inbattle = false; 

    [SerializeField] long _gold = 0;
    /// <summary>
    /// 角色拥有的金币  
    /// </summary>
    public long gold { 
        get { return _gold; } 
        set { _gold = Math.Max(value, 0); }
    }

    
    [SerializeField] string _state = "IDLE";
    public string state => _state;
    
    GameObject _target;
    /// 角色目标 
    public Entity target
    {
        get { return _target != null  ? _target.GetComponent<Entity>() : null; }
        set { _target = value != null ? value.gameObject : null; }
    }


    [Header("Events")]
    public UnityEvent OnCancelAction; 

    protected void Awake(){
        level = GetComponent<Level>();
        health = GetComponent<Health>();

        // if(GetComponent<Movement>()!=null) movement = GetComponent<Movement>();
        // if(GetComponent<Combat>()!=null) combat = GetComponent<Combat>();

        abilitys = GetComponents<BaseAbility>();
        
        if(GetComponent<Mana>()!=null) skillAbility = GetComponent<Mana>();
        else if(GetComponent<Rage>()!=null) skillAbility = GetComponent<Rage>();
        else if(GetComponent<Energy>()!=null) skillAbility = GetComponent<Energy>();

    }

    /// -><summary>可被调用更新角色的行动状态</summary>
    public void RpcNetState(string state){
        _state = state;
    }

    /// -><summary>判断是否可攻击目标。主要是判断双方都存活，并且不是攻击自己</summary>
    public virtual bool CanAttack(Entity entity)
    {
        return health.current > 0 && 
               entity.health.current > 0 &&
               entity != this ;
    }

    /// -><summary><c>OnDeath</c> 角色死亡时可以被子类调用的虚方法,
    /// 清除角色的目标属性值。</summary>
    public virtual void OnDeath()
    {
        //调用死亡动画，声音，躺了
        Debug.Log("啊!我躺了"); //暂时用在输出面板打印一句话代替
        // 清除目标
        target = null;
    }

    // Revive 
    public void Revive(float healthPercentage = 1,float manaPercentage = 1)
    {
        health.current = Mathf.RoundToInt(health.max * healthPercentage);
        skillAbility.current = Mathf.RoundToInt(health.max * manaPercentage);
    }
}
