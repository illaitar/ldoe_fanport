// PORTED_CLASS: Assets.Core.Models.Effects.Sources.SyncBuffState
namespace Assets.Core.Models.Effects.Sources
{
    internal sealed class SyncBuffState
    {
        // PORTED_RVA: 0x5de3704
        public string PerkId { get; }

        // PORTED_RVA: 0x5de370c
        public int Level { get; }

        // PORTED_RVA: 0x5de3714
        public long EndMs { get; }

        // PORTED_RVA: 0x5de371c
        public double TotalSeconds { get; }

        // PORTED_RVA: 0x5de3724
        public ActivePerkView View { get; }

        // PORTED_RVA: 0x5de372c
        public SyncBuffState(string perkId, int level, long endMs, double totalSeconds, ActivePerkView view)
        {
            PerkId = perkId;
            Level = level;
            EndMs = endMs;
            TotalSeconds = totalSeconds;
            View = view;
        }
    }
}
