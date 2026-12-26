// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RemoveLyingObjectReward
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RemoveLyingObjectReward : Reward
    {
        private readonly string _objectId;
        private readonly bool _clearAll;

        // PORTED_RVA: 0x4714460
        public RemoveLyingObjectReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _objectId = descrNode.GetString("object_id", "");
            _clearAll = descrNode.GetBool("clear_all", false);
        }

        // PORTED_RVA: 0x4714528
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = (LocationModel)entity;
            foreach (LocationObjectModel model in location.LocationObjects.Where(model => model.Id == _objectId).ToList())
            {
                string index = location.LocationObjects.GetIndex(model);
                if (!string.IsNullOrEmpty(index))
                {
                    location.LocationObjects.RemoveItem(index);
                    if (!_clearAll)
                    {
                        return new EmptyRewardResult(Type);
                    }
                }
            }

            return new EmptyRewardResult(Type);
        }
    }
}
