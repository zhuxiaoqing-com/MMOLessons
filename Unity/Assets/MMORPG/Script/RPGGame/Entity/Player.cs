using System;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using PlatformCharacterController;
using MTAssets.EasyMinimapSystem;

public partial class Player : Entity
{
    [Header("Player Property")]
    public long CharaId;
    
    /// 绑定经验组件
    public Experience experience;

    /// 获取基类绑定的背包组件
    public PlayerInventory inventory => baseInventory as PlayerInventory;

    /// 获取基类绑定的装备组件
    public PlayerEquipment equipment => baseEquipment as PlayerEquipment;

    /// 获取绑定的技能工具条组件
    public PlayerSkillbar skillbar;


    /// 玩家目标选择指示器
    public PlayerIndicator indicator;

    /// 角色职业图标
    public Sprite classIcon; 

    /// 角色头像
    public Sprite portraitIcon;

    /// 全局本地玩
    public static string localName = "";
    public static Player localPlayer;
    [TextArea(1, 30)] public string toolTip; 

    /// 角色道具CD的数据容器，他是一个SyncDictionary<int, double>
    SyncDictionaryIntDouble itemCooldowns = new SyncDictionaryIntDouble();

    GameObject _nextTarget;
    public Entity nextTarget
    {
        get { return _nextTarget != null  ? _nextTarget.GetComponent<Entity>() : null; }
        set { _nextTarget = value != null ? value.gameObject : null; }
    }

    // 当移动到目标的攻击范围时，总是要移动
    // 比需要的更近一点，以容忍延迟和目标可能已经又移动了一点。
    [Header("Movement")]
    [Range(0.1f, 1)] public float attackToMoveRangeRatio = 0.8f;
    [HideInInspector] public int useSkillWhenCloser = -1;

    [Header("Interaction")]
    public float interactionRange = 4;
    public KeyCode cancelActionKey = KeyCode.Escape;
    public void CmdCancelAction() { 
        OnCancelAction.Invoke();
        // ...
    }
    
    void Start()
    {
        Animator ani = GetComponent<Animator>();
        foreach(AnimatorControllerParameter p in ani.parameters){
           // Debug.Log(p.name);
        }
    }

    void LateUpdate()
    {
        if(RPGManager.Instance.gateState == GateState.World){
            // 遍历技能动画参数
            for (int i=0;i<skillComponent.skills.Count;i++){
                Skill skill = skillComponent.skills[i];
                if (skill.level > 0 && HasAnimatorParameter(skill.name) && !(skill.data is PassiveSkill)){
                    animator.SetBool(skill.name, skill.CastTimeRemaining() > 0);
                }
            }      
        }
    }

    bool HasAnimatorParameter(string paramName){
        foreach(AnimatorControllerParameter p in animator.parameters){
            if(p.name == paramName) return true;
        }
        return false;
    }

    public void SetAnimatorParameter(string paramName, float value){
        if(!HasAnimatorParameter(paramName)) return;
        animator.SetFloat(paramName, value);
    }

    // CmdSetTarget /////////////////////////////////////////////////////////////
    /// -><summary> 切换设置角色目标的方法。</summary>
    public void CmdSetTarget(NetworkIdentity ni)
    {
        if(ni == null){
            // 向服务器发消息，取消选择目标
            NetworkScene.singleton.NetworkTarget(0);
            return;
        }
        // validate
        if (ni != null)
        {
            // 可以直接改变，或在casting之后改变
            if (state == "IDLE" || state == "MOVING" || state == "STUNNED")
                target = ni.GetComponent<Entity>();
            else if (state == "CASTING")
                nextTarget = ni.GetComponent<Entity>();

            // 向服务器发消息，选择目标
            NetworkScene.singleton.NetworkTarget(ni.netId);
        }
    }

    /// -><summary><c>GetItemCooldown</c> 获取道具的冷却时间</summary>
    public float GetItemCooldown(string cooldownCategory)
    {
        // 获取稳定的哈希以减少带宽
        int hash = cooldownCategory.GetStableHashCode();

        // 查找同类物品冷确
        if (itemCooldowns.TryGetValue(hash, out double cooldownEnd))
        {
            return NetworkTime.time >= cooldownEnd ? 0 : (float)(cooldownEnd - NetworkTime.time);
        }

        // none found
        return 0;
    }

    /// -><summary><c>SetItemCooldown</c> 设置道具的冷却时间</summary>
    public void SetItemCooldown(string cooldownCategory, float cooldown)
    {
        // 获取稳定的哈希以减少带宽
        int hash = cooldownCategory.GetStableHashCode();

        // save end time
        itemCooldowns[hash] = NetworkTime.time + cooldown;
    }


    bool cached = false;
    public override void OnInit()
    {
        bool local = SuperIsLocal();
        base.OnInit();
        if(!cached)
        {
            gameObject.AddComponent<NetworkIdentity>();
            if (local) 
            {
                gameObject.AddComponent<PlayerInput>();
            }
            else
            {
                if(movement!=null)Destroy(movement);
                movement = gameObject.AddComponent<NetCharaMovement>();
            }
        }

        movement.enabled = true;
        GetComponent<CharacterController>().enabled = true;
        cached = true;
    }

    public override void OnShow()
    {
        bool local = SuperIsLocal();
        base.OnShow();
        if(local)
        {
            CharacterMovement localMovement = movement as CharacterMovement;
            GetComponent<PlayerInput>().enabled = true;
            GetComponent<MinimapItem>().enabled = true;
            localMovement.CanControl = true;
            localMovement.PlayerInputs = GetComponent<PlayerInput>();
        }

        movement.enabled = true;
        GetComponent<CharacterController>().enabled = true;
    }

    public override void OnHide()
    {
        bool local = SuperIsLocal();
        base.OnHide();
        Movement movement = GetComponent<Movement>();
        if(local)
        {
            GetComponent<PlayerInput>().enabled = false;
            GetComponent<CharacterController>().enabled = false;
            GetComponent<MinimapItem>().enabled = false;
        }

        movement.enabled = false;
        GetComponent<CharacterController>().enabled = false;
    }

    // 超前到,可在RPGManager.LocalPlayerToScene前判断是否是本地角色
    bool SuperIsLocal()
    {
        string localName1 = $"{Player.localName}(Clone)";
        string localName2 = Player.localName;
        if(localName1 == gameObject.name || localName2 == gameObject.name)
            return true;
        else
            return false;
    }

    [SerializeField] string _state = "IDLE";
    public string state => _state;

    /// -><summary>可被调用同步玩家角色状态</summary>
    public void RpcSyncPlayerState(string state){
        _state = state;
    }

    public override void UpdateStateLogic()
    {
        if (GetComponent<NetworkIdentity>() == null) return;
        if (!isLocalPlayer) return;

        if (state == "IDLE" || state == "MOVING")
        {
            // 按下esc键盘，执行取消动作
            if (Input.GetKeyDown(cancelActionKey))
            {
                CmdCancelAction();
            }

            // 释放命令时TryUse技能，如果还有些距离没有CmdUse,
            // 当角色靠近并进入攻击范围时,仍然可以通过CmdUse攻击目标
            if(useSkillWhenCloser != -1){
                if (target!=null && CanAttack(target))
                {
                    if (CanAttack(target))
                    {
                        float range = skillComponent.skills[useSkillWhenCloser].castRange * attackToMoveRangeRatio;
                        if (Utils.ClosestDistance(this, target) <= range)
                        {
                            // 然后停止移动，开始攻击
                            ((PlayerSkills)skillComponent).CmdUse(useSkillWhenCloser);
                                // reset
                            useSkillWhenCloser = -1;
                        }
                        else
                        {
                            //Debug.Log("walking closer to target...");
                            Vector3 destination = Utils.ClosestPoint(target, transform.position);
                            movement.Navigate(destination, range);
                        }
                    }
                    // otherwise reset
                    else useSkillWhenCloser = -1;
                }
            }
        }
        else if (state == "CASTING")
        {
            // 保持面向目标
            // if (target && movement.DoCombatLookAt())
            //     movement.LookAtY(target.transform.position);

            // 如果escape键被按下，取消操作
            if (Input.GetKeyDown(cancelActionKey)) CmdCancelAction();
        }
        else if (state == "STUNNED")
        {
            // 如果escape键被按下，取消操作
            if (Input.GetKeyDown(cancelActionKey)) CmdCancelAction();
        }
        else if (state == "TRADING") {}
        else if (state == "CRAFTING") {}
        else if (state == "DEAD") {}
        else Debug.LogError("invalid state:" + state);
    }


    // interaction /////////////////////////////////////////////////////////////
    public override void OnInteract()
    {
        // not local player?
        if (this != localPlayer)
        {
            // 是否可被攻击
            if (localPlayer.CanAttack(this) && localPlayer.skillComponent.skills.Count > 0)
            {
                // 使用技能
                ((PlayerSkills)localPlayer.skillComponent).TryUse(0);
            }
            // 否则只是寻路走过去
            else
            {
                Vector3 destination = Utils.ClosestPoint(this, localPlayer.transform.position);
                localPlayer.movement.Navigate(destination, localPlayer.interactionRange);
            }
        }
    }

    /// -><summary><c>OnDeath</c> 玩家死亡时调用的方法，重写了基类方法。</summary>
    public override void OnDeath()
    {
        //调用基类方法
        base.OnDeath();
        //输出自己的死亡宣言
        Debug.Log("光荣战死...");
    }

}

