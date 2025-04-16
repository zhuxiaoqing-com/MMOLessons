
using System.Net;
using System.Threading.Tasks;

using ET;
namespace MMOGame
{
    public static class RealmHelper
    {
        /// <summary>
        /// 将已在线的玩家踢下线
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public static async ETTask KickOutPlayer(Scene scene,long userId)
        {
            //获取此User其它客户端与网关连接session
                /* 这里是向此User其它客户端发送一条测试消息，                                 */
                /* 你可以在移除它处登录用户前向之前客户端发送一条通知下线的消息让其返回登录界面  */
            var userComponent = scene.GetComponent<UserComponent>();
            User user =  userComponent.Get(userId);
            if(user!=null){
                //通知Gate服务器移除指定User
                KickOutPlayer_G2R message = (KickOutPlayer_G2R) await MessageHelper.CallActor(
                    scene.InstanceId,new KickOutPlayer_R2G() { UserId= userId });
            }
        }

        public static async ETTask KickOutPlayer1(Scene scene, long userId)
        {
            string gateApp = scene.GetComponent<OnlineComponent>().GetGateApp(userId);
            //通知Gate服务器移除指定User
            StartSceneConfig config = RealmGateAddressHelper.GetGate(scene.DomainZone(), gateApp);
            KickOutPlayer_G2R message = (KickOutPlayer_G2R)await MessageHelper.CallActor(
                config.InstanceId,new KickOutPlayer_R2G() { UserId= userId });
        }
    }
}