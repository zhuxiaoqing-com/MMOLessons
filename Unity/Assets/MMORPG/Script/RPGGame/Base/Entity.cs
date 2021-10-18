using System;
using UnityEngine;
using UnityEngine.Events;
using Mirror;
//Player，NPC，Monster等实体的父对象类
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody))] 
[RequireComponent(typeof(AudioSource))]

[Serializable] public class UnityEventEntity : UnityEvent<Entity> {}
public abstract partial class Entity : NetworkBehaviour
{
    public long UnitId;
    public string CNName;
    public string ClassName;

    [Header("Components")]
    public Animator animator;
    new public Collider collider;
    public AudioSource audioSource;

    // /// 基类绑定背包组件  
    // public Inventory baseInventory;

    // /// 基类绑定装备组件  
    // public Equipment baseEquipment;

    // /// 基类绑定技能组件
    // public SkillComponent skillComponent;

    public Movement movement;

    // 角色等级
    [HideInInspector]public Level level;
    // 角色生命
    [HideInInspector]public Health health;
    // SkillAbility
    [HideInInspector]public BaseAbility sAbility;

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
    /// <summary>
    /// 角色目标 
    /// </summary>
    public Entity target
    {
        get { return _target != null  ? _target.GetComponent<Entity>() : null; }
        set { _target = value != null ? value.gameObject : null; }
    }

    void Awake()
    {
        level = GetComponent<Level>();
        health = GetComponent<Health>();

        if(GetComponent<Movement>()!=null) movement = GetComponent<Movement>();

        abilitys = GetComponents<BaseAbility>();
        
        if(GetComponent<Mana>()!=null) sAbility = GetComponent<Mana>();
        else if(GetComponent<Rage>()!=null) sAbility = GetComponent<Rage>();
        else if(GetComponent<Energy>()!=null) sAbility = GetComponent<Energy>();
    }

    void Update()
    {
        
    }

    // death /////////////////////////////////////////////////////////////
    /// -><summary><c>OnDeath</c> 角色死亡时可以被子类调用的虚方法,
    /// 清除角色的目标属性值。</summary>
    public virtual void OnDeath()
    {
        //调用死亡动画，声音，躺了
        Debug.Log("啊!我躺了"); //暂时用在输出面板打印一句话代替
        // 清除目标
        target = null;
    }

    // Revive ///////////////////////////////////////////////////////////////////
    public void Revive(float healthPercentage = 1,float manaPercentage = 1)
    {
        
    }
}
