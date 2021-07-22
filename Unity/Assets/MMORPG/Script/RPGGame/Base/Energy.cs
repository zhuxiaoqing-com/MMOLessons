using UnityEngine;

// 角色能量组件
[DisallowMultipleComponent]
public class Energy : BaseAbility
{

    // 如果设置为非重生满能力值，这里设置重生能量为20
    void Start(){
        if(!spawnFull) current = 20;
    }

}