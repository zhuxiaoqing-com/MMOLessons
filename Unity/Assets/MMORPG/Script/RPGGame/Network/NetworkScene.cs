using System.Collections.Generic;
using MMOGame;
namespace Mirror
{
    /// <summary>
    /// 同步场景中的网络调度组件
    /// </summary>
    public class NetworkScene : NetworkBehaviourNonAlloc
    {

        public static NetworkScene singleton { get; private set; }

        void Awake()
        {
            if (singleton == null) singleton = this;
        }

        public void NetworkMove(Move move)
        {
            // ...
        }

        public void NetworkAttack(UseSkillInfo useSkill)
        {
            // ...
        }

        public void NetworkTarget(uint netId){
            Mgr.MMO.RpcSendTargetToServer(netId);
        }
        

    }
}
