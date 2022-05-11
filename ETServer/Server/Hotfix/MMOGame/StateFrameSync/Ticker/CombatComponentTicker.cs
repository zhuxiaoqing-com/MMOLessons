using System.Diagnostics;
using ET.EventType;
using UnityEngine;
using MMOGame;
namespace ET
{

    [LSF_Tickable(EntityType = typeof(CombatComponent))]
    public class CombatComponentTicker : ALSF_TickHandler<CombatComponent>
    {
        public override void OnLSF_Tick(CombatComponent entity, uint currentFrame, long deltaTime)
        {
                
        }

        public override bool OnLSF_CheckConsistency(CombatComponent entity, uint frame, ALSF_Cmd stateToCompare)
        {
            if (stateToCompare is LSF_AttackCmd attackCmd)
            {
                attackCmd.PassingConsistencyCheck = true;
            }

            return true;
        }
        
    }
}