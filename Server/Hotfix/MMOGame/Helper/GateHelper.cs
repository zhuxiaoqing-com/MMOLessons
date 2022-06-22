using System.IO;
using System.Collections.Generic;
using ProtoBuf;
using System.Net;

using ET;
namespace MMOGame
{
    public static class GateHelper
    {
        /// <summary>
        /// 验证Session是否绑定了玩家
        /// </summary>
        /// <param name="session"></param>
        /// <returns></returns>
        public static bool SignSession(Scene scene,long userId)
        {
            if (scene.GetComponent<UserComponent>().Get(userId) == null)
            {
                return false;
            }
            return true;
        } 


    }
}