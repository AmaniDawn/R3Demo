using System;
using R3;

/// <summary>
/// GameEvent 相关的便捷扩展方法。
/// 用于减少事件订阅和派发器注册时的样板代码。
/// </summary>
public static class GameEventExtensions
{
    /// <summary>
    /// 订阅指定事件类型，并自动将订阅登记到派发器中。
    /// </summary>
    public static IDisposable RegisterEvent<T>(this GameEventScope scope, Action<T> onNext)
        where T : struct, IGameEvent
        => scope.Register(GameEvent.Get<T>().Subscribe(onNext));

    /// <summary>
    /// 将任意 IDisposable 订阅注册到指定派发器，便于链式调用, 绑定声明周期
    /// </summary>
    public static T RegisterEvent<T>(this T subscription, GameEventScope scope) where T : IDisposable
        => scope.Register(subscription);
}