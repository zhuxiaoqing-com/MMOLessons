using UnityEngine;

// 角色怒气组件
[DisallowMultipleComponent]
public class Rage : BaseAbility
{
    
    // 如果设置为非重生满能力值，这里设置重生怒气为20
    void Start(){
        if(!spawnFull) current = 20;
    }

}