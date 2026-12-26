// PORTED_CLASS: Assets.Core.Manager.AttemptsFluentAnalyticsSender
using System.Collections.Generic;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Manager
{
    public sealed class AttemptsFluentAnalyticsSender : IFluentAnalyticsSender
    {
        private readonly IFluentAnalyticsSender _sender;
        private readonly int _maxAttempts;
        private readonly FluentAnalyticsJsonFormatter _formatter = new FluentAnalyticsJsonFormatter();
        private byte[] _bytes = new byte[800];

        // PORTED_RVA: 0x5770908
        public AttemptsFluentAnalyticsSender(IFluentAnalyticsSender sender, int maxAttempts)
        {
            _sender = sender;
            _maxAttempts = maxAttempts;
        }

        // PORTED_RVA: 0x5785a78
        public IAwaiter<IEither<string, Unit>> Send(Dictionary<string, object> data, bool logsEnabled = true)
        {
            _formatter.GenerateJsonAsByteArray(data, ref _bytes);
            return Send(_bytes);
        }

        // PORTED_RVA: 0x5785af8
        // PORTED_RVA: 0x5785bec
        // PORTED_RVA: 0x57860f0
        public async IAwaiter<IEither<string, Unit>> Send(byte[] data, bool logsEnabled = true)
        {
            int attemptsCount = 0;
            while (attemptsCount < _maxAttempts)
            {
                IEither<string, Unit> result = await _sender.Send(data, false);
                if (result.IsRight)
                {
                    return result;
                }

                attemptsCount++;
            }

            return new Left<string, Unit>("MaxAttemptsExceeded");
        }
    }
}
