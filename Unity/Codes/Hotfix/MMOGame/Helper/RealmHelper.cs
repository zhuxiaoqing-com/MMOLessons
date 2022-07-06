using Mirror;
using ET;

// 认证服务帮助，注册登录验证，分配网关
namespace MMOGame
{
    public static class RealmHelper
    {
        public static async ETTask Login(string account, string password)
        {
            Mgr.RPG.LoginResponse(-1);
            
            // 请求realm验证
            Login_R2C messageRealm = (Login_R2C)await NetMgr.CallRealm(
                new Login_C2R { Account = account, Password = password });
            
            // 判断realm验证结果
            if (messageRealm.Error == ErrorCode.ERR_AccountOrPasswordError)
            {
                Mgr.RPG.LoginResponse(messageRealm.Error);
                return;
            }

            // 创建与保存网关session
            NetMgr.gateAddress = messageRealm.Address;
            
            // 请求登录网关
            LoginGate_G2C messageGate = (LoginGate_G2C)await NetMgr.NewGate.Call(
                new LoginGate_C2G() { Key = messageRealm.Key });
            
            // 判断登陆网关结果
            Mgr.RPG.LoginResponse(messageRealm.Error);
            if (messageGate.Error == ErrorCode.ERR_ConnectGateKeyError)
            {
                NetMgr.Gate.Dispose();
                return;
            }
             
            // >>MyId 保存登录user
            UserComponent userComponent =  NetMgr.zoneScene.GetComponent<UserComponent>();
            User user = userComponent.AddChildWithId<User,long>(messageGate.UserId);
            userComponent.Add(user);
            userComponent.MyId = messageGate.UserId;
        }

        public static async ETTask Register(string account, string password)
        {
            Mgr.RPG.RegisterResponse(-1);

            Register_R2C message = (Register_R2C)await NetMgr.CallRealm(
                new Register_C2R{ Account = account, Password = password });

            Mgr.RPG.RegisterResponse(message.Error);
        }

    }
}