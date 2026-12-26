// PORTED_CLASS: Framework.Legacy.Http.Protocol.IHttpProtocol
// PORTED_CLASS: Framework.Legacy.Http.Protocol.HttpProtocol
using System;
using System.Collections.Generic;
using System.Globalization;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Decoder;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Http.Transport;

namespace Framework.Legacy.Http.Protocol
{
    public interface IHttpProtocol
    {
        IAwaiter<IEither<string, (string, string)>> Generate();
        IAwaiter<IEither<string, (string, int, string)>> Channel(string uid, string authorizationInfo);
    }

    public class HttpProtocol : IHttpProtocol
    {
        private readonly IEnumerable<KeyValuePair<string, string>> _generate = new Dictionary<string, string>
        {
            { "method", "generate" },
        };
        private readonly IHttpTransport _transport;
        private readonly IDecoder _decoder;

        // PORTED_RVA: 0x88fd8f4
        public HttpProtocol(IHttpTransport transport, IDecoder decoder)
        {
            _transport = transport;
            _decoder = decoder;
        }

        // PORTED_RVA: 0x88fda04
        public IAwaiter<IEither<string, (string, string)>> Generate()
        {
            return Send(_generate, ParseGenerate);
        }

        // PORTED_RVA: 0x88fdaa4
        private IEither<string, (string, string)> ParseGenerate(IValue value)
        {
            if (value.TryGetValue("uid", out IValue uidValue) && value.TryGetValue("token", out IValue tokenValue))
            {
                string uid = uidValue.AsString(null);
                string token = tokenValue.AsString(null);
                if (uid != null && token != null)
                {
                    return new Right<string, (string, string)>((uid, token));
                }
            }
            return new Left<string, (string, string)>("invalid_format");
        }

        // PORTED_RVA: 0x88fdd9c
        public IAwaiter<IEither<string, (string, int, string)>> Channel(string uid, string authorizationInfo)
        {
            Dictionary<string, string> arguments = new Dictionary<string, string>
            {
                { "method", "channel" },
                { "uid", uid },
                { "token", authorizationInfo },
            };
            return Send(arguments, ParseChannel);
        }

        // PORTED_RVA: 0x88fdf3c
        private IEither<string, (string, int, string)> ParseChannel(IValue value)
        {
            if (value.TryGetValue("host", out IValue hostValue)
                && value.TryGetValue("port", out IValue portValue)
                && value.TryGetValue("token", out IValue tokenValue))
            {
                string host = hostValue.AsString(null);
                int port = portValue.AsInt(-1);
                string token = tokenValue.AsString(null);
                if (host != null && port != -1 && token != null)
                {
                    return new Right<string, (string, int, string)>((host, port, token));
                }
            }
            return new Left<string, (string, int, string)>("invalid_format");
        }

        // PORTED_RVA: 0x66dd69c
        // PORTED_RVA: 0x83832c0
        // PORTED_RVA: 0x83839b0
        private async IAwaiter<IEither<string, T>> Send<T>(IEnumerable<KeyValuePair<string, string>> arguments, Func<IValue, IEither<string, T>> parser)
        {
            IEither<string, (int, byte[])> response = await _transport.Send(arguments);
            if (!response.IsRight)
            {
                return new Left<string, T>(response.AsLeft);
            }
            (int code, byte[] data) = response.AsRight;
            if (code == 200)
            {
                return ReceiveOk(data, parser);
            }
            if (code == 400)
            {
                return ReceiveBadRequest<T>(data);
            }
            return new Left<string, T>(code.ToString(CultureInfo.InvariantCulture));
        }

        // PORTED_RVA: 0x66dd2c4
        private IEither<string, T> ReceiveOk<T>(byte[] data, Func<IValue, IEither<string, T>> parser)
        {
            if (!_decoder.TryDecode(data, out IValue value))
            {
                return new Left<string, T>("invalid_format");
            }
            return parser(value);
        }

        // PORTED_RVA: 0x66dcc30
        private IEither<string, T> ReceiveBadRequest<T>(byte[] data)
        {
            if (!_decoder.TryDecode(data, out IValue value))
            {
                return new Left<string, T>("invalid_format");
            }
            return new Left<string, T>(value.TryGetNode("error").AsString("invalid_format"));
        }
    }
}
