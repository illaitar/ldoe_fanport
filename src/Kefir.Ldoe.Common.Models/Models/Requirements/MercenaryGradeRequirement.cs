// PORTED_CLASS: Models.Requirements.MercenaryGradeRequirement
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.HybridStorageModel;
using Models.Model.Mercenaries;
using Models.Model.Mercenaries.Mercenary;
using Models.Rewards;

namespace Models.Requirements
{
    public class MercenaryGradeRequirement : SyncRequirement
    {
        // PORTED_RVA: 0x8af8250
        public string MercenaryId { get; }

        // PORTED_RVA: 0x8af8258
        public int Grade { get; }

        // PORTED_RVA: 0x8ad3bac
        public MercenaryGradeRequirement(IDescriptionReader reader)
            : base(reader)
        {
            MercenaryId = reader.GetNode("mercenary").AsString();
            Grade = reader.GetNode("grade").AsInt();
        }

        // PORTED_RVA: 0x8af8260
        public override bool Check(IEntityContext context)
        {
            (_, Mercenaries mercenaries) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<Mercenaries>("mercenaries");
            IEither<IValue, IMercenary> mercenary = mercenaries.GetMercenary(MercenaryId);
            if (mercenary.IsLeft)
            {
                return false;
            }
            return mercenary.AsRight.Grade.Value >= Grade;
        }
    }
}
