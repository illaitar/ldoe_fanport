// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetRotationClampReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetRotationClampReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly Vector3 _minRotation;
        private readonly Vector3 _maxRotation;

        // PORTED_RVA: 0x47275b0
        public SetRotationClampReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _minRotation = descrNode.GetVector3("min_rotation", default);
            _maxRotation = descrNode.GetVector3("max_rotation", default);
        }

        // PORTED_RVA: 0x4727668
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            RotationClamp rotationClamp = RotationClamp.Create(_minRotation, _maxRotation);
            ((CharacterModel)entity).SetRotationClamp(rotationClamp);
            return EmptyRewardResult.Instance;
        }
    }
}
