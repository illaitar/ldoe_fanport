// PORTED_CLASS: Client.Auth.Session.SocketAuthCodec
using System;
using Framework.Legacy.Core.Decoder;
using Framework.Legacy.Core.Encoder;
using Framework.Legacy.Core.Value;

namespace Client.Auth.Session
{
    public static class SocketAuthCodec
    {
        // PORTED_RVA: 0x537dc30
        public static string Encode(IValue auth)
        {
            return Convert.ToBase64String(new EtfEncoder().Encode(auth));
        }

        // PORTED_RVA: 0x537dcd4
        public static IValue Decode(string base64)
        {
            if (!string.IsNullOrEmpty(base64) && new EtfDecoder().TryDecode(Convert.FromBase64String(base64), out IValue value))
                return value;
            return new NullValue();
        }
    }
}
