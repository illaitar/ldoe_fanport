// PORTED_CLASS: Models.Rewards.AddMarkReward
using Framework.Legacy.Core.DescriptionReader;
using Models.Model.HybridStorageModel;
using Models.Model.Marks;
using Models.RewardResult;

namespace Models.Rewards
{
    public class AddMarkReward : SyncReward
    {
        private readonly string _markId;

        // PORTED_RVA: 0x8ad8e24
        public AddMarkReward(IDescriptionReader reader)
            : base(reader)
        {
            _markId = reader.TryGetNode("mark").AsString();
        }

        // PORTED_RVA: 0x8aed1c4
        public override IRewardResult Award(IEntityContext context)
        {
            (_, Marks marks) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<Marks>("marks");
            marks.AddMark(_markId);
            return EmptyRewardResult.Successul;
        }
    }
}
