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

    public void StartPreview(){
        viewRoot = new GameObject();
        viewRoot.name = "RoleViewRoot";
        players = RPGManager.Instance.playerList.ToArray();

        Vector3 sp = RPGManager.Instance.select_spawnLoaction.position;
        if(players.Length>0){
            
            // 生成创建角色列表
            for(int i=0;i<players.Length;++i){
                Player player = players[i].player;
                string nickName = players[i].nickName;

                GameObject go =  RPGManager.Instance.GetItem(FactoryType.GameObject,nickName,player.gameObject);
                go.transform.parent = viewRoot.transform;
                go.transform.position = sp+=Vector3.left*1.2f;
                go.transform.rotation = RPGManager.Instance.select_spawnLoaction.rotation;
                go.GetComponent<CharacterMovement>().enabled = false;
                go.name = nickName;
                go.GetComponent<Player>().nickName = nickName;
            }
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