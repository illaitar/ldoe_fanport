// PORTED_CLASS: Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventQueue
namespace Assets.Core.Manager.GpgsGameStats
{
    public sealed class GpgsGameStatEventQueue
    {
        private readonly int _limit;
        private readonly global::System.Collections.Generic.Queue<global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEvent> _events = new global::System.Collections.Generic.Queue<global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEvent>();

        // PORTED_RVA: 0x58688bc
        public int Count => _events.Count;

        // PORTED_RVA: 0x5868904
        public GpgsGameStatEventQueue(int limit)
        {
            _limit = global::System.Math.Max(1, limit);
        }

        // PORTED_RVA: 0x58689d4
        public void Enqueue(global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEvent gameStatEvent)
        {
            if (gameStatEvent == null)
            {
                return;
            }

            while (_events.Count >= _limit)
            {
                _events.Dequeue();
            }

            _events.Enqueue(gameStatEvent);
        }

        // PORTED_RVA: 0x5868a88
        public void DrainTo(global::System.Action<global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEvent> consumer)
        {
            if (consumer == null)
            {
                _events.Clear();
                return;
            }

            while (_events.Count > 0)
            {
                consumer(_events.Dequeue());
            }
        }
    }
}
