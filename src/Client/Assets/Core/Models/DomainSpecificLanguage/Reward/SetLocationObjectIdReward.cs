// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetLocationObjectIdReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetLocationObjectIdReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        protected readonly string _locationObjectId;

        // PORTED_RVA: 0x4725fc4
        public SetLocationObjectIdReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _locationObjectId = descrNode.GetString("location_object_id", string.Empty);
        }

        // PORTED_RVA: 0x4726054
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            ((LocationObjectModel)entity).SetLocationObjectId(_locationObjectId);
            return EmptyRewardResult.Instance;
        }
    }
}
