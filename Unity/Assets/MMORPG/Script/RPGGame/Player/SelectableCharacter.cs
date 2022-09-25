using UnityEngine;
using Mirror;
[DisallowMultipleComponent]
public class SelectableCharacter : MonoBehaviour
{
    private Entity lastSigned;
    public PlayerIndicator playerIndicator;
    public Entity entity;
   
    void OnMouseDown()
    {
        if(Utils.IsCursorOverUserInterface()) return;

        if (lastSigned != null) lastSigned.gameObject.GetComponent<PlayerIndicator>().Clear();

        playerIndicator.SetViaParent(transform);

        // 大厅选中角色
        if(RPGManager.Instance.gateState == GateState.Lobby)
        {
            Player player = entity as Player;

            // >>CharaId 鼠标选中当前角色
            Mgr.MMO.CharaId = player.CharaId;
        }

        lastSigned = entity;

        if (Player.localPlayer == null ) return;

        if (Player.localPlayer.target != this)
        {
            // target it
            Player.localPlayer.useSkillWhenCloser = -1;
            Player.localPlayer.CmdSetTarget(entity.netIdentity);
        }
        else
        {
            // call OnInteract
            entity.OnInteract();
        }
    }
}