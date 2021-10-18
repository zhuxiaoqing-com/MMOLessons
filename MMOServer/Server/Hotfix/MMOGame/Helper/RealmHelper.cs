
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
            //判断用户是否在线，在线则踢下线
            string gateApp = scene.GetComponent<OnlineComponent>().GetGateApp(userId);
            if (string.IsNullOrEmpty(gateApp)) return;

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
        
        
        private static int value;
        /// <summary>
        /// 随机生成区号 1~
        /// </summary>
        public static long GenerateId()
        {
            //随机获得GateId 1~2
            int randomGateAppId = RandomHelper.RandomNumber(0, StartSceneConfigCategory.Instance.Gates.Count) + 1;
            long time = TimeHelper.ClientNowSeconds();
            //1540 2822 75   时间为10位数
            //区号取第11位数
            return (randomGateAppId *100000000000 + time + ++value);
        }

        /// <summary>
        /// 生成指定大区的账号 参数为1以上的整数
        /// </summary>
        /// <param name="GateAppId"></param>
        /// <returns></returns>
        public static long GenerateId(int GateAppId)
        {
            long time = TimeHelper.ClientNowSeconds();
            //1540 2822 75   时间为10位数
            //区号取第11位数
            return (GateAppId * 100000000000 + time + ++value);
        }

        /// <summary>
        /// 查询账号所在大区 参数为1以上的整数
        /// </summary>
        public static int GetGateAppIdFromUserId(long userID)
        {
            return (int)(userID/100000000000);
        }
    }
}