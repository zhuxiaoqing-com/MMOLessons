using UnityEngine;
using MMOGame;
using ET;
using Mirror;
public partial class RPGManager : MonoBehaviour,IRPGManager
{
    SelectRolePanel _selectRole;
    public SelectRolePanel selectRole
    {
        get{
            if(_selectRole == null) _selectRole = RPGManager.Instance.mUIFacade.GetUIPanel(StringManager.SelectRolePanel) as SelectRolePanel;
            return _selectRole;
        }
    }
    CreateRolePanel _createRole;
    public CreateRolePanel createRole
    {
        get{
            if(_createRole == null) _createRole = RPGManager.Instance.mUIFacade.GetUIPanel(StringManager.CreateRolePanel) as CreateRolePanel;
            return _createRole;
        }
    }

    public void CreateCharaResponse(int Error)
    {
        if(Error == -1)
        {
            createRole.prompt.text = CDesc.CharaCreating;
            return;
        }

        if (Error == ErrorCode.ERR_CharacterAlreadyRegisted)
        {
            createRole.ResetCreate();
            createRole.prompt.text = CDesc.CharaCreatFailed;
            return;
        }
                                
        // >>process role 创建角色返回大厅界面
        createRole.BackToPanel();
    }

    public void Back2LoginScene()
    {
        // >>GateState
        RPGManager.Instance.gateState = GateState.Login;
        
        // UI切换
        selectRole.ExitPanel();
        mUIFacade.ChangeScene(new AccountScene(mUIFacade));
    }

}