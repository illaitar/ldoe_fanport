// PORTED_CLASS: Models.Rewards.AddBuildingToStashReward
using System;
using Framework.Legacy.Core.DescriptionReader;
using Models.Model.HybridStorageModel;
using Models.Model.PrimitiveBuilder;
using Models.Model.PrimitiveBuilder.Descriptions;
using Models.RewardResult;

namespace Models.Rewards
{
    public class AddBuildingToStashReward : SyncReward
    {
        private readonly PrimitiveBuildingDescription _building;
        private readonly int _amount;

        // PORTED_RVA: 0x8ad872c
        public AddBuildingToStashReward(IDescriptionReader reader)
            : base(reader)
        {
            string buildingId = reader.TryGetNode("building").AsString();
            if (!PrimitiveBuildingDescription.Enum.TryFromId(buildingId, out _building))
            {
                throw new Exception("There is no '" + buildingId + "' building");
            }
            _amount = reader.TryGetNode("amount").AsInt();
            if (_amount == 0)
            {
                throw new Exception("Cant add 0 '" + buildingId + "' buildings");
            }
        }

        // PORTED_RVA: 0x8aec2bc
        public override IRewardResult Award(IEntityContext context)
        {
            (_, PrimitiveBuilderModel builder) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<PrimitiveBuilderModel>("primitive_builder");
            builder.AddBuildingToStash(_building, _amount);
            return EmptyRewardResult.Successul;
        }
    }
}
