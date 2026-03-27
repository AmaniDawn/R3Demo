using System;
using System.Collections;
using System.Collections.Generic;
using R3;
using UnityEngine;

public class Event : MonoBehaviour
{
    private float m_delaySeconds = 1f;

    void OnEnable()
    {
        Observable.Timer(TimeSpan.FromSeconds(m_delaySeconds))
            .Subscribe(_ => GameEvent.Send(new TimerElapsedEvent(m_delaySeconds)));

        GameEvent.Send(new ErrorMessageEvent("GameEvent Example"));
    }
}