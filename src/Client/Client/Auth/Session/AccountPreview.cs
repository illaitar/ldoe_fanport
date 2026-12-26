// PORTED_CLASS: Client.Auth.Session.AccountPreview
namespace Client.Auth.Session
{
    public sealed class AccountPreview
    {
        // PORTED_RVA: 0x536dfcc
        public string Uid { get; }

        // PORTED_RVA: 0x536dfd4
        public int Level { get; }

        // PORTED_RVA: 0x536dfdc
        public bool IsNewAccount { get; }

        // PORTED_RVA: 0x536dfe4
        public string ChapterNameTerm { get; }

        // PORTED_RVA: 0x536dfec
        public string SaveName { get; }

        // PORTED_RVA: 0x536dff4
        public AccountServerInfo ServerInfo { get; }

        // PORTED_RVA: 0x536894c
        public AccountPreview(
            string uid,
            int level,
            bool isNewAccount,
            string chapterNameTerm,
            string saveName,
            AccountServerInfo serverInfo)
        {
            Uid = uid;
            Level = level;
            IsNewAccount = isNewAccount;
            ChapterNameTerm = chapterNameTerm;
            SaveName = saveName;
            ServerInfo = serverInfo;
        }
    }
}
