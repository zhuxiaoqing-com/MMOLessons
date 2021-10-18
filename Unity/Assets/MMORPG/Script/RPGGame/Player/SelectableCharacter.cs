using UnityEngine;
using Mirror;
[DisallowMultipleComponent]
public class SelectableCharacter : MonoBehaviour
{
    public  bool selected = false;
    private Player player;
    void Awake(){
        player = GetComponent<Player>();
    }
    void OnMouseDown()
    {
        if(Utils.IsCursorOverUserInterface()) return;
        Manager.RPG.CharaId = player.CharaId;
        
        Debug.Log(player.nickName);
    }

    void Update()
    {
        // 移除选中标识
        // if ( Mgr.RPG.selection != index)
        // {
        //     GetComponent<PlayerIndicator>().Clear();
        // }
    }
}
