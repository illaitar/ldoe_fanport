// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CreateDragBoxObjectReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public sealed class CreateDragBoxObjectReward : CreateLocationObjectReward
    {
        private readonly string _dragBoxObject;

        // PORTED_RVA: 0x46e0288
        public CreateDragBoxObjectReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _dragBoxObject = descrNode.GetString("drag_box", "");
        }

        // PORTED_RVA: 0x46e0520
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = (LocationModel)entity;
            string pointOfInterestId = RelativeToPointOfInterestId.GetLabel(location, arguments);
            Vector3 position = GetLocationObjectPosition(location, arguments, pointOfInterestId);
            float rotation = location.AdjustRotationRelativeToPointOfInterest(SetNode.GetVector3("rotation").y, pointOfInterestId);
            location.CreateDragBox(_dragBoxObject, position, new Vector3(0f, rotation, 0f));
            return new EmptyRewardResult(Type);
        }
    }
}
