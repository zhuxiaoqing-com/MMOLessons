using UnityEngine;

using ET;
namespace MMOGame
{
	public class Sprite: Entity
	{
		public Entity entity {get;set;}
#if NOT_UNITY
		public NetworkIdentity identity{ get; set; }
#endif
		public uint netId;
		public string Class ;
        public string Name;
        public string type;

		public int baseHealth;
		public int perHealth;

		public int mapId;

        public int taskId;

        public int battleState;

        public long pickingsId;

        public override void OnInteract(){}
#if NOT_UNITY
		public override void Start(){
            //movement = Unit.GetComponent<CharacterMoveComponent>();
            //skillsCom = GetComponent<PlayerSkillsComponent>();
            combat = GetComponent<CombatComponent>();
            level = GetComponent<Level>();
            health = GetComponent<Health>();
            mana = GetComponent<Mana>();
            health.spawnFull = true;
			health.baseHealth = new LinearInt(){baseValue = 2000,bonusPerLevel = 50};
			level.max = 50;
            level.current = 20;
            base.childrenStart();
        }
#endif

    }
}