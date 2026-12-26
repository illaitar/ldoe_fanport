using Assets.Core.Manager.GameEvents;

namespace Assets.Core.Manager
{
    public sealed class EventInvokeInfo
    {
        private IGameEventData _lastData;

        public EventInvokeInfo(IGameEventData data)
        {
            _lastData = data;
        }

        public void SetLastData(IGameEventData data)
        {
            _lastData = data;
        }

        public T GetTypedData<T>() where T : class
        {
            return _lastData as T;
        }
    }
}
