// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.PetWorkbenchDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench
{
    public class PetWorkbenchDescription : WorkbenchDescription
    {
        public string ChildPetStackTag { get; }
        public IAmount ChildGenderAmount { get; }
        public IAmount ConsumptionAmount { get; }
        public IAmount GrowthPointsSpeedAmount { get; }
        public IReward TrackAddChildPetReward { get; }
        public IReward AddPetReward { get; }
        public IReward TrackAddPetReward { get; }
        public IAmount UpgradeRankAmount { get; }
        public IReward UpgradeReward { get; }
        public IReward TrackUpgradeReward { get; }
        public string SkipUpgradePriceId { get; }
        public float AdsTimerSkip { get; }
        public IReward CouplingReward { get; }
        public IAmount CouplingMaxRankAmount { get; }
        public IReward TrackCouplingReward { get; }
        public IReward FeedReward { get; }
        public IReward TrackRemoveReward { get; }

        // PORTED_RVA: 0x5e996f4
        public PetWorkbenchDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ChildPetStackTag = descrNode.GetString("child_pet_stack_tag");
            ChildGenderAmount = BuildTypedDescription<IAmount>(descrNode.TryGetNode("child_gender_amount"));
            ConsumptionAmount = BuildTypedDescription<IAmount>(descrNode.TryGetNode("consumption_amount"));
            GrowthPointsSpeedAmount = BuildTypedDescription<IAmount>(descrNode.TryGetNode("growth_points_speed_amount"));
            TrackAddChildPetReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("track_add_child_pet_reward"));
            AddPetReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("add_pet_reward"));
            TrackAddPetReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("track_add_pet_reward"));
            UpgradeRankAmount = BuildTypedDescription<IAmount>(descrNode.TryGetNode("upgrade_rank_amount"));
            UpgradeReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("upgrade_reward"));
            TrackUpgradeReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("track_upgrade_reward"));
            SkipUpgradePriceId = descrNode.GetString("skip_upgrade_price");
            AdsTimerSkip = descrNode.GetFloat("ads_timer_skip", 1f);
            CouplingReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("coupling_reward"));
            CouplingMaxRankAmount = BuildTypedDescription<IAmount>(descrNode.TryGetNode("coupling_max_rank_amount"));
            TrackCouplingReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("track_coupling_reward"));
            FeedReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("feed_reward"));
            TrackRemoveReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("track_remove_reward"));
        }
    }
}
