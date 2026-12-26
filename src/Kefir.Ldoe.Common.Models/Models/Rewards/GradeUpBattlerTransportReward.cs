// PORTED_CLASS: Models.Rewards.GradeUpBattlerTransportReward
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.Battler.Transport.Data;
using Models.Model.HybridStorageModel;
using Models.Model.Mercenaries;
using Models.RewardResult;

namespace Models.Rewards
{
    public class GradeUpBattlerTransportReward : SyncReward
    {
        // PORTED_RVA: 0x8aee958
        public string TransportId { get; }

        // PORTED_RVA: 0x8ad8308
        public GradeUpBattlerTransportReward(IDescriptionReader reader)
            : base(reader)
        {
            TransportId = reader.TryGetNode("transport").AsString();
        }

        // PORTED_RVA: 0x8aee960
        public override IRewardResult Award(IEntityContext context)
        {
            (_, Mercenaries mercenaries) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<Mercenaries>("mercenaries");
            IEither<IValue, IBattlerTransport> transport = mercenaries.TransportCollection.Get(TransportId);
            if (transport.IsLeft)
            {
                return EmptyRewardResult.Unsuccessful;
            }
            return transport.AsRight.GradeUp(context.Entity).IsRight
                ? EmptyRewardResult.Successul
                : EmptyRewardResult.Unsuccessful;
        }
    }
}
