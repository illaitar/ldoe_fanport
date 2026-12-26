// PORTED_CLASS: Models.Rewards.GradeUpMercenaryReward
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.HybridStorageModel;
using Models.Model.Mercenaries;
using Models.Model.Mercenaries.Mercenary;
using Models.RewardResult;

namespace Models.Rewards
{
    public class GradeUpMercenaryReward : SyncReward
    {
        // PORTED_RVA: 0x8aeedfc
        public string MercenaryId { get; }

        // PORTED_RVA: 0x8ad732c
        public GradeUpMercenaryReward(IDescriptionReader reader)
            : base(reader)
        {
            MercenaryId = reader.TryGetNode("mercenary").AsString();
        }

        // PORTED_RVA: 0x8aeee04
        public override IRewardResult Award(IEntityContext context)
        {
            (_, Mercenaries mercenaries) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<Mercenaries>("mercenaries");
            IEither<IValue, IMercenary> mercenary = mercenaries.GetMercenary(MercenaryId);
            if (!mercenary.IsLeft)
            {
                IMercenary target = mercenary.AsRight;
                if (target.CheckForGrade(context.Entity).Item1)
                {
                    target.GradeUp(context.Entity);
                    return EmptyRewardResult.Successul;
                }
            }
            return EmptyRewardResult.Unsuccessful;
        }
    }
}
