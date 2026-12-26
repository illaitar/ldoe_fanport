// PORTED_CLASS: Assets.Core.Manager.EmptyFluentAnalyticsSender
using System.Collections.Generic;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Manager
{
    public sealed class EmptyFluentAnalyticsSender : IFluentAnalyticsSender
    {
        // PORTED_RVA: 0x578642c
        private static readonly IAwaiter<IEither<string, Unit>> Sent = CompletedAwaiter.Of<IEither<string, Unit>>(new Right<string, Unit>(Unit.unit));

        // PORTED_RVA: 0x578637c
        public IAwaiter<IEither<string, Unit>> Send(Dictionary<string, object> data, bool logsEnabled = true)
        {
            return Sent;
        }

        // PORTED_RVA: 0x57863d4
        public IAwaiter<IEither<string, Unit>> Send(byte[] data, bool logsEnabled = true)
        {
            return Sent;
        }

        // PORTED_RVA: 0x5770734
        public EmptyFluentAnalyticsSender()
        {
        }
    }
}
