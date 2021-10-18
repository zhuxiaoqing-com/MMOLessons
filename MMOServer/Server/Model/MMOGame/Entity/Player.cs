using MongoDB.Bson.Serialization.Attributes;
using ET;
namespace MMOGame
{
    [ObjectSystem]
    public class GamerAwakeSystem : AwakeSystem<Player, long>
    {
        public override void Awake(Player self, long userid)
        {
            self.Awake(userid);
        }
    }

    /// <summary>
    /// 房间玩家对象
    /// </summary>
    public partial class Player : Entity
    {
        public long UserId { get;set; }
        public long CharaId { get; set; }
        public long UnitId { get; set; }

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
            this.UserId = userid;
            this.Start();
        }

        public void Start(){
            // this.movement = unit.GetComponent<CharacterMoveComponent>();
            // this.skillsCom = GetComponent<PlayerSkillsComponent>();
            // this.combat = GetComponent<CombatComponent>();
            // this.level = GetComponent<Level>();
            // this.health = GetComponent<Health>();
            // this.mana = GetComponent<Mana>();
        }
        
        public override void Dispose()
		{
			if (this.IsDisposed)
			{
				return;
			}

			base.Dispose();

			this.UserId = 0;
            this.UnitId = 0;
		}
    }
}