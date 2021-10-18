using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using System.Text.RegularExpressions;
/// <summary>
/// 角色职业预览
/// </summary>
public class RoleClassViewer :MonoBehaviour
{
    // 玩家职业player类
    private Player[] classes;
    private GameObject viewRoot;
    [HideInInspector]
    public GameObject current;

    public void StartPreview(){
        viewRoot = new GameObject("ClassViewRoot");
        classes = RPGManager.Instance.playerClasses.ToArray();
    }

    public void PreviewRole(string className){
        if(viewRoot==null) viewRoot = new GameObject("ClassViewRoot");
        if(current!=null){
            RPGManager.Instance.PushItem(FactoryType.GameObject,current.name,current);
        }
        Player player = classes.ToList().Find(p => p.ClassName == className);
        // 缓存职业角色
        GameObject go =  RPGManager.Instance.GetItem(FactoryType.GameObject,className,player.gameObject);
        go.transform.parent = viewRoot.transform;
        go.transform.position = RPGManager.Instance.create_spawnLoaction.position;
        go.transform.rotation = RPGManager.Instance.create_spawnLoaction.rotation;
        CharacterMovement movement = go.GetComponent<CharacterMovement>();
        if(movement!=null)movement.enabled = false;
        go.name = className;
        current = go;
    }
    
    public void ClearPreview(){
        RPGManager.Instance.PushItem(FactoryType.GameObject,current.name,current);
        Destroy(viewRoot);
    }
}