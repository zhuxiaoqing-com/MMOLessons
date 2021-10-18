using ET;
namespace MMOGame
{
    public sealed class User : Entity
    {
        /// Gate name
        public string GateApp { get; set; }

        // gate session的实例id与id
        public long GateSessionInsId { get; set; }
        public long GateSessionId { get;set; }
        
        // unit 的实例id与id
        public long UnitId { get; set; }
		public long ActorId { get; set; }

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