// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerOutcomeClaims
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using LocalPackages.Producer.Tasks;

namespace LocalPackages.Producer.Runtime
{
    internal sealed class ProducerOutcomeClaims
    {
        public readonly struct Claim
        {
            public ClaimFlowTask Task { get; }
            public ProducerBranchRun Watcher { get; }

            // PORTED_RVA: 0x5f07f40
            public Claim(ClaimFlowTask task, ProducerBranchRun watcher)
            {
                Task = task;
                Watcher = watcher;
            }
        }

        private readonly List<Claim> _pending = new List<Claim>();
        private float _window;
        private int _topPriority;
        private float _openedAt;

        // PORTED_RVA: 0x5f077a0
        public int Count => _pending.Count;

        // PORTED_RVA: 0x5f07f48
        public ProducerOutcomeClaims()
        {
        }

        // PORTED_RVA: 0x5f077e8
        public void Reset(float window, int topPriority)
        {
            _pending.Clear();
            _window = window;
            _topPriority = topPriority;
        }

        // PORTED_RVA: 0x5f07868
        public void Add(Claim claim, IProducerClock clock)
        {
            if (_pending.Count == 0)
                _openedAt = clock != null ? clock.Now : 0f;

            _pending.Add(claim);
        }

        // PORTED_RVA: 0x5f079d0
        public bool IsDue(IProducerClock clock)
        {
            if (_pending.Count == 0)
                return false;

            if (clock == null || _window <= 0f)
                return true;

            if (clock.Now - _openedAt >= _window)
                return true;

            return _pending[IndexOfWinner()].Task.Priority >= _topPriority;
        }

        // PORTED_RVA: 0x5f07be0
        public void Withdraw(ProducerTask task)
        {
            for (int i = _pending.Count - 1; i >= 0; i--)
            {
                if (_pending[i].Task == task)
                    _pending.RemoveAt(i);
            }
        }

        // PORTED_RVA: 0x5f07ca0
        public void Clear()
        {
            _pending.Clear();
        }

        // PORTED_RVA: 0x5f07d10
        public Claim TakeWinner(List<Claim> granted)
        {
            Claim winner = _pending[IndexOfWinner()];
            foreach (Claim claim in _pending)
            {
                if (claim.Watcher == winner.Watcher)
                    granted.Add(claim);
            }

            _pending.Clear();
            return winner;
        }

        // PORTED_RVA: 0x5f07b10
        private int IndexOfWinner()
        {
            int winner = 0;
            for (int i = 1; i < _pending.Count; i++)
            {
                if (_pending[i].Task.Priority > _pending[winner].Task.Priority)
                    winner = i;
            }

            return winner;
        }
    }
}
