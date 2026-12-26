using System;

namespace Assets.Core.Manager
{
    public sealed class EventSubscription : IDisposable
    {
        private GameEventsManager _manager;
        private ValueTuple<string, Action<EventInvokeInfo>>[] _entries;

        internal EventSubscription(GameEventsManager manager, ValueTuple<string, Action<EventInvokeInfo>>[] entries)
        {
            _manager = manager;
            _entries = entries;
        }

        public void Dispose()
        {
            if (_entries == null)
            {
                return;
            }
            for (int i = 0; i < _entries.Length; i++)
            {
                _manager.Unsubscribe(_entries[i].Item1, _entries[i].Item2);
            }
            _entries = null;
            _manager = null;
        }
    }
}
