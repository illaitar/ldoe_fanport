// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerBranch

namespace LocalPackages.Producer.Runtime
{
    public readonly struct ProducerBranch
    {
        private readonly bool[] _reachable;

        // PORTED_RVA: 0x5d864d4
        internal bool IsEmpty => _reachable == null;

        // PORTED_RVA: 0x5d864cc
        internal ProducerBranch(bool[] reachable)
        {
            _reachable = reachable;
        }

        // PORTED_RVA: 0x5d864e4
        internal bool Contains(int nodeIndex)
        {
            if (nodeIndex < 0 || _reachable == null || nodeIndex >= _reachable.Length)
                return false;

            return _reachable[nodeIndex];
        }
    }
}
