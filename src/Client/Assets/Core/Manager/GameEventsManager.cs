using System;
using System.Collections.Generic;
using Assets.Core.Manager.GameEvents;

namespace Assets.Core.Manager
{
    public sealed class GameEventsManager
    {
        private abstract class TypedHandlerListBase
        {
            internal abstract void Invoke(IGameEventData data);
            internal abstract void PurgeNulls();
        }

        private sealed class TypedHandlerList<T> : TypedHandlerListBase where T : class, IGameEventData
        {
            internal readonly List<Action<T>> Handlers = new List<Action<T>>();

            internal override void Invoke(IGameEventData data)
            {
                T typed = (T)data;
                int count = Handlers.Count;
                for (int i = 0; i < count; i++)
                {
                    Action<T> handler = Handlers[i];
                    if (handler != null)
                    {
                        handler(typed);
                    }
                }
            }

            internal override void PurgeNulls()
            {
                for (int i = Handlers.Count - 1; i >= 0; i--)
                {
                    if (Handlers[i] == null)
                    {
                        Handlers.RemoveAt(i);
                    }
                }
            }
        }

        private abstract class FieldInvoker
        {
            internal abstract void TryInvoke(IGameEventData data);
            internal abstract void PurgeNulls();
        }

        private sealed class FieldInvoker<TData> : FieldInvoker where TData : class, IGameEventData
        {
            private readonly Func<TData, FilterValue> _accessor;
            private readonly Dictionary<FilterValue, List<Action<TData>>> _handlers = new Dictionary<FilterValue, List<Action<TData>>>();

            internal FieldInvoker(Func<TData, FilterValue> accessor)
            {
                _accessor = accessor;
            }

            internal void Add(FilterValue value, Action<TData> handler)
            {
                if (!_handlers.TryGetValue(value, out List<Action<TData>> list))
                {
                    list = new List<Action<TData>>();
                    _handlers[value] = list;
                }

                list.Add(handler);
            }

            internal bool Remove(FilterValue value, Action<TData> handler, bool deferred)
            {
                if (!_handlers.TryGetValue(value, out List<Action<TData>> list))
                {
                    return false;
                }

                int index = list.IndexOf(handler);
                if (index < 0)
                {
                    return false;
                }

                if (deferred)
                {
                    list[index] = null;
                    return true;
                }

                list.RemoveAt(index);
                return false;
            }

            internal override void TryInvoke(IGameEventData data)
            {
                TData typed = (TData)data;
                FilterValue key = _accessor(typed);
                if (_handlers.TryGetValue(key, out List<Action<TData>> list))
                {
                    int count = list.Count;
                    for (int i = 0; i < count; i++)
                    {
                        Action<TData> handler = list[i];
                        if (handler != null)
                        {
                            handler(typed);
                        }
                    }
                }
            }

            internal override void PurgeNulls()
            {
                foreach (List<Action<TData>> list in _handlers.Values)
                {
                    for (int i = list.Count - 1; i >= 0; i--)
                    {
                        if (list[i] == null)
                        {
                            list.RemoveAt(i);
                        }
                    }
                }
            }
        }

        private readonly Dictionary<string, List<Action<EventInvokeInfo>>> _subscribers = new Dictionary<string, List<Action<EventInvokeInfo>>>();
        private readonly Dictionary<Type, TypedHandlerListBase> _typedHandlerLists = new Dictionary<Type, TypedHandlerListBase>();
        private readonly Dictionary<Type, List<FieldInvoker>> _fieldInvokers = new Dictionary<Type, List<FieldInvoker>>();
        private readonly Dictionary<object, FieldInvoker> _fieldToInvoker = new Dictionary<object, FieldInvoker>();
        private readonly Dictionary<string, EventInvokeInfo> _eventInvokes = new Dictionary<string, EventInvokeInfo>();
        private int _invokeDepth;
        private bool _hasPendingRemovals;

        public bool HasSubscribers(string eventId, Type dataType)
        {
            if (_subscribers.TryGetValue(eventId, out List<Action<EventInvokeInfo>> list) && list.Count > 0)
            {
                return true;
            }

            if (_typedHandlerLists.ContainsKey(dataType))
            {
                return true;
            }

            return _fieldInvokers.ContainsKey(dataType);
        }

        public void Subscribe(string eventId, Action<EventInvokeInfo> handler)
        {
            if (!_subscribers.TryGetValue(eventId, out List<Action<EventInvokeInfo>> list))
            {
                list = new List<Action<EventInvokeInfo>>();
                _subscribers[eventId] = list;
            }

            list.Add(handler);
        }

        public void Unsubscribe(string eventId, Action<EventInvokeInfo> handler)
        {
            if (!_subscribers.TryGetValue(eventId, out List<Action<EventInvokeInfo>> list))
            {
                return;
            }

            int index = list.IndexOf(handler);
            if (index < 0)
            {
                return;
            }

            if (_invokeDepth > 0)
            {
                list[index] = null;
                _hasPendingRemovals = true;
            }
            else
            {
                list.RemoveAt(index);
            }
        }

        public EventSubscription Subscribe<TContext>(Dictionary<string, TContext> handlers, Action<TContext, EventInvokeInfo> callback)
        {
            ValueTuple<string, Action<EventInvokeInfo>>[] entries = new ValueTuple<string, Action<EventInvokeInfo>>[handlers.Count];
            int index = 0;
            foreach (KeyValuePair<string, TContext> pair in handlers)
            {
                string eventId = pair.Key;
                TContext ctx = pair.Value;
                Action<EventInvokeInfo> handler = info => callback(ctx, info);
                entries[index] = new ValueTuple<string, Action<EventInvokeInfo>>(eventId, handler);
                Subscribe(eventId, handler);
                index++;
            }

            return new EventSubscription(this, entries);
        }

        public void Subscribe<T>(Action<T> handler) where T : class, IGameEventData
        {
            Type type = typeof(T);
            if (!_typedHandlerLists.TryGetValue(type, out TypedHandlerListBase listBase))
            {
                listBase = new TypedHandlerList<T>();
                _typedHandlerLists[type] = listBase;
            }

            ((TypedHandlerList<T>)listBase).Handlers.Add(handler);
        }

        public void Unsubscribe<T>(Action<T> handler) where T : class, IGameEventData
        {
            if (!_typedHandlerLists.TryGetValue(typeof(T), out TypedHandlerListBase listBase))
            {
                return;
            }

            List<Action<T>> handlers = ((TypedHandlerList<T>)listBase).Handlers;
            int index = handlers.IndexOf(handler);
            if (index < 0)
            {
                return;
            }

            if (_invokeDepth > 0)
            {
                handlers[index] = null;
                _hasPendingRemovals = true;
            }
            else
            {
                handlers.RemoveAt(index);
            }
        }

        public void Subscribe<TData>(GameEventField<TData> field, FilterValue value, Action<TData> handler) where TData : class, IGameEventData
        {
            GetOrCreateInvoker(field).Add(value, handler);
        }

        public void Subscribe<TData, TEnum>(GameEventField<TData> field, TEnum value, Action<TData> handler)
            where TData : class, IGameEventData
            where TEnum : struct, Enum
        {
            Subscribe(field, FilterValue.FromEnum(value), handler);
        }

        public void Unsubscribe<TData>(GameEventField<TData> field, FilterValue value, Action<TData> handler) where TData : class, IGameEventData
        {
            if (_fieldToInvoker.TryGetValue(field, out FieldInvoker invoker))
            {
                if (((FieldInvoker<TData>)invoker).Remove(value, handler, _invokeDepth > 0))
                {
                    _hasPendingRemovals = true;
                }
            }
        }

        public void Unsubscribe<TData, TEnum>(GameEventField<TData> field, TEnum value, Action<TData> handler)
            where TData : class, IGameEventData
            where TEnum : struct, Enum
        {
            Unsubscribe(field, FilterValue.FromEnum(value), handler);
        }

        private FieldInvoker<TData> GetOrCreateInvoker<TData>(GameEventField<TData> field) where TData : class, IGameEventData
        {
            if (_fieldToInvoker.TryGetValue(field, out FieldInvoker existing))
            {
                return (FieldInvoker<TData>)existing;
            }

            FieldInvoker<TData> invoker = new FieldInvoker<TData>(field.Accessor);
            _fieldToInvoker[field] = invoker;
            Type type = typeof(TData);
            if (!_fieldInvokers.TryGetValue(type, out List<FieldInvoker> list))
            {
                list = new List<FieldInvoker>();
                _fieldInvokers[type] = list;
            }

            list.Add(invoker);
            return invoker;
        }

        private void InvokeTargetedSubscribers(string eventId, EventInvokeInfo info, IGameEventData data)
        {
            InvokeBroadSubscribers(eventId, info);
            InvokeTypedSubscribers(data);
        }

        private void InvokeBroadSubscribers(string eventId, EventInvokeInfo info)
        {
            if (_subscribers.TryGetValue(eventId, out List<Action<EventInvokeInfo>> list))
            {
                int count = list.Count;
                for (int i = 0; i < count; i++)
                {
                    Action<EventInvokeInfo> handler = list[i];
                    if (handler != null)
                    {
                        handler(info);
                    }
                }
            }
        }

        private void InvokeTypedSubscribers(IGameEventData data)
        {
            Type type = data.GetType();
            if (_typedHandlerLists.TryGetValue(type, out TypedHandlerListBase listBase))
            {
                listBase.Invoke(data);
            }

            if (_fieldInvokers.TryGetValue(type, out List<FieldInvoker> invokers))
            {
                for (int i = 0; i < invokers.Count; i++)
                {
                    invokers[i].TryInvoke(data);
                }
            }
        }

        private void ProceedPendingRemovals()
        {
            _hasPendingRemovals = false;
            foreach (List<Action<EventInvokeInfo>> list in _subscribers.Values)
            {
                for (int i = list.Count - 1; i >= 0; i--)
                {
                    if (list[i] == null)
                    {
                        list.RemoveAt(i);
                    }
                }
            }

            foreach (TypedHandlerListBase listBase in _typedHandlerLists.Values)
            {
                listBase.PurgeNulls();
            }

            foreach (List<FieldInvoker> invokers in _fieldInvokers.Values)
            {
                foreach (FieldInvoker invoker in invokers)
                {
                    invoker.PurgeNulls();
                }
            }
        }

        public void TriggerEvent(IGameEventData data)
        {
            string eventId = data.EventId;
            if (!_eventInvokes.TryGetValue(eventId, out EventInvokeInfo info))
            {
                info = new EventInvokeInfo(data);
                _eventInvokes.Add(eventId, info);
            }
            else
            {
                info.SetLastData(data);
            }

            _invokeDepth++;
            InvokeTargetedSubscribers(eventId, info, data);
            _invokeDepth--;
            if (_invokeDepth == 0 && _hasPendingRemovals)
            {
                ProceedPendingRemovals();
            }
        }

        public void TriggerEvent(string eventId)
        {
            if (!_eventInvokes.TryGetValue(eventId, out EventInvokeInfo info))
            {
                info = new EventInvokeInfo(null);
                _eventInvokes.Add(eventId, info);
            }
            else
            {
                info.SetLastData(null);
            }

            _invokeDepth++;
            InvokeBroadSubscribers(eventId, info);
            _invokeDepth--;
            if (_invokeDepth == 0 && _hasPendingRemovals)
            {
                ProceedPendingRemovals();
            }
        }
    }
}
