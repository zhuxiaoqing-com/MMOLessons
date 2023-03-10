using UnityEngine;
using ET;
namespace MMOGame
{
    public class C2M_SkillAttackHandler : AMActorLocationHandler<Unit, SkillStartCast_C2M>
    {
        protected override async ETTask Run(Unit unit, SkillStartCast_C2M message)
        {
            PlayerSkillsComponent skillsComponent = unit.player.GetComponent<PlayerSkillsComponent>();
            int index = skillsComponent.GetSkillIndexById(message.SkillId);

            if(skillsComponent.CheckCanUse(index)) 
            {
                skillsComponent.TryUse(index);

                // 判断是否活着
                if (skillsComponent.health.current > 0)
                {
                    MMOGame.RoleBase entity = skillsComponent.GetParent<MMOGame.RoleBase>();
                    SkillStartCast_M2C msg = new SkillStartCast_M2C{
                        UnitId = unit.Id,
                        TargetNetId = entity.target.GetComponent<NetworkIdentity>().netId,
                        SkillId = message.SkillId,
                        State = entity.state,
                    };

                    // 广播startCast
                    MessageHelper.Broadcast(unit,msg);
                }
            }
            await ETTask.CompletedTask;
        }
    }
}