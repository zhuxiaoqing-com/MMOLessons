using System;
using System.Net;

using ET;
namespace MMOGame
{
    [ActorMessageHandler]
    public class KickOutPlayer : AMActorRpcHandler<Scene,KickOutPlayer_R2G,KickOutPlayer_G2R>
    {
        protected override async ETTask Run(Scene scene, KickOutPlayer_R2G request, KickOutPlayer_G2R response,Action reply)
        {
            //获取realm上的UserComponent
            User user = null;
            var userComponent = scene.GetComponent<UserComponent>();
            if(userComponent!=null) user =  userComponent.Get(request.UserId);

            // 移除旧的SessionUserComponent和Session
            if(user!=null) 
            {
                // 获取网关上的 NetKcpComponent
                NetKcpComponent kcp = (NetKcpComponent)NetMgr.GetNetComponent(user.GateApp);
                Session session = kcp.GetChild<Session>(user.GateSessionId);

                if(session!=null){
                    var old_sionUserCom = session.GetComponent<SessionUserComponent>();

                    if(old_sionUserCom!=null)
                        session.RemoveComponent<SessionUserComponent>();
                    
                    // session.Send(new KickOutPlayer_R2C(){Message = "已存在旧登录下线《===="});
                    session.Dispose();
                }

                //通知realm，玩家下线
                StartSceneConfig config = RealmGateAddressHelper.GetRealm(scene.Zone);
                MessageHelper.SendActor(config.InstanceId,
                    new PlayerOffline_G2R() { UserId = user.UserId, GateApp = scene.Name });
                
                //移除old user
                userComponent.Remove(user.UserId);
                Log.Info($"完成旧的组件和对象移除.........|||");
            }
            reply();
            await ETTask.CompletedTask;
        }
    }
}
