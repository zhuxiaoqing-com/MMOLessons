using System;
using System.Collections.Generic;
using UnityEngine;
using ET;
namespace MMOGame
{
    public static class UnitStateComponentSystem
    {
        public static void GetInput(this UnitStateComponent unitState, int frame, ICommandInput commandInput)
        {
            try
            {
                CommandSimulaterComponent sim = Game.Scene.GetComponent<CommandSimulaterComponent>();
                var result = sim.commandSimulaters[commandInput.GetType()].Simulate(commandInput, unitState.unit);
                switch (result)
                {
                    case Result_Move result_Move:
                        // 输出数据传入CharacterMovementComponet
                        // 服务器上要有一份同样的角色移动数据，用于更新服务端的移动状态
                        Move move = new Move((StateInfo)result_Move.state,result_Move.frame,
												result_Move.movePosition, result_Move.yRotation,result_Move.nSpeed,result_Move.jumpLeg);
                        unitState.unit.GetComponent<CharacterMoveComponent>().TryMove(move);
                        unitState.result_Move.UnitId = unitState.unit.Id;
                        unitState.result_Move.Frame = frame;
                        unitState.result_Move.State = (ET.StateInfo)result_Move.state;
                        unitState.result_Move.MovePosition = result_Move.movePosition.ToV3Info();
                        unitState.result_Move.YRotation = result_Move.yRotation;
                        unitState.result_Move.NSpeed = result_Move.nSpeed;
                        unitState.result_Move.JumpLeg = result_Move.jumpLeg;
                        
                        // 广播移动消息
                        MessageHelper.Broadcast(unitState.unit,unitState.result_Move);
                        break;
                }
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());

            }
        }

    
    }
}