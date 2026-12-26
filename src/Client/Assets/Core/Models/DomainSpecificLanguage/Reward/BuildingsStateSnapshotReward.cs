// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.BuildingsStateSnapshotReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class BuildingsStateSnapshotReward : Reward
    {
        private readonly bool _isRestore;

        // PORTED_RVA: 0x46d7f08
        public BuildingsStateSnapshotReward(IDictionary<string, object> descrNode, bool isRestore)
            : base(descrNode)
        {
            _isRestore = isRestore;
        }

        // PORTED_RVA: 0x46d7f30
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = ResolveLocation(entity, arguments);
            if (location != null && location.BuilderModel != null)
            {
                if (_isRestore)
                {
                    location.BuilderModel.RestoreFromDamageSnapshot();
                }
                else
                {
                    location.BuilderModel.TakeDamageSnapshot();
                }
            }
            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x46d8068
        private static LocationModel ResolveLocation(IEntity entity, IArguments arguments)
        {
            if (entity is LocationModel location)
            {
                return location;
            }
            LocationModel argLocation = arguments?.GetEntity("location") as LocationModel;
            if (argLocation != null)
            {
                return argLocation;
            }
            if (entity == null)
            {
                return null;
            }
            return entity.Context?.Location;
        }
    }
}
