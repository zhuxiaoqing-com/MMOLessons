using UnityEngine;
namespace ET
{
    [ObjectSystem]
    public class UnitSystem: AwakeSystem<Unit, int>
    {
        public override void Awake(Unit self, int configId)
        {
            self.ConfigId = configId;
        }
    }

#if !NOT_UNITY
    [ObjectSystem]
	public class UnitAwakeSystem : AwakeSystem<Unit,int,GameObject>
	{
		public override void Awake(Unit self, int configId, GameObject gameObject)
		{
			self.Awake(gameObject);
			self.ConfigId = configId;
		}
	}
#endif

}