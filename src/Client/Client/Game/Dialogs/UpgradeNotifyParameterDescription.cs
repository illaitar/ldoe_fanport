// PORTED_CLASS: Client.Game.Dialogs.UpgradeNotifyParameterDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Client.Game.Dialogs
{
    public readonly struct UpgradeNotifyParameterDescription
    {
        // PORTED_RVA: 0x511e33c
        public string IconId { get; }

        // PORTED_RVA: 0x511e344
        public string Term { get; }

        // PORTED_RVA: 0x511e34c
        public string FirstAmount { get; }

        // PORTED_RVA: 0x511e354
        public string SecondAmount { get; }

        // PORTED_RVA: 0x511e35c
        public UpgradeNotifyParameterDescription(string iconId, string term, string firstAmount, string secondAmount)
        {
            IconId = iconId;
            Term = term;
            FirstAmount = firstAmount;
            SecondAmount = secondAmount;
        }
    }
}
