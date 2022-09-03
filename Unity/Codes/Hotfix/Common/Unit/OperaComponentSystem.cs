#if !NOT_UNITY
using System;
using UnityEngine;
using MMOGame;
using Mirror;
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
		private int plusSend = 0;


		// 更新本地UnitState到网络层Unit
		private void updateUnitState(UnitState state)
		{
			unit.Position = state.Position;
            unit.Rotation = state.Rotation;
            unit.MoveSpeed = state.MoveSpeed;
            unit.MoveState = state.MoveState;
		}

		public void Update()
        {
			updateUnitState(Mgr.localUnitState);

			var p = unit.GameObject.transform.position;
			Quaternion rotation = unit.GameObject.transform.rotation;
			msg.X = (int)(p.x * 1000);
			msg.Y = (int)(p.y * 1000);
			msg.Z = (int)(p.z * 1000);
			msg.RotA = rotation.x;
			msg.RotB = rotation.y;
			msg.RotC = rotation.z;
			msg.RotW = rotation.w;
			msg.MoveSpeed = unit.MoveSpeed;
			msg.MoveState = (MoveState)unit.MoveState;
			
			// 本地角色移动操作发送到服务器
			if (TimeHelper.ClientNow() - lastSendTime > 100)
			{
				lastSendTime = TimeHelper.ClientNow();
				if (Vector3.Distance(unit.LastPosition, p) < 0.05f)
				{
					if(plusSend>0) PlusSend(p);
					return;
				}

				plusSend = 1;
				unit.LastPosition = p;
				NetMgr.Gate.Send(msg);
			}
		}

		void PlusSend(Vector3 p)
		{
			plusSend = 0;
			msg.MoveSpeed = 0;
			unit.LastPosition = p;
			NetMgr.Gate.Send(msg);
		}
    }
}
#endif