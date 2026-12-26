// PORTED_CLASS: Assets.Core.Game.Battle.Location.LocationPointOfInterestReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location
{
    public class LocationPointOfInterestReward : Reward
    {
        private readonly string _name;
        private readonly Vector3 _position;

        // PORTED_RVA: 0x4abc780
        public LocationPointOfInterestReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _name = descrNode.GetString("name");
            List<float> floatList = descrNode.GetFloatList("position");
            _position = new Vector3(floatList[0], floatList[1], floatList[2]);
        }

        // PORTED_RVA: 0x4abc8a4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = default)
        {
            ((LocationModel)entity).AddPointOfInterest(_name, _position);
            return new EmptyRewardResult(Type);
        }
    }
}
