// 简单的buff技能效果组件
using UnityEngine;
using Mirror;

public class BuffSkillEffect : SkillEffect
{
    float lastRemainingTime = Mathf.Infinity;
    [HideInInspector] public string buffName;

    void Update()
    {
        // 只有当目标仍然存在时，buff仍然有效并且没有被重新释放
        if (target != null)
        {
            int index = target.skillComponent.GetBuffIndexByName(buffName);
            if (index != -1)
            {
                Buff buff = target.skillComponent.buffs[index];

                // 背动技能不刷新BuffTimeRemaining
                if(buff.isPassive){
                    transform.position = target.collider.bounds.center;
                    return;
                }
                
                // 非背动技能刷新BuffTimeRemaining
                if (lastRemainingTime >= buff.BuffTimeRemaining()) {
                    transform.position = target.collider.bounds.center;
                    lastRemainingTime = buff.BuffTimeRemaining();
                    return;
                }
            }
        }

        // buff时间到移除buff技能特效物体及其网络身份对象
        // NetworkServer.Destroy(gameObject);
    }
}
