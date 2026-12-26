// PORTED_CLASS: Assets.Core.Any.SimpleCancellationToken

namespace Assets.Core.Any
{
    public class SimpleCancellationToken
    {
        // PORTED_RVA: 0x532b1bc
        public bool IsCancelled { get; private set; }

        // PORTED_RVA: 0x532b1cc
        public void Cancel()
        {
            IsCancelled = true;
        }

        // PORTED_RVA: 0x532b1d8
        public SimpleCancellationToken()
        {
        }
    }
}
