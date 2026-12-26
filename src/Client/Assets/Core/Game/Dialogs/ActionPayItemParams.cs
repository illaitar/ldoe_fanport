// PORTED_CLASS: Assets.Core.Game.Dialogs.ActionPayItemParams
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs
{
    public struct ActionPayItemParams
    {
        // PORTED_RVA: 0x4d1b694
        public string Id { get; }
        // PORTED_RVA: 0x4d1b69c
        public string SpriteId { get; }
        // PORTED_RVA: 0x4d1b6a4
        public string Name { get; }
        // PORTED_RVA: 0x4d1b6ac
        public string Description { get; }
        // PORTED_RVA: 0x4d1b6b4
        public int PriceAmount { get; }
        // PORTED_RVA: 0x4d1b6bc
        public int CurrentAmount { get; }

        // PORTED_RVA: 0x4d1b6c4
        public ActionPayItemParams(string id, string spriteId, string name, string description, int priceAmount, int currentAmount)
        {
            Id = id;
            SpriteId = spriteId;
            Name = name;
            Description = description;
            PriceAmount = priceAmount;
            CurrentAmount = currentAmount;
        }
    }
}
