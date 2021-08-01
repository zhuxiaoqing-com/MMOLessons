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

    // 放入对象池的方法
    public void PushItem(string itemName, GameObject item)
    {
        item.SetActive(false); // 将要放入对象池的游戏物体失效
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

    // 从对象池中取得实例的方法
    public GameObject GetItem(string itemName,GameObject prefab=null){
        if(prefab!=null) return TryPool(itemName,prefab);
        else return TryPool(itemName);
    }

    //**********************************************************************//
    // ** 对象池方法
    // ** 有预制体参数从预制体实例化物体，无则从资源加载
    //***********************************************************************//
    private GameObject TryPool(string itemName,GameObject prefab=null){
        GameObject itemGO = null;
        if (objectPoolDict.ContainsKey(itemName)) // 有对象池
        {
            if (objectPoolDict[itemName].Count == 0) // 对象池为空实例化物体
            {
                GameObject go;
                if (prefab != null) go = prefab;
                else go = GetResource(itemName); 
                 
                if (go != null){
                    itemGO = RPGManager.Instance.CreateItem(go);
                }
            }
            else // 对象池不为空取出实例
            {
                itemGO = objectPoolDict[itemName].Pop();
                itemGO.SetActive(true); 
            }
        }
        else // 没有对象池时创建对象池
        {
            objectPoolDict.Add(itemName, new Stack<GameObject>());

            GameObject go;
            if (prefab != null) go = prefab;
            else go = GetResource(itemName); 
                
            if (go != null){
                itemGO = RPGManager.Instance.CreateItem(go);
            }
        }

        if (itemGO == null) //异常处理
        {
            Debug.LogError(string.Format("对象池获取异常: 获取对象池实例{0}失败!", itemName));
        }
        return itemGO;
    }

    // 从Resources加载资源
    //**********************************************************************//
    // ** 整个对象池的实现有一个明显待完善的地方，就是这个获取资源的方式
    // ** 这里判断池中没有时，就直接从Resources资源目录中加载资源了，
    // ** 但其实资源加载是有多种方式的
    //***********************************************************************//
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
