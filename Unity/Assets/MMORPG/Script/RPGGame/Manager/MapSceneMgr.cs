using System;
using UnityEngine;
using MMOGame;
using ET;
using Mirror;
using PlatformCharacterController;

public partial class RPGManager : MonoBehaviour,IRPGManager
{
    MapUIFramePanel _mapUIFrame;
    public MapUIFramePanel mapUIFrame
    {
        get{
            if(_mapUIFrame == null) _mapUIFrame = RPGManager.Instance.mUIFacade.GetUIPanel(StringManager.MapUIFramePanel) as MapUIFramePanel;
            return _mapUIFrame;
        }
    }

    void Update() 
    {
        UpdateLocalUnitState();
    }

    // >>>!! 刷新localUnitState
    void UpdateLocalUnitState()
    {
        if (localObj == null) return;
        CharacterMovement movement = localObj.GetComponent<CharacterMovement>();
        UnitState unitState = new UnitState(){
            Position = movement.transform.position,
            Rotation = movement.transform.rotation,
            MoveSpeed = movement.RunningSpeed,
            MoveState = movement.state,
        };

        Mgr.localUnitState = unitState;
    }

    public void RpcSyncUnitState(GameObject go,UnitState UnitState)
    {
        go.GetComponent<NetCharaMovement>().RpcSyncUnitState(UnitState);
    }

    public void EnterMapScene(int mapId = 0){
        // >>GateState
        RPGManager.Instance.gateState = GateState.World;

        // UI切换
        selectRole.ExitPanel();
        mUIFacade.ChangeScene(new MapScene(mUIFacade));

        // 如果有切换场景需求，可以通过参数mapId确定场景名，再切换unity scene
        // 
    }

    public void Back2LobbyScene(){
        // >>GateState
        RPGManager.Instance.gateState = GateState.Lobby;
        RPGManager.Instance.ClearLoaclPlayer();
        
        // UI切换
        mapUIFrame.ExitPanel();
        mUIFacade.ChangeScene(new RoleScene(mUIFacade));

        // 如果有切换场景需求，返回登录大厅
        // ...
    }

    // 创建赋值网络数据的角色对象
    public GameObject CreateNetPlayer(MMOGame.CharacterInfo chara,bool isLocal = false){
        // !>>> 在创建go实例之前赋值Player静态属性localName
        // 这样当角色go被创建时，Awake中就可以通过localName来判断是否是本地玩家
        if(isLocal) Player.localName = chara.Name;

        // 加载网络属性
        GameObject go = NetData.LoadNetPlayer(chara);
        go.GetComponent<NetworkIdentity>().OnSpawned(chara.NetId);
        
        // 获得UnitId
        go.GetComponent<Player>().UnitId = chara.UnitId;
        return go;
    }

    public GameObject CreateNetSprite(string className,SpriteInfo spriteInfo)
    {
        Entity prefab = entityClasses.Find(p => p.name == className);
        if (prefab != null)
        {
            GameObject go =  RPGManager.Instance.GetItem(FactoryType.GameObject,className,prefab.gameObject);
            go.GetComponent<NetworkIdentity>().OnSpawned((uint)spriteInfo.NetId);
            go.name = spriteInfo.Class+spriteInfo.NetId;
            go.GetComponent<Level>().max = 50;
            go.GetComponent<Level>().current = 20;
            go.GetComponent<Health>().spawnFull = true;

            go.GetComponent<Health>().canRecover = false;
            go.GetComponent<Health>().baseAbility = new LinearInt(){baseValue = 2000,bonusPerLevel = 50};
        
            // 设置精灵对象
            go.gameObject.transform.position = spriteInfo.Position.ToV3();
            go.gameObject.transform.rotation = Quaternion.Euler(0,spriteInfo.Rotation,0);
            return go;
        }else return null;
    }

    public void RpcSelectTarget(GameObject go,int targetNetId){
        Player player = go.GetComponent<Player>();
        // 角色取消选中目标
        if(targetNetId<=0)
        {
            player.target = null;
            player.nextTarget = null;
            return;
        }

        Entity target = NetworkIdentity.Get((uint)targetNetId).entity;
        
        // 角色选中目标
        player.target = target;
        
    }

    public void RpcStartSkill(GameObject go,string state,int skillId){
        PlayerSkills playerSkills = go.GetComponent<PlayerSkills>();
        if(state == "") return;
        playerSkills.RpcStartSkill(skillId);
    }

    public void RpcFinishSkill(GameObject go,string state,int skillId,int damage){
        PlayerSkills PlayerSkills = go.GetComponent<PlayerSkills>();
        PlayerSkills.RpcFinishSkill(skillId,damage);
    }

    public void RpcSyncPlayerState(GameObject go,string state){
        go.GetComponent<Player>().RpcSyncPlayerState(state);
    }

}