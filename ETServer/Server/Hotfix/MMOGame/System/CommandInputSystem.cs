using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ET;
using UnityEngine;
namespace MMOGame
{
    [CommandInput(typeof(Input_Move))]
    public class CommandInputSystem_Move: ICommandSimulater
    {

        public ICommandResult Simulate(ICommandInput commandInput, Unit unit)
        {
            Input_Move input_Move = commandInput as Input_Move;
            
            //TODO:做一些需要的判定
            // ...

            Result_Move result_Move = CommandGCHelper.GetCommandResult<Result_Move>();
            result_Move.unitId = input_Move.unitId;
            result_Move.state = input_Move.state;
            result_Move.frame = input_Move.frame;
            result_Move.movePosition = input_Move.movePosition;
            result_Move.yRotation = input_Move.yRotation;
            result_Move.nSpeed = input_Move.nSpeed;
            result_Move.jumpLeg = input_Move.jumpLeg;
            return result_Move;

        }
    }
}
