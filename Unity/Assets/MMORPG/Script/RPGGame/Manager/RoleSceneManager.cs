using UnityEngine;
using MMOGame;
using ET;
using Mirror;
public partial class RPGManager : MonoBehaviour,IRPGManager
{
    public void CreateCharaResponse(int Error)
    {
        CreateRolePanel create = RPGManager.Instance.mUIFacade.GetUIPanel(StringManager.CreateRolePanel) as CreateRolePanel;
        if(Error == -1)
        {
            create.prompt.text = CDesc.CharaCreating;
            return;
        }

        if (Error == ErrorCode.ERR_CharacterAlreadyRegisted)
        {
            create.ResetCreate();
            create.prompt.text = CDesc.CharaCreatFailed;
            return;
        }
                                
        // >>process role 创建角色返回大厅界面
        create.BackToPanel();
    }

    public void Back2LoginScene()
    {
        // >>GateState
        RPGManager.Instance.gateState = GateState.Login;

        // UI切换
        
    }

}