using System;
using System.Collections.Generic;
// ReSharper disable ExpressionIsAlwaysNull

/// <summary>
/// 负责集中管理一组事件订阅。
/// <remarks>适合和 MonoBehaviour 生命周期绑定，统一清理注册项。</remarks>
/// </summary>
public sealed class GameEventScope : IDisposable
{
    /// <summary>
    /// 当前由派发器托管的所有可释放订阅。
    /// </summary>
    private readonly List<IDisposable> m_subscriptions = new List<IDisposable>();

    /// <summary>
    /// 标记派发器是否已经进入最终释放状态。
    /// </summary>
    private bool m_disposed;

    /// <summary>
    /// 派发器是否已被彻底释放。
    /// </summary>
    public bool Disposed => m_disposed;

    /// <summary>
    /// 当前登记中的订阅数量。
    /// </summary>
    public int Count => m_subscriptions.Count;

    /// <summary>
    /// 将一个订阅交给派发器管理。
    /// <remarks>如果派发器已释放，则立即释放传入订阅，避免资源泄漏。</remarks>
    /// </summary>
    public T Register<T>(T subscription) where T : IDisposable
    {
        if (subscription is null)
        {
            return subscription;
        }

        if (m_disposed)
        {
            subscription.Dispose();
        }
        else
        {
            m_subscriptions.Add(subscription);
        }

        return subscription;
    }

    /// <summary>
    /// 清空当前所有订阅，但允许后续继续注册。
    /// </summary>
    public void Clear()
    {
        DisposeSubscriptions(false);
    }

    /// <summary>
    /// 释放当前快照中的订阅。
    /// <remarks>markDisposed 为 true 时，派发器会进入不可再用状态。</remarks>
    /// </summary>
    private void DisposeSubscriptions(bool markDisposed)
    {
        if (markDisposed)
        {
            m_disposed = true;
        }
        // 倒序释放可以更接近栈式注册的生命周期习惯。
        for (var i = m_subscriptions.Count - 1; i >= 0; i--)
        {
            m_subscriptions[i].Dispose();
        }
        m_subscriptions.Clear();
    }

    /// <summary>
    /// 彻底释放派发器以及其持有的全部订阅。
    /// </summary>
    public void Dispose() => DisposeSubscriptions(true);
}