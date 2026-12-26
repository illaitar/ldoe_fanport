// PORTED_CLASS: Models.Requirements.MercenaryLevelRequirement
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.HybridStorageModel;
using Models.Model.Mercenaries;
using Models.Model.Mercenaries.Mercenary;
using Models.Resources;
using Models.Rewards;

namespace Models.Requirements
{
    public class MercenaryLevelRequirement : SyncRequirement
    {
        // PORTED_RVA: 0x8af857c
        public string MercenaryId { get; }

        // PORTED_RVA: 0x8af8584
        public int Level { get; }

        // PORTED_RVA: 0x8ad3e30
        public MercenaryLevelRequirement(IDescriptionReader reader)
            : base(reader)
        {
            MercenaryId = reader.GetNode("mercenary").AsString();
            Level = reader.GetNode("level").AsInt();
        }

        // PORTED_RVA: 0x8af858c
        public override bool Check(IEntityContext context)
        {
            (_, Mercenaries mercenaries) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<Mercenaries>("mercenaries");
            IEither<IValue, IMercenary> mercenary = mercenaries.GetMercenary(MercenaryId);
            if (mercenary.IsLeft)
            {
                return false;
            }
            ExperienceResource experienceResource = mercenary.AsRight.ExperienceResource;
            return experienceResource.GetLevelIndex(experienceResource.Amount) >= Level;
        }
    }
}
