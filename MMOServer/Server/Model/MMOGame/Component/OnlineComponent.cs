using System.Collections.Generic;

using ET;
namespace MMOGame
{
    /// <summary>
    /// 在线组件，用于记录在线玩家 无扩展
    /// </summary>
    public class OnlineComponent : Component
    {
        /// <summary>
        /// 参数1：永久UserID 参数2：User对应Player所在的Gate的app编号
        /// </summary>
        private readonly Dictionary<long, string> dictionary = new Dictionary<long, string>();

        public void Clear(){
            dictionary.Clear();
        }
        /// <summary>
        /// 添加在线玩家 参数1：永久Id 参数2：所在Gate的app编号
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="gateAppId"></param>
        public void Add(long userId, string gateApp)
        {
            dictionary.Add(userId, gateApp);
        }

        /// <summary>
        /// 获取在线玩家网关服务器ID
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public string GetGateApp(long userId)
        {
            string gateApp="";
            dictionary.TryGetValue(userId, out gateApp);
            return gateApp;
        }

        /// <summary>
        /// 移除在线玩家
        /// </summary>
        /// <param name="userId"></param>
        public void Remove(long userId)
        {
            dictionary.Remove(userId);
        }
    }
}