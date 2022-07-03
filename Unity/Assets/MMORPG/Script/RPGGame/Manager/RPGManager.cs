
using UnityEngine;
using System.Collections.Generic;
using MMOGame;
using Mirror;

// RPGManager单例，对游戏层的管理与调用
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
    [HideInInspector] public List<Player> playerClasses = new List<Player>(); // 所有玩家 
    [HideInInspector] public List<Entity> entityClasses = new List<Entity>(); // 所有角色

    // 选中的进入游戏地图场景的本地角色
    private GameObject localPlayer;


    private void Awake()
    {
        if (Instance == null) Instance = this;
        Mgr.RPG = Instance as IRPGManager;

        // ItemPool
        Global = GameObject.Find("/Global");
        ItemPool = new GameObject();
        ItemPool.name = "ItemPool";
        ItemPool.transform.SetParent(Global.transform, false);

        // UIManager = new UIManager();
        // FactoryManager = new FactoryManager();
        // mUIFacade = UIManager.mUIFacade;
        // mUIFacade.currentScene.EnterScene();

        
    }

    // 游戏层通过网络层接口获取角色预制体对象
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

    // 实例化游戏物体的方法
    public GameObject CreateItem(GameObject prefab)
    {
        return Instantiate(prefab);
    }

}