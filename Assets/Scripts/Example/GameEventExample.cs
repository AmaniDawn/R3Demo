using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public readonly struct TimerElapsedEvent : IGameEvent
{
    public float DelaySeconds { get; }

    public TimerElapsedEvent(float delaySeconds)
    {
        DelaySeconds = delaySeconds;
    }
}

public readonly struct ErrorMessageEvent : IGameEvent
{
    public string Msg { get; }

    public ErrorMessageEvent(string msg)
    {
        Msg = msg;
    }
}