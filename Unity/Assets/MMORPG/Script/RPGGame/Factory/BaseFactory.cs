using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 游戏物体工厂的基类
/// </summary>
public class BaseFactory : IBaseFactory
{
    protected Dictionary<string, GameObject> factoryDict = new Dictionary<string, GameObject>(); // 游戏物体资源(预制体)的字典
    protected Dictionary<string, Stack<GameObject>> objectPoolDict = new Dictionary<string, Stack<GameObject>>(); // 对象池字典
    protected string loadPath; // 加载路径

    public BaseFactory()
    {
        loadPath = "Prefabs/";
    }

    /// <summary>
    /// 获取，从对象池中取出
    /// </summary>
    public GameObject GetItem(string itemName,GameObject prefab=null)
    {
        GameObject item = GetItemFromPool(itemName,prefab);
        if (item != null) item.SetActiveX(true);
        return item;
    }

    /// <summary>
    /// 回收，放入对象池
    /// </summary>
    public void PushItem(string itemName, GameObject item)
    {
        item.SetActiveX(false); // 将要放入对象池的游戏物体失效
        item.transform.SetParent(RPGManager.Instance.ItemPool.transform);

        if (objectPoolDict.ContainsKey(itemName)) // 如果存在该对象池才放入(安全校验)
        {
            if (objectPoolDict[itemName].Count > 0) return;
            objectPoolDict[itemName].Push(item);
        }
        else // 异常处理(警告)
        {
            Debug.LogWarning(string.Format("对象池Push异常: 不存在{0}对象池", itemName));
        }
    }

    /// <summary>
    /// 实例化游戏物体的方法
    /// </summary>
    public GameObject CreateItem(GameObject prefab,string name)
    {
        GameObject item = null;
        if (prefab != null)
        {
            prefab.name = name;
            item = GameObject.Instantiate(prefab);
        }
        else
        {
            Debug.LogWarning(string.Format("实例化游戏物体异常: 不存在{0}预制体", prefab.name));
        }
        return item;
    }

    /// <summary>
    /// 尝试从对象池中取得实例或创建实例
    /// </summary>
    private GameObject GetItemFromPool(string itemName,GameObject prefab = null){
        GameObject item = null;

        // 如果不存在该对象池则创建
        if (!objectPoolDict.ContainsKey(itemName)) 
        {
            objectPoolDict.Add(itemName, new Stack<GameObject>());
        }
        
        // 对象池为空则创建实例，否则取出对象池中的实例
        if (objectPoolDict[itemName].Count == 0) 
        {
            item = CreateItem(prefab != null?prefab:GetResource(itemName),itemName);
            item.name = itemName;
        }
        else
        {
            item = objectPoolDict[itemName].Pop();
        }
        return item;
    }

    /// <summary>
    /// 从Resources加载资源的方法
    /// </summary>
    private GameObject GetResource(string itemName)
    {
        GameObject itemGO = null;
        string path = loadPath + itemName;
        if (factoryDict.ContainsKey(itemName)) // 如果工厂中有该资源
        {
            itemGO = factoryDict[itemName];
        }
        else
        {
            itemGO = Resources.Load<GameObject>(path); // 从文件夹中加载该资源
            factoryDict.Add(itemName, itemGO); // 将得到的资源放入资源字典当中
        }

        if (itemGO == null) //异常处理
        {
            Debug.LogError(string.Format("资源加载异常: {0}资源加载失败,加载路径为{1}", itemName, path));
        }

        return itemGO;
    }
}
