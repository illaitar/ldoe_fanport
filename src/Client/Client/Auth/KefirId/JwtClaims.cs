// PORTED_CLASS: Client.Auth.KefirId.JwtClaims
using System;
using System.Text;
using System.Text.Json;

namespace Client.Auth.KefirId
{
    public static class JwtClaims
    {
        // PORTED_RVA: 0x538f348
        public static bool TryGetSubject(string jwt, out string subject)
        {
            subject = null;
            if (!TryReadPayload(jwt, out byte[] payload))
                return false;

            try
            {
                using (JsonDocument doc = JsonDocument.Parse(payload))
                {
                    JsonElement root = doc.RootElement;
                    if (root.ValueKind != JsonValueKind.Object)
                        return false;
                    if (!root.TryGetProperty("sub", out JsonElement sub))
                        return false;
                    if (sub.ValueKind != JsonValueKind.String)
                        return false;
                    subject = sub.GetString();
                    return !string.IsNullOrEmpty(subject);
                }
            }
            catch (JsonException)
            {
                return false;
            }
        }

        // PORTED_RVA: 0x538f7fc
        public static bool TryGetPayloadJson(string jwt, out string payloadJson)
        {
            payloadJson = null;
            if (!TryReadPayload(jwt, out byte[] payload))
                return false;
            payloadJson = Encoding.UTF8.GetString(payload);
            return true;
        }

        // PORTED_RVA: 0x538f63c
        private static bool TryReadPayload(string jwt, out byte[] payload)
        {
            payload = null;
            if (string.IsNullOrEmpty(jwt))
                return false;

            string[] parts = jwt.Split('.');
            if (parts.Length != 3)
                return false;

            string b64 = parts[1].Replace('-', '+').Replace('_', '/');
            int mod = b64.Length % 4;
            if (mod == 1)
                return false;
            if (mod > 1)
                b64 += new string('=', 4 - mod);

            try
            {
                payload = Convert.FromBase64String(b64);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
