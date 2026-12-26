// PORTED_CLASS: Kefir.DynamicIcons.TimeDelay
using System.Threading;
using System.Threading.Tasks;

namespace Kefir.DynamicIcons
{
    internal class TimeDelay : IRenderingDelayBehavior
    {
        private readonly int _delay;

        // PORTED_RVA: 0x88ad9c4
        public TimeDelay(int delay)
        {
            _delay = delay;
        }

        // PORTED_RVA: 0x88ad9ec
        public Task Delay(CancellationToken token)
        {
            return Task.Delay(_delay, token);
        }
    }
}
