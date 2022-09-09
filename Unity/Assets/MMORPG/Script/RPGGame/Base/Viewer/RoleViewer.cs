using UnityEngine;
using System.Linq;
using PlatformCharacterController;
/// <summary>
/// 玩家角色预览
/// </summary>
public class RoleViewer :MonoBehaviour
{
    private Player[] classes;
    private GameObject viewRoot;

    public void StartPreview(){
        viewRoot = new GameObject("RoleViewRoot");
        classes = RPGManager.Instance.playerClasses.ToArray();
    }

    public GameObject ViewRole(string className,string roleName){
        Player prefab = classes.ToList().Find(p => p.ClassName == className);

        if (prefab != null)
        {
            GameObject go = RPGManager.Instance.GetItem(FactoryType.GameObject,"RV"+roleName,prefab.gameObject);
            go.name = "RV"+roleName;
            go.transform.parent = viewRoot.transform;
            
            RefreshLoaction();
            return go;
        }else Debug.LogError("no prefab found for class: " + className);;
        return null;
    }

    private void RefreshLoaction(){
        Vector3 sp = RPGManager.Instance.select_spawnLoaction.position;
        // 刷新角色位置
        for(int i=0;i<viewRoot.transform.childCount;++i)
        {
            GameObject go =  viewRoot.transform.GetChild(i).gameObject;
            go.transform.parent = viewRoot.transform;
            Vector3 p = sp+=Vector3.left*1.2f;
            go.GetComponent<Movement>().SetPosition(p);
            go.transform.rotation = RPGManager.Instance.select_spawnLoaction.rotation;
        }
    }
    
    public void ClearPreview(){
        for (int i = viewRoot.transform.childCount - 1; i >= 0; i--) {
            GameObject go = viewRoot.transform.GetChild(i).gameObject;
            RPGManager.Instance.PushItem(FactoryType.GameObject,go.name,go);
        }
        Destroy(viewRoot);
    }
}