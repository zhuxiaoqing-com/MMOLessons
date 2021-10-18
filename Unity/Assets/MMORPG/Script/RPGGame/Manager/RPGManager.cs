using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using MTAssets.EasyMinimapSystem;
using Mirror;
/// <summary>
/// 游戏总管理,负责管理其他所有的管理者
/// </summary>
public class RPGManager : MonoBehaviour,IManager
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
    
    // 创建的角色集
    [HideInInspector] public List<RPlayer> playerList = new List<RPlayer>();

    // 选中的进入游戏地图场景的本地角色
    private GameObject localPlayer;
    
    // 进入场景的角色CharaId
    public long CharaId = 0;
    public static NetworkIdentity localIdentity { get; private set; }

    // [HideInInspector] public string selectClass;
    // [HideInInspector] public string selectName;
    [HideInInspector] public SelectRoleViewer roleViewer;
    [HideInInspector] public RoleClassViewer classViewer;

    // 网关状态
    public GateState gateState = GateState.Offline;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        Manager.RegisterManager(Instance.GetType().ToString(),Instance);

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
        roleViewer = gameObject.AddComponent<SelectRoleViewer>();
        classViewer = gameObject.AddComponent<RoleClassViewer>();
    }

    // 被网络层调用，创建新角色后，刷新选角预览
    public void RefreshPreview(CharacterInfo chara){
        GameObject playerObj = NetData.LoadNetPlayer(chara, playerClasses,true);

        // 刷新选角预览器
        roleViewer.RefreshPreview(playerObj);
    }

    // 被网络层调用，登录后加载所有创建的角色进行预览
    public void LoadAllPreview(CharacterInfo[] characters)
    {
        foreach (CharacterInfo chara in characters)
        {
            GameObject playerObj = NetData.LoadNetPlayer(chara, playerClasses,true);
            
            // 选角预览器
            roleViewer.RefreshPreview(playerObj);
        }
    }

    public void LocalPlayerToScene(GameObject playerObj=null){
        //localPlayer =  playerObj;
        Player player = playerObj.GetComponent<Player>();
        localPlayer =  playerObj;
        
        // location
        localPlayer.transform.position = select_spawnLoaction.position;
        localPlayer.transform.rotation = select_spawnLoaction.rotation;

        // movement
        localPlayer.GetComponent<CharacterMovement>().enabled = true;

        // localPlayer
        Player.localPlayer = localPlayer.GetComponent<Player>();
        localIdentity =  localPlayer.GetComponent<NetworkIdentity>(); 
        
        // camera
        CameraMMO cameraMMO = Camera.main.GetComponent<CameraMMO>();
        cameraMMO.enabled = true;
        cameraMMO.target = localPlayer.transform;

        // minimap
        SelectRolePanel select = Manager.RPG.mUIFacade.GetUIPanel(StringManager.SelectRolePanel) as SelectRolePanel;
        select.ToMapScene();
        MapUIFramePanel map = (MapUIFramePanel)UIManager.mUIFacade.GetUIPanel(StringManager.MapUIFramePanel);
        map.minimapRenderer.minimapCameraToShow = cameraMMO.minimapCamera.GetComponent<MinimapCamera>();
        map.bigmapRenderer.minimapCameraToShow = cameraMMO.bigmapCamera.GetComponent<MinimapCamera>();
    }

    public void OthersToScene(GameObject playerObj=null){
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
    }

    public void ClearPlayerList(){
        playerList.Clear();
    }

    // 创建赋值网络数据的角色对象
    public GameObject CreateNetPlayer(CharacterInfo chara){
        return NetData.LoadNetPlayer(chara, playerClasses);
    }

    public GameObject CreateNetSprite(string　className){
        Entity prefab = entityClasses.Find(p => p.name == className);
        if (prefab != null)
        {
            GameObject go =  RPGManager.Instance.GetItem(FactoryType.GameObject,className,prefab.gameObject);
            return go;
        }else return null;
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