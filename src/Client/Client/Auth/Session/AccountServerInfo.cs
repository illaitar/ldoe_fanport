// PORTED_CLASS: Client.Auth.Session.AccountServerInfo
using Framework.Legacy.Core.Value;

namespace Client.Auth.Session
{
    public sealed class AccountServerInfo
    {
        private const int FieldCount = 5;

        // PORTED_RVA: 0x536dffc
        public string TagName { get; }

        // PORTED_RVA: 0x536e004
        public long TagIndex { get; }

        // PORTED_RVA: 0x536e00c
        public long Coins { get; }

        // PORTED_RVA: 0x536e014
        public long AutoTokens { get; }

        // PORTED_RVA: 0x536e01c
        public string ClanName { get; }

        // PORTED_RVA: 0x536e024
        public AccountServerInfo(string tagName, long tagIndex, long coins, long autoTokens, string clanName)
        {
            TagName = tagName;
            TagIndex = tagIndex;
            Coins = coins;
            AutoTokens = autoTokens;
            ClanName = clanName;
        }

        // PORTED_RVA: 0x536abb0
        public static AccountServerInfo Parse(IValue value)
        {
            if (value == null || value.IsNull)
            {
                return null;
            }

            if (value.TryGetNode(FieldCount - 1).IsNull)
            {
                return null;
            }

            string tagName = value.TryGetNode(0).AsString(string.Empty);
            long tagIndex = value.TryGetNode(1).AsLong(0L);
            long coins = value.TryGetNode(2).AsLong(0L);
            long autoTokens = value.TryGetNode(3).AsLong(0L);
            string clanName = value.TryGetNode(4).AsString(string.Empty);
            return new AccountServerInfo(tagName, tagIndex, coins, autoTokens, clanName);
        }
    }
}
