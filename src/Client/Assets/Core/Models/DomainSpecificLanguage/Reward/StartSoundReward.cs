// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.StartSoundReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Point3D;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class StartSoundReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        // PORTED_RVA: 0x472fc80
        public string Sound { get; }

        // PORTED_RVA: 0x472fc88
        public bool IsLocationSound { get; }

        // PORTED_RVA: 0x472fc90
        public IPoint3D Point { get; }

        // PORTED_RVA: 0x472fc98
        public StartSoundReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Sound = descrNode.GetString("sound", string.Empty);
            IsLocationSound = descrNode.GetBool("is_location_sound", false);
            Point = BuildTypedDescription<IPoint3D>(descrNode.TryGetNode("point"));
        }

        // PORTED_RVA: 0x472fdc0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (IsLocationSound)
            {
                Vector3 point = Point.Generate(entity, arguments);
                entity.Context.ModelView.SoundModelView.StartSoundAtPoint(Sound, point);
            }
            else
            {
                entity.Context.ModelView.SoundModelView.StartSound(Sound);
            }

            return EmptyRewardResult.Instance;
        }
    }
}
