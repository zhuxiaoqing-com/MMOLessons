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

	public sealed class Unit: Entity
	{
		public long UserId { get;set; }
        public long CharaId { get; set; }

		public int ConfigId{get; set;}
		
		
		public override void Dispose()
		{
			if (this.IsDisposed)
			{
				return;
			}

			base.Dispose();
		}
	}
}