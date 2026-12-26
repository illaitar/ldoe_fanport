// PORTED_CLASS: Client.Auth.KefirId.KefirIdNickname
namespace Client.Auth.KefirId
{
    public static class KefirIdNickname
    {
        public const int MaxLength = 32;

        // PORTED_RVA: 0x5391164
        public static string Clamp(string nickname)
        {
            if (string.IsNullOrEmpty(nickname) || nickname.Length <= MaxLength)
                return nickname;
            int length = char.IsHighSurrogate(nickname[MaxLength - 1]) ? MaxLength - 1 : MaxLength;
            return nickname.Substring(0, length);
        }
    }
}
