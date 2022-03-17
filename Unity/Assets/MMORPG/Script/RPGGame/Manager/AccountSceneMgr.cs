using UnityEngine;
using MMOGame;
using ET;
using Mirror;
public partial class RPGManager : MonoBehaviour,IRPGManager
{
    RegisterPanel reg;
    LoginPanel login;

    void Start()
    {
        reg = RPGManager.Instance.mUIFacade.GetUIPanel(StringManager.RegisterPanel) as RegisterPanel;
        login = RPGManager.Instance.mUIFacade.GetUIPanel(StringManager.LoginPanel) as LoginPanel;
    }

    public void RegisterResponse(int Error)
    {
        if(Error == -1)
        {
            reg.prompt.text = CDesc.Registering;
            return;
        }
        
        if (Error == ErrorCode.ERR_AccountAlreadyRegisted)
        {
            reg.ResetRegister();
            reg.prompt.text = CDesc.RegFailed;
            return;
        }
        
        // 注册成功
        reg.prompt.text = CDesc.RegSuced;

        // >>process account 返回登录界面
        reg.BackToPanel();
        reg.ResetRegister();
    }

    public void LoginResponse(int Error)
    {
        if(Error == -1)
        {
            login.prompt.text = CDesc.Logging;
            return;
        }

        // 判断realm验证结果
        if (Error == ErrorCode.ERR_AccountOrPasswordError)
        {
            login.ResetLogin();
            login.prompt.text = CDesc.LoginFailed;
            return;
        }
        
        // 判断登陆网关结果
        if (Error == ErrorCode.ERR_ConnectGateKeyError)
        {
            login.ResetLogin();
            login.prompt.text = CDesc.GateOvertime;
            return;
        }
        
        // 登录网关成功
        login.prompt.text = CDesc.LoginSuced;

        // >>GateState
        RPGManager.Instance.gateState = GateState.Lobby;
        login.ExitPanel();
        login.ResetLogin();

        // >>process role 从登录进入选角界面
        mUIFacade.ChangeScene(new RoleScene(mUIFacade));
        
    }
}