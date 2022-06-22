using System.Threading.Tasks;

namespace ET
{
    [ActorMessageHandler]
    public class M2G_ExitMapHandler : AMActorHandler<User, ExitMap_M2G>
    {
        protected override async ETTask Run(User user, ExitMap_M2G message)
        {
            // 重置ActorID,UnitId
            user.ActorId = 0;
            user.UnitId = 0;
            Log.Info("-------------->User ActorId重置");

            await ETTask.CompletedTask;
        }
    }
}