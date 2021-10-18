using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using System.Text.RegularExpressions;
/// <summary>
/// 已创建角色预览
/// </summary>
public class SelectRoleViewer :MonoBehaviour
{
    // 玩家职业player类
    private RPlayer[] players;
    private GameObject viewRoot;
    [HideInInspector]
    public GameObject current;

    public void Awake(){
        viewRoot = new GameObject("RoleViewRoot");
    }

    public void RefreshPreview(GameObject go=null){
        if(viewRoot==null) viewRoot = new GameObject("RoleViewRoot");
        if(go!=null) go.transform.parent = viewRoot.transform;
        
        RefreshLoaction();
    }

    private void RefreshLoaction(){
        Vector3 sp = RPGManager.Instance.select_spawnLoaction.position;
        // 刷新角色位置
        for(int i=0;i<viewRoot.transform.childCount;++i){
            GameObject go =  viewRoot.transform.GetChild(i).gameObject;
            go.transform.parent = viewRoot.transform;
            go.transform.position = sp+=Vector3.left*1.2f;
            go.transform.rotation = RPGManager.Instance.select_spawnLoaction.rotation;
            go.GetComponent<CharacterMovement>().enabled = false;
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