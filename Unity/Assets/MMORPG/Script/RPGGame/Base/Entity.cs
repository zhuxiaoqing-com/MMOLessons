using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Mirror;
using PlatformCharacterController;
using GameFramework;
using GameFramework.Fsm;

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
    [HideInInspector] public AudioSource audioSource;

    /// 基类绑定背包组件  
    public Inventory baseInventory;

    /// 基类绑定装备组件  
    public Equipment baseEquipment;

    /// 基类绑定技能组件
    public SkillComponent skillComponent;

    [HideInInspector]public Movement movement;
    [HideInInspector]public Combat combat;


    // 角色等级
    [HideInInspector]public Level level;
    // 角色生命
    [HideInInspector]public Health health;
    // SkillAbility
    [HideInInspector]public BaseAbility skillAbility;

    /// 角色能力组件
    [HideInInspector]public BaseAbility[] abilitys;

    /// <summary>
    /// 角色智能大脑控制组件
    /// </summary>
    public ScriptableBrain brain;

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

    [Header("Speed")]
    [SerializeField] protected LinearFloat _speed = new LinearFloat{baseValue=5};
    public virtual float speed
    {
        get
        {
            float passiveBonus = 0;
            foreach (Skill skill in skillComponent.skills)
                if (skill.level > 0 && skill.data is PassiveSkill passiveSkill)
                    passiveBonus += passiveSkill.speedBonus.Get(skill.level);

            float buffBonus = 0;
            foreach (Buff buff in skillComponent.buffs)
                buffBonus += buff.speedBonus;

            // base + passives + buffs
            return _speed.Get(level.current) + passiveBonus + buffBonus;
        }
    }

    [Header("Events")]
    public UnityEvent OnCancelAction; 

    void Awake(){
        level = GetComponent<Level>();
        health = GetComponent<Health>();

        if(GetComponent<Movement>()!=null) movement = GetComponent<Movement>();
        if(GetComponent<Combat>()!=null) combat = GetComponent<Combat>();

        abilitys = GetComponents<BaseAbility>();
        
        if(GetComponent<Mana>()!=null) skillAbility = GetComponent<Mana>();
        else if(GetComponent<Rage>()!=null) skillAbility = GetComponent<Rage>();
        else if(GetComponent<Energy>()!=null) skillAbility = GetComponent<Energy>();

        OnInit(SupIsLocal());
    }

    void Update()
    {
        // 只有角色已处于世界地图时才需要移动或智能大脑控制
        if(RPGManager.Instance.gateState == GateState.World){
            if (movement != null)
                // 角色行动速度更新
                movement.ChangeSpeed(speed);

            if(brain !=null ){
                // 角色行为逻辑更新
                brain.UpdateClient(this);
            }
            
        }
    }

    void OnMouseDown()
    {
        if (Player.localPlayer != null &&
            !Utils.IsCursorOverUserInterface() &&
            (Player.localPlayer.state == "IDLE" ||
             Player.localPlayer.state == "MOVING" ||
             Player.localPlayer.state == "CASTING" ||
             Player.localPlayer.state == "STUNNED"))
        {
            Player.localPlayer.useSkillWhenCloser = -1;
            Player.localPlayer.indicator.SetViaParent(transform);

            if (Player.localPlayer.target != this)
            {
                // target it
                if(RPGManager.Instance.gateState == GateState.World) 
                    Player.localPlayer.CmdSetTarget(netIdentity);
            }
        }
    }

    /// -><summary>可被调用更新角色的行动状态</summary>
    public void RpcSkillState(string state){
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

    

    // 显示与隐藏相关
    void OnEnable()
    {
        OnShow(SupIsLocal());
    }

    void OnDisable()
    {
        OnHide(SupIsLocal());
    }

    public virtual void OnInit(bool local = false) {
        
    }
    public virtual void OnShow(bool local = false)
    {
    }
    public virtual void OnHide(bool local = false)
    {
    }

    // 超前在RPGManager.LocalPlayerToScene前判断是否是本地角色
    bool SupIsLocal()
    {
        string localName1 = $"{Player.localName}(Clone)";
        string localName2 = Player.localName;
        if(localName1 == gameObject.name || localName2 == gameObject.name)
            return true;
        else
            return false;
    }

    // Fsm 相关
    protected IFsm<Entity> Fsm;
    protected List<FsmState<Entity>> StateList;
    private void CreateFsm()
    {
        if(RPGManager.Instance.Fsm == null) return;
        AddFsmState();
        Fsm = RPGManager.Instance.Fsm.CreateFsm(gameObject.name, this, StateList);
        StartFsm();
    }

    private void DestroyFsm()
    {
        if(RPGManager.Instance.Fsm == null) return;
        RPGManager.Instance.Fsm.DestroyFsm(Fsm);
        foreach (var item in StateList)
        {
            ReferencePool.Release((IReference) item);
        }

        StateList.Clear();
        Fsm = null;
    }

    protected virtual void AddFsmState(){}

    protected virtual void StartFsm(){}
}
