using ET;
namespace MMOGame
{
    public class UserAwakeSystem : AwakeSystem<User,long>
    {
        public override void Awake(User self, long id)
        {
            self.Awake(id);
        }
    }

    /// <summary>
    /// 玩家对象 在C2G_LoginGate_Handler中初始化参数
    /// </summary>
    public sealed class User : Entity
    {
        /// <summary>
        /// GamerId，也是Account id
        /// </summary>
        public long GamerId { get; private set; }
 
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
        // gamer实例id
		public long ActorId { get; set; }
        
        public void Awake(long id)
        {
            this.GamerId = id;
        }

        public override void Dispose()
        {
            if (this.IsDisposed)
            {
                return;
            }

            base.Dispose();
            
            this.GamerId = 0;
            this.GateApp = "";
            this.GateSessionInsId = 0;
            this.ActorId = 0;
        }
    }
}