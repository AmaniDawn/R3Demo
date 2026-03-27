using System;
using R3;
using R3.Triggers;
using UnityEngine;
// ReSharper disable MemberCanBePrivate.Global

/// <summary>
/// 为挂在 Unity 对象上的事件行为提供统一的订阅生命周期。
/// <remarks>子类通过重写 OnEventEnable / OnEventDisable / OnEventDestroy</remarks>
/// <remarks>管理注册逻辑，而无需自己处理派发器的清理。</remarks>
/// </summary>
public abstract class MonoEventBehaviour : MonoBehaviour
{
    /// <summary>
    /// 当前行为持有的事件派发器。
    /// <remarks>用于统一登记订阅，并在禁用或销毁时自动释放。</remarks>
    /// </summary>
    protected GameEventScope GameEventScope { get; } = new GameEventScope();

    /// <summary>
    /// 对应 Unity 的 OnEnable。
    /// <remarks>子类通常在这里注册事件监听。</remarks>
    /// </summary>
    protected virtual void OnEventEnable() { }

    /// <summary>
    /// 对应 Unity 的 OnDisable。
    /// <remarks>子类可在这里执行禁用时的额外处理。</remarks>
    /// </summary>
    protected virtual void OnEventDisable() { }

    /// <summary>
    /// 对应 Unity 的 OnDestroy。
    /// <remarks>子类可在这里执行对象销毁前的收尾逻辑。</remarks>
    /// </summary>
    protected virtual void OnEventDestroy() { }

    /// <summary>
    /// 预留的事件订阅入口，便于子类通过派发器托管订阅生命周期。
    /// </summary>
    protected void RegisterEvent<T>(Action<T> callback) where T : struct, IGameEvent
    {
        GameEventScope.RegisterEvent(callback);
    }

    private void OnEnable()
    {
        OnEventEnable();
    }

    private void OnDisable()
    {
        OnEventDisable();
        // 物体失活时清空本轮订阅，避免重复注册或无效监听残留。
        GameEventScope.Clear();
    }

    private void OnDestroy()
    {
        OnEventDestroy();
        // 对象销毁时彻底释放派发器，后续不再允许登记订阅。
        GameEventScope.Dispose();
    }
}