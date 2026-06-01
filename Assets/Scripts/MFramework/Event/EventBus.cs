using System;
using System.Collections.Generic;
using MFramework.Event;

public static class EventBus
{
    private static readonly Dictionary<Type, List<object>> EventDict = new();

    public static void Subscribe<TEvent>(IEventReceiver<TEvent> receiver)
        where TEvent : IEvent
    {
        Type eventType = typeof(TEvent);

        if (!EventDict.TryGetValue(eventType, out var receivers))
        {
            receivers = new List<object>();
            EventDict[eventType] = receivers;
        }
        if (!receivers.Contains(receiver))
        {
            receivers.Add(receiver);
        }
    }

    //取消订阅

    public static void Unsubscribe<TEvent>(IEventReceiver<TEvent> receiver)
        where TEvent : IEvent
    {
        Type eventType = typeof(TEvent);

        if (EventDict.TryGetValue(eventType, out var receivers))
        {
            receivers.Remove(receiver);
            if (receivers.Count == 0)
            {
                EventDict.Remove(eventType);
            }
        }
    }

    public static void Publish<TEvent>(TEvent evt)
        where TEvent : IEvent
    {
        Type eventType = typeof(TEvent);

        if (!EventDict.TryGetValue(eventType, out var receivers)) return;
        if (receivers == null || receivers.Count == 0)
        {
            EventDict.Remove(eventType);
            return;
        }

        for (int i = receivers.Count - 1; i >= 0; i--)
        {
            var obj = receivers[i];
            if (obj is UnityEngine.Object unityObj && unityObj == null)
            {
                receivers.RemoveAt(i);
                continue;
            }
            ((IEventReceiver<TEvent>)obj).OnEvent(evt);
        }

        if (receivers.Count == 0)
        {
            EventDict.Remove(eventType);
        }
    }
}
