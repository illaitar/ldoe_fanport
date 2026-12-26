// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.PlaySfxReward
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Point3D;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class PlaySfxReward : Reward
    {
        // PORTED_RVA: 0x4708b30
        public string Sfx { get; }

        // PORTED_RVA: 0x4708b38
        public IPoint3D Point { get; }

        // PORTED_RVA: 0x4708b40
        public float Rotation { get; }

        // PORTED_RVA: 0x4708b48
        public PlaySfxReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Sfx = descrNode.GetString("sfx", "");
            Point = BuildTypedDescription<IPoint3D>(descrNode.TryGetNode("point"));
            Rotation = descrNode.GetFloat("rotation", 0f);
        }

        // PORTED_RVA: 0x4708c6c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (entity.Context.Location != null)
            {
                GameObject sfxObject = Object.Instantiate(entity.Context.LoadManager.GetLoader(LoaderType.Sfx).Get<GameObject>(Sfx));
                sfxObject.transform.position = Point.Generate(entity, arguments);
                if (!Mathf.Approximately(0f, Rotation))
                {
                    sfxObject.transform.rotation = Quaternion.Euler(0f, Rotation, 0f);
                }

                SfxInstanceController controller = sfxObject.GetComponent<SfxInstanceController>();
                controller.SetSelfDestruction(true);
                controller.Play(null);
            }

            return EmptyRewardResult.Instance;
        }
    }
}
