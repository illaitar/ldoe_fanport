// PORTED_CLASS: AuthContract.LegacyPair
// PORTED_CLASS: AuthContract.MockToken
using System;
using System.Text;

namespace AuthContract
{
    // PORTED_RVA: 0x8920c00
    // PORTED_RVA: 0x8920c30
    // PORTED_RVA: 0x8920c38
    // PORTED_RVA: 0x8920c40
    // PORTED_RVA: 0x8920ca0
    // PORTED_RVA: 0x8920d00
    // PORTED_RVA: 0x8920d60
    // PORTED_RVA: 0x8920dc0
    // PORTED_RVA: 0x8920e20
    // PORTED_RVA: 0x8920e80
    // PORTED_RVA: 0x8920ee0
    // PORTED_RVA: 0x8920f10
    public record LegacyPair(string Uid, string Auth);

    public static class MockToken
    {
        // PORTED_RVA: 0x8920f34
        public static string Encode(LegacyPair pair)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(pair.Uid + ":" + pair.Auth);
            string b64 = Convert.ToBase64String(bytes)
                .Replace('+', '-')
                .Replace('/', '_')
                .TrimEnd('=');
            return "mock." + b64;
        }

        // PORTED_RVA: 0x8921048
        public static bool TryDecode(string token, out LegacyPair pair)
        {
            pair = null;
            if (token == null || !token.StartsWith("mock.", StringComparison.Ordinal))
                return false;

            try
            {
                string payload = token.Substring("mock.".Length)
                    .Replace('-', '+')
                    .Replace('_', '/');
                int mod = payload.Length % 4;
                if (mod != 0)
                    payload = payload.PadRight(payload.Length + (4 - mod), '=');

                string decoded = Encoding.UTF8.GetString(Convert.FromBase64String(payload));
                int sep = decoded.IndexOf(':');
                if (sep < 1 || sep == decoded.Length - 1)
                    return false;

                pair = new LegacyPair(decoded.Substring(0, sep), decoded.Substring(sep + 1));
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
