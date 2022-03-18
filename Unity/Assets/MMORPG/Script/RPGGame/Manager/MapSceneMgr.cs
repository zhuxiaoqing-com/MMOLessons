using UnityEngine;
using MMOGame;
using ET;
using Mirror;
public partial class RPGManager : MonoBehaviour,IRPGManager
{
    // EnterMap
    public void EnterMapScene(int mapId = 0){
        // >>GateState
        RPGManager.Instance.gateState = GateState.World;

        // UI切换
        SelectRolePanel select = mUIFacade.GetUIPanel(StringManager.SelectRolePanel) as SelectRolePanel;
        select.ExitPanel();
        mUIFacade.ChangeScene(new MapScene(mUIFacade));

        // 如果有切换场景需求，可以通过参数mapId确定场景名，再切换unity scene
        // 
    }

    public void Back2LobbyScene(){
        // >>GateState
        RPGManager.Instance.gateState = GateState.Lobby;
        RPGManager.Instance.ClearLoaclPlayer();
        
        // UI切换
        

        // 如果有切换场景需求，返回登录大厅
        // ...
    }

    // 创建赋值网络数据的角色对象
    public GameObject CreateNetPlayer(MMOGame.CharacterInfo chara,long unitId,uint netId){
        // 加载网络属性
        GameObject go = NetData.LoadNetPlayer(chara);
        // Player prefab = playerClasses.Find(p => p.ClassName == chara.Class);
        // GameObject go = RPGManager.Instance.GetItem(FactoryType.GameObject,chara.Name,prefab.gameObject);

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
        GameObject go  = new GameObject();
        return go;
    }
    
    public void RPGStartMove(GameObject go,Move move){
        
    }

    public void RPGStartSkill(GameObject go,string state,int skillId){
        
    }

    public void RPGFinishSkill(GameObject go,string state,int skillId,int damage){
        
    }

    public void RPGSelTarget(GameObject go,int targetNetId){
        
    }
}