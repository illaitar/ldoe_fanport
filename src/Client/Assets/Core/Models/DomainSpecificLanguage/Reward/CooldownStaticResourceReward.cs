// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CooldownStaticResourceReward
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CooldownStaticResourceReward : Reward, IResourceReward, IReward, ITyped
    {
        // PORTED_RVA: 0x46dfb54
        public string ResourceId { get; }

        // PORTED_RVA: 0x46dfb5c
        public IAmount Period { get; }

        // PORTED_RVA: 0x46dfb64
        public CooldownStaticResourceReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            ResourceId = descrNode.GetString("resource", "");
            Period = BuildDescription<IAmount>(descrNode.GetValue("period", 1));
        }

        // PORTED_RVA: 0x46dfcf0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IResource resource = entity.Get<IResourceCollection>("resources")[ResourceId];
            resource.SetAmount(GameManager.Instance.TsNow.Now + Period.Generate(entity, arguments));
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x46e0054
        public double GetAmount(IEntity entity, IArguments arguments = null)
        {
            return 0.0;
        }
    }
}
