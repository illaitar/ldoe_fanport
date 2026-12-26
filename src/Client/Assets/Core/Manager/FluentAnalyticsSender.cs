// PORTED_CLASS: Assets.Core.Manager.FluentAnalyticsSender
using System.Buffers;
using System.Collections.Generic;
using Assets.Core.Manager.Requests;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Manager
{
    public sealed class FluentAnalyticsSender : IFluentAnalyticsSender
    {
        private readonly GameManager _manager;
        private readonly string _fluentEndpoint;
        private readonly Dictionary<string, string> _headers = new Dictionary<string, string>
        {
            { "Content-Type", "application/json" }
        };
        private readonly FluentAnalyticsJsonFormatter _formatter = new FluentAnalyticsJsonFormatter();
        private readonly ArrayPool<byte> _arrayPool = ArrayPool<byte>.Create();
        private byte[] _bytes = new byte[800];

        // PORTED_RVA: 0x577073c
        public FluentAnalyticsSender(GameManager manager, string fluentEndpoint)
        {
            _manager = manager;
            _fluentEndpoint = fluentEndpoint;
        }

        // PORTED_RVA: 0x57868bc
        public IAwaiter<IEither<string, Unit>> Send(Dictionary<string, object> data, bool logsEnabled = true)
        {
            _formatter.GenerateJsonAsByteArray(data, ref _bytes);
            return Send(_bytes, logsEnabled);
        }

        // PORTED_RVA: 0x57868f8
        // PORTED_RVA: 0x57869f0
        // PORTED_RVA: 0x5786f28
        public async IAwaiter<IEither<string, Unit>> Send(byte[] data, bool logsEnabled = true)
        {
            byte[] buffer = _arrayPool.Rent(data.Length);
            data.CopyTo(buffer, 0);
            Request request = await _manager.RequestManager.SendRawPostRequestAsync(
                2f,
                _fluentEndpoint,
                string.Empty,
                buffer,
                _headers,
                null,
                null,
                true);
            _arrayPool.Return(buffer);
            string error = request.GetError();
            if (!string.IsNullOrEmpty(error))
            {
                return new Left<string, Unit>(error);
            }

            return new Right<string, Unit>(Unit.unit);
        }
    }
}
