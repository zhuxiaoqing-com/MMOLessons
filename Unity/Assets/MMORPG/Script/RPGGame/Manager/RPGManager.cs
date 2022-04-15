using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using MTAssets.EasyMinimapSystem;
using MMOGame;
using Mirror;
/// <summary>
/// 游戏总管理,负责管理其他所有的管理者
/// </summary>
public partial class RPGManager : MonoBehaviour,IRPGManager
{
    [HideInInspector]public GameObject ItemPool;
    public static GameObject Global;
    public static RPGManager Instance { get; private set; } // RPGManager单例
    public FactoryManager FactoryManager { get; private set; }
    public UIManager UIManager { get; private set; }
    public UIFacade mUIFacade { get; private set; }

    public Transform select_camLocation;
    public Transform create_spawnLoaction;
    public Transform create_camLoaction;
    public Transform select_spawnLoaction;

    // 可选角色类集
    [HideInInspector] public List<Player> playerClasses = new List<Player>(); 
    [HideInInspector] public List<Entity> entityClasses = new List<Entity>(); 

    // 选中的进入游戏地图场景的本地角色
    private GameObject localPlayer;
    
    // 进入场景的角色CharaId
    public long CharaId = 0;
    public static NetworkIdentity localIdentity { get; private set; }

    [HideInInspector] public RoleViewer roleViewer;
    [HideInInspector] public ClassViewer classViewer;

    // 网关状态
    public GateState gateState = GateState.Offline;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        Mgr.RPG = Instance as IRPGManager;

        // ItemPool
        Global = GameObject.Find("/Global");
        ItemPool = new GameObject();
        ItemPool.name = "ItemPool";
        ItemPool.transform.SetParent(Global.transform, false);

        UIManager = new UIManager();
        FactoryManager = new FactoryManager();
        mUIFacade = UIManager.mUIFacade;
        mUIFacade.currentScene.EnterScene();

        // 职业与角色预览器初始
        roleViewer = gameObject.AddComponent<RoleViewer>();
        classViewer = gameObject.AddComponent<ClassViewer>();
    }

    // 被网络层调用，登录后加载所有创建的角色进行预览
    public void LoadAllPreview(MMOGame.CharacterInfo[] characters)
    {
        foreach (MMOGame.CharacterInfo chara in characters)
        {
            // 选角预览器
            GameObject playerObj = roleViewer.ViewRole(chara.Class,chara.Name);

            // 加载网络属性
            NetData.LoadNetPlayer(chara, playerObj);
        }
    }

    public void LocalPlayerToScene(GameObject playerObj=null){
        Player player = playerObj.GetComponent<Player>();
        localPlayer =  playerObj;
        
        // location
        localPlayer.transform.position = select_spawnLoaction.position;
        localPlayer.transform.rotation = select_spawnLoaction.rotation;

        // localPlayer
        Player.localPlayer = localPlayer.GetComponent<Player>();
        localIdentity =  localPlayer.GetComponent<NetworkIdentity>(); 

        // 刷新能力条
        MapUIFramePanel mapUIFrame = mUIFacade.GetUIPanel(StringManager.MapUIFramePanel) as MapUIFramePanel;
        mapUIFrame.uIAbility.RefreshAbility();
        
        // 激活CameraMMO，目标设为角色
        CameraMMO cameraMMO = Camera.main.GetComponent<CameraMMO>();
        cameraMMO.enabled = true;
        cameraMMO.target = localPlayer.transform;

        // 添加角色在场景中的同步单例
        NetworkScene networkScene = GameObject.Find("Global").AddComponent<NetworkScene>();
         
        // movement
        localPlayer.GetComponent<CharacterMovement>().enabled = true;
        networkScene.StartNetwork();
    }

    public void OtherPlayersToScene(GameObject playerObj=null){
        playerObj.transform.position = select_spawnLoaction.position;
        playerObj.transform.rotation = select_spawnLoaction.rotation;
        // 激活角色的移动控制组件
        playerObj.GetComponent<CharacterMovement>().enabled = true;
    }

    public void ClearLoaclPlayer(){
        CameraMMO cameraMMO = Camera.main.GetComponent<CameraMMO>();
        cameraMMO.enabled = false;
        cameraMMO.target = null;
        if(localPlayer!=null) Destroy(localPlayer);
        
        // 移除角色在场景中的同步单例
        Destroy(GameObject.Find("Global").GetComponent<NetworkScene>());
    }

    public void FindUnitPrefabs(GameObject[] unitPrefabs)
    {
        playerClasses = FindUnitClasses<Player>(unitPrefabs);
        entityClasses = FindUnitClasses<Entity>(unitPrefabs);
    }

    public List<T> FindUnitClasses<T>(GameObject[] prefabs)
    {
        List<T> classes = new List<T>();
        foreach (GameObject prefab in prefabs)
        {
            T entity = prefab.GetComponent<T>();
            if (entity != null)
                classes.Add(entity);
        }
        return classes;
    }

    // 将游戏物体放回对象池的方法
    public void PushItem(FactoryType factoryType, string itemName, GameObject item)
    {
        FactoryManager.factoryDict[factoryType].PushItem(itemName, item);
    }

    // 获取游戏物体的方法
    public GameObject GetItem(FactoryType factoryType, string itemName,GameObject prefab=null)
    {
        if(prefab!=null) return FactoryManager.factoryDict[factoryType].GetItem(itemName,prefab);
        else return FactoryManager.factoryDict[factoryType].GetItem(itemName);
    }

    public void CamLocation(Transform location){
        Camera.main.transform.position = location.position;
        Camera.main.transform.rotation = location.rotation;
    }

    // 实例化游戏物体的方法
    public GameObject CreateItem(GameObject prefab)
    {
        return Instantiate(prefab);
    }

}