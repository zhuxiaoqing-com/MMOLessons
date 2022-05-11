using UnityEngine;
using MMOGame;
using ET;
using Mirror;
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
    public GameObject CreateNetPlayer(MMOGame.CharacterInfo chara,long unitId,uint netId){
        // 加载网络属性
        GameObject go = NetData.LoadNetPlayer(chara,true);

        go.GetComponent<NetworkIdentity>().OnSpawned(netId);
        // 可根据CharacterInfo设置角色各组件属性，目录数据库还没存这些数据，暂时不用
        // go.GetComponent<Level>().max = 50;
        // go.GetComponent<Level>().current = 20;
        // go.GetComponent<Health>().spawnFull = true;
        // go.GetComponent<Health>().canRecover = false;
        // go.GetComponent<Health>().baseAbility = new LinearInt(){baseValue = 2000,bonusPerLevel = 50};

        // Player获得UnitId
        go.GetComponent<Player>().UnitId = unitId;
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
            // Collider co = go.gameObject.GetComponent<Monster>().collider;
			// Log.Info(co.bounds.center.ToString()+"/"+co.bounds.size.ToString());
            return go;
        }else return null;
    }

    public void RPGSelTarget(GameObject go,int targetNetId){
        Entity target = NetworkIdentity.Get((uint)targetNetId).entity;
        Player player = go.GetComponent<Player>();
        
        // 角色选中目标
        if(targetNetId>0){
            player.target = target;
        // 角色取消选中目标
        }else{
            player.target = null;
        }
    }

    public void RPGStartMove(GameObject go,Move move){
        go.GetComponent<CharacterMovement>().RpcFixedMove(move);
    }

    public void RPGStartSkill(GameObject go,string state,int skillId){
        PlayerBrain brain = go.GetComponent<Player>().brain as PlayerBrain;
        PlayerSkills playerSkills = go.GetComponent<PlayerSkills>();
        if(state == "") return;
        playerSkills.RpcStartSkill(skillId);
        brain.RpcNetState(state);
    }

    public void RPGFinishSkill(GameObject go,string state,int skillId,int damage){
        PlayerBrain brain = go.GetComponent<Player>().brain as PlayerBrain;
        PlayerSkills PlayerSkills = go.GetComponent<PlayerSkills>();
        PlayerSkills.RpcFinishSkill(skillId,damage);
        brain.RpcNetState(state);
    }

}