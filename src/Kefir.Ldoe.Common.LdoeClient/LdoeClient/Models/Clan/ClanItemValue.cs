// PORTED_CLASS: LdoeClient.Models.Clan.ClanItemValue
namespace LdoeClient.Models.Clan
{
    public struct ClanItemValue
    {
        // PORTED_RVA: 0x89cb9f4
        public string Name { get; }

        // PORTED_RVA: 0x89cb9fc
        public string FilteredName { get; }

        // PORTED_RVA: 0x89cba04
        public string JoinType { get; }

        // PORTED_RVA: 0x89cb9b0
        public ClanItemValue(string name, string filteredName, string joinType)
        {
            Name = name;
            FilteredName = filteredName;
            JoinType = joinType;
        }

        // PORTED_RVA: 0x89cba0c
        public static bool operator ==(ClanItemValue clan1, ClanItemValue clan2)
        {
            return clan1.Equals(clan2);
        }

        // PORTED_RVA: 0x89cba88
        public static bool operator !=(ClanItemValue clan1, ClanItemValue clan2)
        {
            return !clan1.Equals(clan2);
        }

        // PORTED_RVA: 0x89cba3c
        private bool Equals(ClanItemValue another)
        {
            return Name == another.Name && JoinType == another.JoinType;
        }

        // PORTED_RVA: 0x89cbad0
        public override bool Equals(object another)
        {
            return another is ClanItemValue value && Equals(value);
        }

        // PORTED_RVA: 0x89cbb60
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }
}
