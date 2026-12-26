// PORTED_CLASS: Kefir.DynamicIcons.IRenderingDelayBehavior
using System.Threading;
using System.Threading.Tasks;

namespace Kefir.DynamicIcons
{
    internal interface IRenderingDelayBehavior
    {
        Task Delay(CancellationToken token);
    }
}
