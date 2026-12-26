// PORTED_CLASS: Models.Requirements.HasMercenaryRequirement
using Framework.Legacy.Core.DescriptionReader;
using Models.Model.HybridStorageModel;
using Models.Model.Mercenaries;
using Models.Rewards;

namespace Models.Requirements
{
    public class HasMercenaryRequirement : SyncRequirement
    {
        // PORTED_RVA: 0x8af8030
        public string MercenaryId { get; }

        // PORTED_RVA: 0x8ad3a0c
        public HasMercenaryRequirement(IDescriptionReader reader)
            : base(reader)
        {
            MercenaryId = reader.GetNode("mercenary").AsString();
        }

        // PORTED_RVA: 0x8af8038
        public override bool Check(IEntityContext context)
        {
            (_, Mercenaries mercenaries) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<Mercenaries>("mercenaries");
            return mercenaries.GetMercenary(MercenaryId).IsRight;
        }
    }
}
