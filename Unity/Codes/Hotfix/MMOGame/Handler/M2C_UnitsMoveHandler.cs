using UnityEngine;
using ET;
using Mirror;
namespace MMOGame
{
	[MessageHandler]
	public class M2C_UnitsMoveHandler : AMHandler<ResultMove_M2C>
	{
		protected override async ETTask Run(Session session, ResultMove_M2C message)
		{	
			Unit unit = NetMgr.zoneScene.GetComponent<UnitComponent>().Get(message.UnitId);
			
			if (unit != null && unit != NetMgr.zoneScene.GetComponent<UnitComponent>().MyUnit)
			{
				Move move = new Move((StateInfo)message.State,            // proto enum 转 c# enum
									// message.Route.ToByteArray()[0],    // proto bytestring 转 C# byte
									message.MovePosition.ToV3(), 
					 				message.YRotation,
									message.NSpeed,
									message.JumpLeg);

				// 调用CharacterMovement.RpcFixedMove
				CharacterMoveComponent characterMoveComponent = unit.GetComponent<CharacterMoveComponent>();
				if(characterMoveComponent!=null) characterMoveComponent.TryMove(move);
			}

			await ETTask.CompletedTask;
		}
	}
}
