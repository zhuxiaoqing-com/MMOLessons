using UnityEngine;

public abstract class ScriptableBrain : ScriptableNonAlloc
{
    // 更新客户端状态
    public abstract void UpdateClient(Entity entity);

    // DrawGizmos can be used to display debug information
    public virtual void DrawGizmos(Entity entity) {}
}