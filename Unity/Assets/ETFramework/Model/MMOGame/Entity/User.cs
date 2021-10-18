using ET;
namespace MMOGame
{
    public sealed class User : Entity
    {
        /// <summary>
        /// Gate name
        /// </summary>    
        public string GateApp { get; set; }

        /// <summary>
        /// gate session的实例id与id
        /// </summary>
        public long GateSessionInsId { get; set; }
        public long GateSessionId { get;set; }
        

        // unit实例id
        public long UnitId { get; set; }
        // unit实例id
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