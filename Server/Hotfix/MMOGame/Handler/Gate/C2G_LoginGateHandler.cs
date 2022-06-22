using System;
using System.Net;

using ET;
namespace MMOGame
{
    [MessageHandler]
    public class LoginGateHandler : AMRpcHandler<LoginGate_C2G, LoginGate_G2C>
    {
        protected override async ETTask Run(Session session, LoginGate_C2G request,LoginGate_G2C response,Action reply)
        {
            // 疑问ZoneScene与DomainScene区别
            Scene scene = session.DomainScene();
            SessionKeyComponent SessionKeyComponent = session.DomainScene().GetComponent<SessionKeyComponent>();
            // 获取玩家的UserID,用key查出他的UserId，也是他的Account id
            long gateUserId = SessionKeyComponent.Get(request.Key);

            // 验证登录Key是否正确
            if (gateUserId == 0)
            {
                response.Error = ErrorCode.ERR_ConnectGateKeyError;
                //客户端提示：连接网关服务器超时
                reply();
                return;
            }

            // 使Key过期
            SessionKeyComponent.Remove(request.Key);
            session.RemoveComponent<SessionAcceptTimeoutComponent>();
            

            //// 说明：Account : 登录账号，包含用户名，密码
            ////      User : 游戏账号，登录用户的通用玩家信息
            ////             通过UserId，Zone可以取得区服中所有创建的角色
            ////      Player : 挂载角色各功能组件的实体
            ////      Unit : 挂载角色的位置组件实体

            
            // gateUserID传参创建User
            UserComponent userComponent = scene.GetComponent<UserComponent>();
			User user = userComponent.AddChildWithId<User>(gateUserId);
            userComponent.Add(user);

            user.AddComponent<MailBoxComponent>();

            // session挂SessionUser组件，user绑定到session上
            SessionUserComponent sessionUser = session.GetComponent<SessionUserComponent>();
            if(sessionUser!=null) sessionUser.User = user;
            else session.AddComponent<SessionUserComponent>().User = user;
            
            // 很关键：session挂MailBox组件可以通过MailBox进行actor通信
            MailBoxComponent mailBox = session.GetComponent<MailBoxComponent>();
            if(mailBox==null) session.AddComponent<MailBoxComponent, MailboxType>(MailboxType.GateSession);
            Log.Info($"logined sessionId:................{session.InstanceId}");

            // 构建realmSession通知Realm服务器 玩家已上线
            StartSceneConfig config = RealmGateAddressHelper.GetRealm(session.DomainZone());
            MessageHelper.SendActor(config.InstanceId,
                new PlayerOnline_G2R() { UserId = user.Id, GateApp = session.DomainScene().Name });
            
            // 设置User的参数
            user.GateApp = session.DomainScene().Name;   // 网关name,可以直接找到网关所在的scene
            user.GateSessionInsId = session.InstanceId;  // instanceId用于actor通信,网关会转发给与此session连接的客户端
            user.GateSessionId = session.Id;             // 通过网络组件,用id可以找到这个session
            user.ActorId = 0;                            // 用于发actor消息给user,在进入地图后得到值

            // session.Send(new G2C_TestHotfixMessage() { Info = "recv hotfix message success" });

            // 回复客户端
            response.UserId = user.Id;
            reply();

            await ETTask.CompletedTask;
            
            
        }
    }
}