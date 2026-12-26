// PORTED_CLASS: Assets.Core.Manager.DebugFluentAnalyticsSender
using System.Collections.Generic;
using System.Text;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Manager
{
    public sealed class DebugFluentAnalyticsSender : IFluentAnalyticsSender
    {
        private readonly IFluentAnalyticsSender _sender;
        private readonly FluentAnalyticsJsonFormatter _formatter = new FluentAnalyticsJsonFormatter();
        private byte[] _bytes = new byte[800];

        // PORTED_RVA: 0x57709d0
        public DebugFluentAnalyticsSender(IFluentAnalyticsSender sender)
        {
            _sender = sender;
        }

        // PORTED_RVA: 0x5786148
        public IAwaiter<IEither<string, Unit>> Send(Dictionary<string, object> data, bool logsEnabled = true)
        {
            _formatter.GenerateJsonAsByteArray(data, ref _bytes);
            return Send(_bytes, logsEnabled);
        }

        // PORTED_RVA: 0x5786184
        public IAwaiter<IEither<string, Unit>> Send(byte[] data, bool logsEnabled = true)
        {
            if (logsEnabled)
            {
                Encoding.UTF8.GetString(data);
            }

            return _sender.Send(data, logsEnabled);
        }
    }
}
