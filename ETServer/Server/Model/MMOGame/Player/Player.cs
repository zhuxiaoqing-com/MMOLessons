using MongoDB.Bson.Serialization.Attributes;
using ET;
namespace MMOGame
{
    /// <summary>
    /// 房间玩家对象
    /// </summary>
    [ObjectSystem]
    public class PlayerAwakeSystem : AwakeSystem<Player,long>
    {
        public override void Awake(Player self,long id)
        {
            self.Awake(id);
        }
    }
    public partial class Player : Entity,IAwake<long>
    {
        public long UserId { get;set; }
        public long CharaId { get; set; }
        public long UnitId { get; set; }
		public long ActorID { get; set; }

        /// 玩家GateActorId,是网关User的实例id
        public long GActorId { get; set; }

        /// 玩家ClientActorId,是网关session的实例id
        public long CActorId { get; set; }
        
        /// <summary>
        /// 默认为假 Session断开/离开房间时触发离线
        /// </summary>
        public bool isOffline { get; set; }


        public Entity nextTarget { get; set; }

        internal bool respawnRequested;
        public void CmdRespawn() { 
            respawnRequested = true; 
        }

        internal bool cancelActionRequested;
        public void CmdCancelAction() { 
            cancelActionRequested = true; 
        }

        public void Awake(long userid)
        {
            UserId = userid;
            IsRegister = true;
        }

        public override void Start()
        {
            level = GetComponent<Level>();
            health = GetComponent<Health>();
            mana = GetComponent<Mana>();
            health.spawnFull = true;

            movement = Unit.GetComponent<MoveComponent>();
            skillsComponent = GetComponent<PlayerSkillsComponent>();
            combat = GetComponent<CombatComponent>();
            
            base.childrenStart();
        }

        
        public override void Dispose()
		{
			if (this.IsDisposed)
			{
				return;
			}

			base.Dispose();

			this.UserId = 0;
            this.GActorId = 0;
            this.isOffline = false;
		}
    }
}