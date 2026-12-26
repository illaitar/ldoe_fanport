// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.InputBlocker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public sealed class InputBlocker
    {
        private sealed class Lease : global::System.IDisposable
        {
            private global::Assets.Core.Game.Battle.InputModule.InputBlocker _owner;

            // PORTED_RVA: 0x4a8301c
            public Lease(global::Assets.Core.Game.Battle.InputModule.InputBlocker owner)
            {
                _owner = owner;
            }

            // PORTED_RVA: 0x4a83054
            public void Dispose()
            {
                var owner = _owner;
                _owner = null;
                owner?.SetBlocked(false);
            }
        }

        private int _count;

        // PORTED_RVA: 0x4a82db0
        // PORTED_RVA: 0x4a82e4c
        public event global::System.Action Changed;

        // PORTED_RVA: 0x4a82ee8
        public bool IsBlocked => _count > 0;

        // PORTED_RVA: 0x4a82ef8
        public void SetBlocked(bool blocked)
        {
            int previous = _count;
            int next = blocked ? previous + 1 : global::System.Math.Max(0, previous - 1);
            _count = next;
            if ((previous > 0) != (next > 0))
            {
                Changed?.Invoke();
            }
        }

        // PORTED_RVA: 0x4a82fa8
        public global::System.IDisposable Acquire()
        {
            SetBlocked(true);
            return new Lease(this);
        }

        // PORTED_RVA: 0x4a8304c
        public InputBlocker()
        {
        }
    }
}
