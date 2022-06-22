namespace ET
{
    [ObjectSystem]
	public class UserSystem : AwakeSystem<User, long>
	{
		public override void Awake(User self, long a)
		{
			self.Awake(a);
		}
	}

    public sealed class User : Entity, IAwake, IAwake<long>, IDestroy
    {
        public long UserId;

        /// Gate name 
        public string GateApp { get; set; }

        /// gate session的实例id与id
        public long GateSessionInsId { get; set; }
        public long GateSessionId { get;set; }
        

        // unit实例id
        public long UnitId { get; set; }
        // unit实例id
		public long ActorId { get; set; }

        public void Awake(long id)
		{
			this.UserId = id;
		}

        public override void Dispose()
        {
            if (this.IsDisposed)
            {
                return;
            }
            base.Dispose();
            
            this.Id = 0;
            this.GateApp = "";
            this.GateSessionInsId = 0;
            this.GateSessionId = 0;
            this.ActorId = 0;
        }
    }
}