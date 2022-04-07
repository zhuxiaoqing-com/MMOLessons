
using ET;
namespace MMOGame
{
	[ActorMessageHandler]
	public class Input_MoveHandler : AMActorLocationHandler<Unit, InputMove_C2M>
	{
		protected override async ETTask Run(Unit unit, InputMove_C2M message)
		{
            UnitStateComponent unitState = unit.GetComponent<UnitStateComponent>();
            
            Input_Move input_Move = CommandGCHelper.GetCommandInput<Input_Move>();
			input_Move.state = (StateInfo)message.State;
			input_Move.frame = message.Frame;
			input_Move.movePosition = message.MovePosition.ToV3();
			input_Move.yRotation = message.YRotation;
			input_Move.nSpeed = message.NSpeed;
			input_Move.jumpLeg = message.JumpLeg;

			unitState.GetInput(unitState.currGetInputFrame, input_Move);
			await ETTask.CompletedTask;
        }
	}
}