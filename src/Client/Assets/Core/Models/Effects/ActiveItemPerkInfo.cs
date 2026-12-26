// PORTED_CLASS: Assets.Core.Models.Effects.ActiveItemPerkInfo
using Assets.Core.Models.PlayerPerks;

namespace Assets.Core.Models.Effects
{
    public readonly struct ActiveItemPerkInfo
    {
        // PORTED_RVA: 0x5ddece4
        public string PerkId { get; }

        // PORTED_RVA: 0x5ddecec
        public int Grade { get; }

        // PORTED_RVA: 0x5ddecf4
        public double RemainingSeconds { get; }

        // PORTED_RVA: 0x5ddecfc
        public double TotalSeconds { get; }

        // PORTED_RVA: 0x5dded04
        public double EndTs { get; }

        // PORTED_RVA: 0x5dded0c
        public ItemPerkGroup? Group { get; }

        // PORTED_RVA: 0x5dded14
        public IActivePerkView View { get; }

        // PORTED_RVA: 0x5dded1c
        public bool IsPermanent { get; }

        // PORTED_RVA: 0x5dded24
        public ActiveItemPerkInfo(
            string perkId,
            int grade,
            double remainingSeconds,
            double totalSeconds,
            double endTs,
            ItemPerkGroup? group,
            IActivePerkView view = null,
            bool isPermanent = false)
        {
            PerkId = perkId;
            Grade = grade;
            RemainingSeconds = remainingSeconds;
            TotalSeconds = totalSeconds;
            EndTs = endTs;
            Group = group;
            View = view;
            IsPermanent = isPermanent;
        }
    }
}
