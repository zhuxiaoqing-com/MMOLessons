
using ET;
namespace MMOGame
{
	[ActorMessageHandler]
	public class SelectTargetHandler : AMActorLocationHandler<Unit, SelectTarget_C2M>
	{
		protected override async ETTask Run(Unit unit, SelectTarget_C2M message)
		{
            if(message.TargetNetId>0){
                RoleBase target = NetworkIdentity.Get((uint)message.TargetNetId).entity;
                unit.player.target = target;
            }else{
                unit.player.target = null;
            }
            
            // 广播技能消息
            MessageHelper.Broadcast(unit,new SelectTarget_M2C{
                UnitId = unit.Id,
                TargetNetId = message.TargetNetId
            });

			await ETTask.CompletedTask;
        }
	}
}