using UnityEngine;
using ET;
namespace MMOGame
{
	public class Bandit: RoleBase
	{
		public Bandit(){
			this.bounds = new Bounds(new Vector3(0f, 1.2f, 0f),new Vector3(0.3f, 0.4f, 0.2f));
		}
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
        }
#endif
    }
}