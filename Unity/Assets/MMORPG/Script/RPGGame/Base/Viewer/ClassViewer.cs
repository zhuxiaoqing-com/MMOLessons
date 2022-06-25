using UnityEngine;
using System.Linq;

/// <summary>
/// 角色职业预览
/// </summary>
public class ClassViewer :MonoBehaviour
{
    private Player[] classes;
    private GameObject viewRoot;
    [HideInInspector]public GameObject current;

    public void StartPreview(){
        viewRoot = new GameObject("ClassViewRoot");
        classes = RPGManager.Instance.playerClasses.ToArray();
    }

    public GameObject ViewClass(string className){
        if(viewRoot==null) viewRoot = new GameObject("ClassViewRoot");
        if(current!=null) RPGManager.Instance.PushItem(FactoryType.GameObject,current.name,current);
        
        Player prefab = classes.ToList().Find(p => p.ClassName == className);

        if (prefab != null)
        {
            GameObject go =  RPGManager.Instance.GetItem(FactoryType.GameObject,"CV"+className,prefab.gameObject);
            go.transform.parent = viewRoot.transform;
            go.transform.position = RPGManager.Instance.create_spawnLoaction.position;
            go.transform.rotation = RPGManager.Instance.create_spawnLoaction.rotation;
            go.name = "CV"+className;
            current = go;

            CharacterMovement movement = go.GetComponent<CharacterMovement>();
            if(movement!=null)movement.enabled = false;
        }else Debug.LogError("no prefab found for class: " + className);;
        return null;
    }
    
    public void ClearPreview(){
        RPGManager.Instance.PushItem(FactoryType.GameObject,current.name,current);
        Destroy(viewRoot);
    }
}