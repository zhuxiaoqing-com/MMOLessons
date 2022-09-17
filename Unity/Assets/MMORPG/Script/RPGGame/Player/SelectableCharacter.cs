using UnityEngine;
using Mirror;
[DisallowMultipleComponent]
public class SelectableCharacter : MonoBehaviour
{
    private static Entity lastSigned;
    public PlayerIndicator playerIndicator;
    public Entity entity;
   
    void OnMouseDown()
    {
        if(Utils.IsCursorOverUserInterface()) return;

        if (lastSigned!=null) lastSigned.gameObject.GetComponent<PlayerIndicator>().Clear();

        playerIndicator.SetViaParent(transform);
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