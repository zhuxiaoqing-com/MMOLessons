#if !NOT_UNITY
using System;
using UnityEngine;

namespace ET
{
    [ObjectSystem]
    public class OperaComponentAwakeSystem : AwakeSystem<OperaComponent>
    {
	    public override void Awake(OperaComponent self)
	    {
		    self.Awake();
	    }
    }

	[ObjectSystem]
	public class OperaComponentUpdateSystem : UpdateSystem<OperaComponent>
	{
		public override void Update(OperaComponent self)
		{
			self.Update();
		}
	}

	public class OperaComponent: Entity,IUpdate
    {
        public Vector3 ClickPoint;
	    public int MapMask { get; set; }
		private Vector3 _lastDirection { get; set; }

		private Unit unit;

	    public void Awake()
	    {
		   unit = GetParent<Unit>();
			_lastDirection = Vector3.zero;
		}

	    private readonly UnitOperation msg = new UnitOperation();
		private long lastSendTime;
		public void Update()
        {
			var p = unit.GameObject.transform.position;
			Quaternion rotation = unit.GameObject.transform.rotation;
			msg.X = (int)(p.x * 100);
			msg.Y = (int)(p.y * 100);
			msg.Z = (int)(p.z * 100);
			msg.RotA = rotation.x;
			msg.RotB = rotation.y;
			msg.RotC = rotation.z;
			msg.RotW = rotation.w;
			

			if (TimeHelper.ClientNow() - lastSendTime > 100)
			{
				lastSendTime = TimeHelper.ClientNow();
				if (Vector3.Distance(unit.LastPosition, p) < 0.05f)
					return;
				unit.LastPosition = p;
				NetMgr.Gate.Send(msg);
			}
		}
    }
}
#endif