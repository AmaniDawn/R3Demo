using System;
using System.Collections.Generic;
using R3;
// ReSharper disable InconsistentNaming
// ReSharper disable MethodOverloadWithOptionalParameter

/// <summary>
/// 事件结构体需要实现的标记接口。
/// <remarks>用于限制 GameEvent 只处理显式声明的事件类型。</remarks>
/// </summary>
public interface IGameEvent { }

/// <summary>
/// 全局事件总线。
/// <remarks>按事件类型缓存独立的事件流，并提供订阅、发送和清空能力。</remarks>
/// </summary>
public static class GameEvent
{
    /// <summary>
    /// 屏蔽泛型差异后的事件流抽象，便于统一释放。
    /// </summary>
    private interface IEventStream : IDisposable { }

    static GameEvent() => Clear();

    /// <summary>
    /// 单个事件类型对应的一条事件流。
    /// </summary>
    private sealed class EventStream<T> : IEventStream where T : struct, IGameEvent
    {
        private readonly Subject<T> m_subject = new Subject<T>();

        /// <summary>
        /// 暴露给外部订阅的只读事件流。
        /// </summary>
        public Observable<T> Observable => m_subject;

        /// <summary>
        /// 向当前事件流广播一个事件值。
        /// </summary>
        public void Send(T value)
        {
            m_subject.OnNext(value);
        }

        /// <summary>
        /// 释放底层 Subject，终止该类型事件流。
        /// </summary>
        public void Dispose()
        {
            m_subject?.Dispose();
        }
    }

    /// <summary>
    /// 以事件类型为键缓存事件流，保证同一种事件共享同一个 Subject。
    /// </summary>
    private static readonly Dictionary<Type, IEventStream> s_eventStreams = new Dictionary<Type, IEventStream>();

    /// <summary>
    /// 获取指定事件类型的事件流。
    /// <remarks>如果不存在则延迟创建并缓存。</remarks>
    /// </summary>
    private static EventStream<T> GetEventStream<T>() where T : struct, IGameEvent
    {
        if (s_eventStreams.TryGetValue(typeof(T), out var stream))
        {
            return (EventStream<T>)stream;
        }

        var newStream = new EventStream<T>();
        s_eventStreams.Add(typeof(T), newStream);
        return newStream;
    }

    /// <summary>
    /// 获取指定事件类型的可订阅流。
    /// </summary>
    public static Observable<T> Get<T>() where T : struct, IGameEvent => GetEventStream<T>().Observable;

    /// <summary>
    /// 发送一个事件实例给所有订阅者。
    /// </summary>
    public static void Send<T>(T value) where T : struct, IGameEvent => GetEventStream<T>().Send(value);

    /// <summary>
    /// 清空并释放所有事件流。
    /// <remarks>通常用于重置全局事件系统状态。</remarks>
    /// </summary>
    public static void Clear()
    {
        foreach (var stream in s_eventStreams.Values)
        {
            stream.Dispose();
        }
        s_eventStreams.Clear();
    }
}