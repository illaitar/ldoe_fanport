// PORTED_CLASS: Client.Auth.KefirId.Browser.KefirIdSignInState
using System;
using System.Text;
using Utils;

namespace Client.Auth.KefirId.Browser
{
    public sealed class KefirIdSignInState
    {
        private const int StateSize = 12;
        private const string UsedStateKey = "kefir_id_used_sign_in_state";

        private readonly string _deviceId;
        private readonly byte[] _versionKey;
        private readonly Func<long> _utcNowSeconds;

        // PORTED_RVA: 0x53c0fd8
        // PORTED_RVA: 0x53c15f8
        // PORTED_RVA: 0x53c1660
        // PORTED_RVA: 0x53c1668
        public KefirIdSignInState(string deviceId, string clientVersion, Func<long> utcNowSeconds = null)
        {
            _deviceId = deviceId ?? string.Empty;
            _versionKey = Encoding.UTF8.GetBytes(clientVersion ?? string.Empty);
            _utcNowSeconds = utcNowSeconds ?? (() => DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        }

        // PORTED_RVA: 0x53bed6c
        public string Issue()
        {
            byte[] bytes = new byte[StateSize];
            WriteInt(bytes, 0, DeviceHash());
            WriteLong(bytes, 4, _utcNowSeconds());
            Xor(bytes);
            return ToBase64Url(bytes);
        }

        // PORTED_RVA: 0x53bf9bc
        public SignInStateVerdict Validate(string state, TimeSpan lifetime)
        {
            if (!TryFromBase64Url(state, out byte[] bytes))
                return SignInStateVerdict.Malformed;

            Xor(bytes);
            int hash = ReadInt(bytes, 0);
            long issuedAt = ReadLong(bytes, 4);
            if (hash != DeviceHash())
                return SignInStateVerdict.ForeignDevice;

            long now = _utcNowSeconds();
            if ((double)(now - issuedAt) > lifetime.TotalSeconds)
                return SignInStateVerdict.Expired;

            if (state == LdoePlayerPrefs.GetString(UsedStateKey, ""))
                return SignInStateVerdict.AlreadyUsed;

            return SignInStateVerdict.Valid;
        }

        // PORTED_RVA: 0x53bfb48
        public static void MarkUsed(string state)
        {
            LdoePlayerPrefs.SetString(UsedStateKey, state);
            LdoePlayerPrefs.Save();
        }

        // PORTED_RVA: 0x53c1150
        private int DeviceHash() => Fnv1A(_deviceId);

        // PORTED_RVA: 0x53c1200
        private void Xor(byte[] bytes)
        {
            if (_versionKey.Length == 0)
                return;
            for (int i = 0; i < bytes.Length; i++)
                bytes[i] ^= _versionKey[i % _versionKey.Length];
        }

        // PORTED_RVA: 0x53c1574
        private static int Fnv1A(string value)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(value);
            uint hash = 2166136261u;
            for (int i = 0; i < bytes.Length; i++)
                hash = (hash ^ bytes[i]) * 16777619u;
            return (int)hash;
        }

        // PORTED_RVA: 0x53c1284
        private static string ToBase64Url(byte[] bytes)
        {
            return Convert.ToBase64String(bytes)
                .Replace('+', '-')
                .Replace('/', '_')
                .TrimEnd('=');
        }

        // PORTED_RVA: 0x53c1318
        private static bool TryFromBase64Url(string state, out byte[] bytes)
        {
            bytes = null;
            if (string.IsNullOrEmpty(state))
                return false;

            string b64 = state.Replace('-', '+').Replace('_', '/');
            int mod = b64.Length % 4;
            if (mod == 1)
                return false;
            if (mod > 1)
                b64 += new string('=', 4 - mod);

            try
            {
                bytes = Convert.FromBase64String(b64);
                return bytes.Length == StateSize;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        // PORTED_RVA: 0x53c1158
        private static void WriteInt(byte[] bytes, int offset, int value)
        {
            for (int i = 0; i < 4; i++)
                bytes[offset + i] = (byte)(value >> (i * 8));
        }

        // PORTED_RVA: 0x53c11ac
        private static void WriteLong(byte[] bytes, int offset, long value)
        {
            for (int i = 0; i < 8; i++)
                bytes[offset + i] = (byte)(value >> (i * 8));
        }

        // PORTED_RVA: 0x53c14c4
        private static int ReadInt(byte[] bytes, int offset)
        {
            int result = 0;
            for (int i = 0; i < 4; i++)
                result |= bytes[offset + i] << (i * 8);
            return result;
        }

        // PORTED_RVA: 0x53c151c
        private static long ReadLong(byte[] bytes, int offset)
        {
            long result = 0;
            for (int i = 0; i < 8; i++)
                result |= (long)bytes[offset + i] << (i * 8);
            return result;
        }
    }
}
