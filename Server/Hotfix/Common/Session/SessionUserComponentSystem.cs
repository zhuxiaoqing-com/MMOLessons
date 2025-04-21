using ET;
namespace MMOGame
{
	public static class SessionPlayerComponentSystem
	{
		public class SessionPlayerComponentDestroySystem: DestroySystem<SessionUserComponent>
		{
			public override void Destroy(SessionUserComponent self)
			{
				// 发送断线消息,UnitId>0说明已经进入地图，否则说明还只是在大厅
				if(self.User.UnitId>0){
					ActorLocationSenderComponent.Instance.Send(self.User.UnitId, new G2M_SessionDisconnect());
				}
				
				KickOutPlayer.kick(self.DomainScene(), self.User.Id);
				//self.Domain.GetComponent<UserComponent>()?.Remove(self.User.Id);
			}
		}

		public static User GetMyUser(this SessionUserComponent self)
		{
			return self.Domain.GetComponent<UserComponent>().Get(self.User.Id);
		}
	}
}
