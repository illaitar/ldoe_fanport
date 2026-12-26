// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.LocationDeadAvatarReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class LocationDeadAvatarReward : Reward
    {
        private readonly string _avatar;
        private readonly string _xArgument;
        private readonly string _yArgument;
        private readonly string _zArgument;

        // PORTED_RVA: 0x4701808
        public LocationDeadAvatarReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _avatar = descrNode.GetString("avatar", string.Empty);
            _xArgument = descrNode.GetString("x_argument", string.Empty);
            _yArgument = descrNode.GetString("y_argument", string.Empty);
            _zArgument = descrNode.GetString("z_argument", string.Empty);
        }

        // PORTED_RVA: 0x470194c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            float x = (float)arguments.GetDouble(_xArgument);
            float y = (float)arguments.GetDouble(_yArgument);
            float z = (float)arguments.GetDouble(_zArgument);
            Characters.Characters characters = entity.Get<Characters.Characters>("characters");
            characters.CreateDeadAvatar(_avatar, new Vector3(x, y, z), entity, arguments.GetEntity("player"));
            return new EmptyRewardResult(Type);
        }
    }
}
