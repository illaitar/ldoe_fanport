// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.UnlockBuilderCellsReward
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class UnlockBuilderCellsReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private const string DefaultLocationId = "home";
        private readonly string _region;
        private readonly string _location;

        // PORTED_RVA: 0x4734118
        public UnlockBuilderCellsReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _region = descrNode.GetString("region", null);
            _location = descrNode.GetString("location", DefaultLocationId);
        }

        // PORTED_RVA: 0x47341e8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (!string.IsNullOrEmpty(_region))
            {
                if (GameManager.Instance.LocationsManager.GlobalMap.TryGetLocation(_location, out LocationModel location))
                {
                    location.BuilderModel.UnlockRegion(_region, location);
                }
            }

            return new EmptyRewardResult(Type);
        }
    }
}
