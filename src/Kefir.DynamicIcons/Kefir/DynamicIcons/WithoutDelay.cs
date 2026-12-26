// PORTED_CLASS: Kefir.DynamicIcons.WithoutDelay
using System.Threading;
using System.Threading.Tasks;

namespace Kefir.DynamicIcons
{
    internal class WithoutDelay : IRenderingDelayBehavior
    {
        // PORTED_RVA: 0x88adae0
        public WithoutDelay()
        {
        }

        // PORTED_RVA: 0x88ada58
        public Task Delay(CancellationToken token)
        {
            return Task.CompletedTask;
        }
    }
}
