using UnityEngine;
using MMOGame;
using ET;
using Mirror;
public partial class RPGManager : MonoBehaviour,IRPGManager
{
    MapUIFramePanel _mapUIFrame;
    public MapUIFramePanel mapUIFrame
    {
        get{
            if(_mapUIFrame == null) _mapUIFrame = RPGManager.Instance.mUIFacade.GetUIPanel(StringManager.MapUIFramePanel) as MapUIFramePanel;
            return _mapUIFrame;
        }
    }

    public void EnterMapScene(int mapId = 0){
        // >>GateState
        RPGManager.Instance.gateState = GateState.World;

        // UI切换
        selectRole.ExitPanel();
        mUIFacade.ChangeScene(new MapScene(mUIFacade));

        // 如果有切换场景需求，可以通过参数mapId确定场景名，再切换unity scene
        // 
    }

    public void Back2LobbyScene(){
        // >>GateState
        RPGManager.Instance.gateState = GateState.Lobby;
        RPGManager.Instance.ClearLoaclPlayer();
        
        // UI切换
        mapUIFrame.ExitPanel();
        mUIFacade.ChangeScene(new RoleScene(mUIFacade));

        // 如果有切换场景需求，返回登录大厅
        // ...
    }

}