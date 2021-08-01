using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using MTAssets.EasyMinimapSystem;
/// <summary>
/// 游戏总管理,负责管理其他所有的管理者
/// </summary>


public class RPGManager : MonoBehaviour
{
    [HideInInspector]
    public GameObject ItemPool;
    public static GameObject Global;
    public static RPGManager Instance { get; private set; } // RPGManager单例
    public FactoryManager FactoryManager { get; private set; }
    public UIManager UIManager { get; private set; }

    // 几个场景特定的相机位置
    public Transform select_camLocation;
    public Transform create_spawnLoaction;
    public Transform create_camLoaction;
    public Transform select_spawnLoaction;

    // 可选角色类集
    [HideInInspector] public List<Player> playerClasses = new List<Player>(); 
    // 创建的角色集
    public List<RPlayer> playerList = new List<RPlayer>();
    
    // 选角界面选中的角色的预制体类名与昵称
    [HideInInspector] public string selectClass;
    [HideInInspector] public string selectName;

    // 选中的进入游戏地图场景的本地角色
    private GameObject localPlayer;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        if (Application.isPlaying) DontDestroyOnLoad(gameObject);

        // ItemPool
        Global = GameObject.Find("/Global");
        ItemPool = new GameObject();
        ItemPool.name = "ItemPool";
        ItemPool.transform.SetParent(Global.transform, false);

        UIManager = new UIManager();
        FactoryManager = new FactoryManager();

        // 起始UI场景
        UIManager.mUIFacade.ChangeScene(new AccountScene(UIManager.mUIFacade));
    }

    public void CreateLocalPlayer(){
        Player player = playerClasses.ToList().Find(p => p.ClassName == selectClass);
        localPlayer =  RPGManager.Instance.GetItem(FactoryType.GameObject,player.nickName,player.gameObject);
        
        // location
        localPlayer.transform.position = select_spawnLoaction.position;
        localPlayer.transform.rotation = select_spawnLoaction.rotation;

        // nickName and movement
        localPlayer.name = selectName;
        localPlayer.GetComponent<Player>().nickName = selectName;
        localPlayer.GetComponent<CharacterMovement>().enabled = true;
        
        // localPlayer
        Player.localPlayer = localPlayer.GetComponent<Player>();
        
        // camera
        CameraMMO cameraMMO = Camera.main.GetComponent<CameraMMO>();
        cameraMMO.enabled = true;
        cameraMMO.target = localPlayer.transform;

        // minimap
        MapUIFramePanel mapUI = (MapUIFramePanel)UIManager.mUIFacade.GetUIPanel(StringManager.MapUIFramePanel);
       
        mapUI.minimapRenderer.minimapCameraToShow = cameraMMO.minimapCamera.GetComponent<MinimapCamera>();
        mapUI.bigmapRenderer.minimapCameraToShow = cameraMMO.bigmapCamera.GetComponent<MinimapCamera>();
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

    public void NoneSelectd(){
        foreach(RPlayer rPlayer in playerList){
            Player player = rPlayer.player;
            selectClass = "";
            player.GetComponent<SelectableCharacter>().selected = false;
        }  
    }

    // 实例化游戏物体的方法
    public GameObject CreateItem(GameObject prefab)
    {
        return Instantiate(prefab);
    }

}