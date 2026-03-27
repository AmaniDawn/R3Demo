using System;
using System.Collections;
using System.Collections.Generic;
using R3;
using R3.Triggers;
using UnityEngine;

public class EventExample : MonoEventBehaviour
{
    protected override void OnEventEnable()
    {
        RegisterEvent<TimerElapsedEvent>(e => Debug.Log($"Timer Elapsed: {e.DelaySeconds}"));

        this.OnTriggerEnterAsObservable().Subscribe(collision =>
        {
            GameEvent.Send(new ErrorMessageEvent($"发生碰撞 : {collision.name}"));
        }).RegisterEvent(GameEventScope);

        RegisterEvent<ErrorMessageEvent>(e => Debug.Log($"ErrorMessageEvent: {e.Msg}"));
    }
}