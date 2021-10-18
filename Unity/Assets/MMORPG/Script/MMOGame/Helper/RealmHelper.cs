using Mirror;
using ET;
// 认证服务帮助，注册登录验证，分配网关

namespace MMOGame
{
    public static class RealmHelper
    {
        public static async ETVoid Login(string account, string password)
        {
            LoginPanel login = Manager.RPG.mUIFacade.GetUIPanel(StringManager.LoginPanel) as LoginPanel;

            // 请求realm验证
            Login_R2C messageRealm = (Login_R2C)await NetMgr.CallRealm(
                new Login_C2R { Account = account, Password = password });
            login.prompt.text = CDesc.Logging;

            // 判断realm验证结果
            if (messageRealm.Error == ErrorCode.ERR_AccountOrPasswordError)
            {
                login.prompt.text = CDesc.LoginFailed;
                login.ResetLogin();
                return;
            }
            // 创建与保存网关session
            NetMgr.gateAddress = messageRealm.Address;
            
            // 请求登录网关
            LoginGate_G2C messageGate = (LoginGate_G2C)await NetMgr.NewGate.Call(
                new LoginGate_C2G() { Key = messageRealm.Key });
            
            // 判断登陆网关结果
            if (messageGate.Error == ErrorCode.ERR_ConnectGateKeyError)
            {
                login.prompt.text = CDesc.GateOvertime;
                login.ResetLogin();
                NetMgr.Gate.Dispose();
                return;
            }
            
            // 登录网关成功
            login.prompt.text = CDesc.LoginSuced;
        
            // 保存登录user
            User user = EntityFactory.CreateWithId<User, long>(messageGate.UserId);
            NetMgr.localUser = user;

            //加载选角大厅界面
            login.ToRoleScene();
            // Game.EventSystem.Run(EventIdType.CharacterSelection);
        }

        public static async ETVoid Register(string account, string password)
        {
            Register_R2C message = (Register_R2C)await NetMgr.CallRealm(
                new Register_C2R{ Account = account, Password = password });


            RegisterPanel reg = Manager.RPG.mUIFacade.GetUIPanel(StringManager.RegisterPanel) as RegisterPanel;

            if (message.Error == ErrorCode.ERR_AccountAlreadyRegisted)
            {
                reg.prompt.text = CDesc.RegFailed;
                reg.ResetRegister();
                return;
            }
            
            reg.prompt.text = CDesc.RegSuced;

            // 返回登录界面
            reg.BackToLogin();
            // Game.EventSystem.Run(EventIdType.BackLogin);
        }

    }
}