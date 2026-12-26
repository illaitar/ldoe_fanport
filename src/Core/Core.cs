// PORTED_CLASS: Core.ThreadedJob
// PORTED_CLASS: Core.CustomEvents.CustomEventBase`1
// PORTED_CLASS: Core.CustomEvents.CustomEvent
// PORTED_CLASS: Core.CustomEvents.CustomEvent`1
// PORTED_CLASS: Core.CustomEvents.CustomEvent`2
// PORTED_CLASS: Core.CustomEvents.CustomEvent`3
// PORTED_CLASS: Core.CustomEvents.CustomEvent`4
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace Core
{
    public class ThreadedJob
    {
        private bool _isDone;
        private object _handle = new object();
        private readonly WaitCallback _run;
        protected string _error;

        // PORTED_RVA: 0x6096cc0
        public ThreadedJob()
        {
            _run = Run;
        }

        public bool IsDone
        {
            // PORTED_RVA: 0x6096d88
            get
            {
                lock (_handle)
                {
                    return _isDone;
                }
            }
            // PORTED_RVA: 0x6096e50
            set
            {
                lock (_handle)
                {
                    _isDone = value;
                }
            }
        }

        // PORTED_RVA: 0x6096f14
        public virtual void Start()
        {
            _error = null;
            IsDone = false;
            ThreadPool.QueueUserWorkItem(_run);
        }

        // PORTED_RVA: 0x6097008
        public string GetError()
        {
            return _error;
        }

        // PORTED_RVA: 0x6097010
        protected virtual void ThreadFunction()
        {
        }

        // PORTED_RVA: 0x6097014
        protected virtual void OnFinished()
        {
        }

        // PORTED_RVA: 0x6097018
        private bool Update()
        {
            if (IsDone)
            {
                OnFinished();
                return false;
            }
            return true;
        }

        // PORTED_RVA: 0x6097054
        // PORTED_RVA: 0x60970c0
        // PORTED_RVA: 0x60971b0
        // PORTED_RVA: 0x60971b4
        // PORTED_RVA: 0x6097228
        // PORTED_RVA: 0x6097230
        // PORTED_RVA: 0x6097268
        public IEnumerator WaitFor()
        {
            while (Update())
            {
                yield return null;
            }
        }

        // PORTED_RVA: 0x60970e8
        protected void Run(object o)
        {
            ThreadFunction();
            IsDone = true;
        }
    }
}

namespace Core.CustomEvents
{
    public abstract class CustomEventBase<TAction>
    {
        protected readonly HashSet<TAction> Handlers = new HashSet<TAction>();

        // PORTED_RVA: 0x82b3f44
        protected CustomEventBase()
        {
        }

        // PORTED_RVA: 0x82b3f54
        protected void AddHandler(TAction handler)
        {
            Handlers.Add(handler);
        }

        // PORTED_RVA: 0x82b3f74
        protected void RemoveHandler(TAction handler)
        {
            Handlers.Remove(handler);
        }

        // PORTED_RVA: 0x82b3f94
        public void Clear()
        {
            Handlers.Clear();
        }
    }

    public class CustomEvent : CustomEventBase<Action>
    {
        // PORTED_RVA: 0x6097468
        public CustomEvent()
        {
        }

        // PORTED_RVA: 0x6097270
        public static CustomEvent operator +(CustomEvent customEventBase, Action handler)
        {
            customEventBase.AddHandler(handler);
            return customEventBase;
        }

        // PORTED_RVA: 0x60972d0
        public static CustomEvent operator -(CustomEvent customEventBase, Action handler)
        {
            customEventBase.RemoveHandler(handler);
            return customEventBase;
        }

        // PORTED_RVA: 0x6097330
        public void Invoke()
        {
            foreach (Action handler in Handlers)
            {
                handler();
            }
        }
    }

    public class CustomEvent<T1> : CustomEventBase<Action<T1>>
    {
        // PORTED_RVA: 0x82b45e0
        public CustomEvent()
        {
        }

        // PORTED_RVA: 0x82b426c
        public static CustomEvent<T1> operator +(CustomEvent<T1> customEventBase, Action<T1> handler)
        {
            customEventBase.AddHandler(handler);
            return customEventBase;
        }

        // PORTED_RVA: 0x82b430c
        public static CustomEvent<T1> operator -(CustomEvent<T1> customEventBase, Action<T1> handler)
        {
            customEventBase.RemoveHandler(handler);
            return customEventBase;
        }

        // PORTED_RVA: 0x82b43ac
        public void Invoke(T1 arg1)
        {
            foreach (Action<T1> handler in Handlers)
            {
                handler(arg1);
            }
        }
    }

    public class CustomEvent<T1, T2> : CustomEventBase<Action<T1, T2>>
    {
        // PORTED_RVA: 0x82b48dc
        public CustomEvent()
        {
        }

        // PORTED_RVA: 0x82b45f0
        public static CustomEvent<T1, T2> operator +(CustomEvent<T1, T2> customEventBase, Action<T1, T2> handler)
        {
            customEventBase.AddHandler(handler);
            return customEventBase;
        }

        // PORTED_RVA: 0x82b4690
        public static CustomEvent<T1, T2> operator -(CustomEvent<T1, T2> customEventBase, Action<T1, T2> handler)
        {
            customEventBase.RemoveHandler(handler);
            return customEventBase;
        }

        // PORTED_RVA: 0x82b4730
        public void Invoke(T1 arg1, T2 arg2)
        {
            foreach (Action<T1, T2> handler in Handlers)
            {
                handler(arg1, arg2);
            }
        }
    }

    public class CustomEvent<T1, T2, T3> : CustomEventBase<Action<T1, T2, T3>>
    {
        // PORTED_RVA: 0x82b4c00
        public CustomEvent()
        {
        }

        // PORTED_RVA: 0x82b48ec
        public static CustomEvent<T1, T2, T3> operator +(CustomEvent<T1, T2, T3> customEventBase, Action<T1, T2, T3> handler)
        {
            customEventBase.AddHandler(handler);
            return customEventBase;
        }

        // PORTED_RVA: 0x82b498c
        public static CustomEvent<T1, T2, T3> operator -(CustomEvent<T1, T2, T3> customEventBase, Action<T1, T2, T3> handler)
        {
            customEventBase.RemoveHandler(handler);
            return customEventBase;
        }

        // PORTED_RVA: 0x82b4a2c
        public void Invoke(T1 arg1, T2 arg2, T3 arg3)
        {
            foreach (Action<T1, T2, T3> handler in Handlers)
            {
                handler(arg1, arg2, arg3);
            }
        }
    }

    public class CustomEvent<T1, T2, T3, T4> : CustomEventBase<Action<T1, T2, T3, T4>>
    {
        // PORTED_RVA: 0x82b4f24
        public CustomEvent()
        {
        }

        // PORTED_RVA: 0x82b4c10
        public static CustomEvent<T1, T2, T3, T4> operator +(CustomEvent<T1, T2, T3, T4> customEventBase, Action<T1, T2, T3, T4> handler)
        {
            customEventBase.AddHandler(handler);
            return customEventBase;
        }

        // PORTED_RVA: 0x82b4cb0
        public static CustomEvent<T1, T2, T3, T4> operator -(CustomEvent<T1, T2, T3, T4> customEventBase, Action<T1, T2, T3, T4> handler)
        {
            customEventBase.RemoveHandler(handler);
            return customEventBase;
        }

        // PORTED_RVA: 0x82b4d50
        public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        {
            foreach (Action<T1, T2, T3, T4> handler in Handlers)
            {
                handler(arg1, arg2, arg3, arg4);
            }
        }
    }
}
