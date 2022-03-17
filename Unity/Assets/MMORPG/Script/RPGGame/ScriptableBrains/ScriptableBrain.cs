using UnityEngine;

public abstract class ScriptableBrain : ScriptableNonAlloc
{
    // 实际是在服务端，暂时放在前端。更新状态机，返回接下来的角色状态
    public abstract string UpdateState(Entity entity);

    // 更新客户端状态
    public abstract void UpdateClient(Entity entity);

    // DrawGizmos can be used to display debug information
    public virtual void DrawGizmos(Entity entity) {}
}