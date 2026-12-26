// PORTED_CLASS: Kefir.DynamicIcons.YieldDelay
using System.Threading;
using System.Threading.Tasks;

namespace Kefir.DynamicIcons
{
    internal class YieldDelay : IRenderingDelayBehavior
    {
        // PORTED_RVA: 0x88adbac
        public YieldDelay()
        {
        }

        // PORTED_RVA: 0x88adae8
        // PORTED_RVA: 0x88adbb4
        // PORTED_RVA: 0x88addf4
        public async Task Delay(CancellationToken token)
        {
            await Task.Yield();
        }
    }
}
