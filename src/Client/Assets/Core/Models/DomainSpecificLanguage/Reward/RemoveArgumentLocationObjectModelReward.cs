// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RemoveArgumentLocationObjectModelReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RemoveArgumentLocationObjectModelReward : Reward
    {
        // PORTED_RVA: 0x471196c
        public RemoveArgumentLocationObjectModelReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4711970
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (arguments != null && arguments.ContainsKey("location") && arguments.ContainsKey("location_object"))
            {
                LocationModel location = (LocationModel)arguments.GetObject("location");
                LocationObjectModel locationObject = (LocationObjectModel)arguments.GetObject("location_object");
                string index = location.LocationObjects.GetIndex(locationObject);
                location.LocationObjects.RemoveItem(index);
            }

            return EmptyRewardResult.Instance;
        }
    }
}
