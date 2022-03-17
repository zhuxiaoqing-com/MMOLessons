using UnityEngine;
using Mirror;
[DisallowMultipleComponent]
public class SelectableCharacter : MonoBehaviour
{
    public static Entity lastSigned;
    private Entity entity;
    void Awake(){
        entity = GetComponent<Entity>();
    }
    void OnMouseDown()
    {
        if(Utils.IsCursorOverUserInterface()) return;

        if (lastSigned!=null) lastSigned.gameObject.GetComponent<PlayerIndicator>().Clear();

        GetComponent<PlayerIndicator>().SetViaParent(transform);
        if(RPGManager.Instance.gateState == GateState.World) 
        {
            Player.localPlayer.CmdSetTarget(entity.netIdentity);
        }  
        if(RPGManager.Instance.gateState == GateState.Lobby)
        {
            Player player = entity as Player;

            // >>CharaId 鼠标选中当前角色
            Mgr.MMO.CharaId = player.CharaId;
        }

        lastSigned = entity;
    }
}