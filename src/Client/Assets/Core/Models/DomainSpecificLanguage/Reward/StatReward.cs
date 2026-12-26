// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.StatReward
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class StatReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        protected readonly string Resource;
        protected readonly IAmount Amount;

        // PORTED_RVA: 0x47278a8
        public StatReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Resource = descrNode.GetString("resource", string.Empty);
            Amount = BuildDescription<IAmount>(descrNode.GetValue("amount", 0));
        }

        // PORTED_RVA: 0x472fff4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IResource resource = GetResource(entity);
            resource.SetAmount(Math.Max(resource.GetAmount() + Amount.Generate(entity, arguments), 0.0));
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x4727bbc
        protected IResource GetResource(IEntity entity)
        {
            return entity.Get<IResourceCollection>("stats")[Resource];
        }

        // PORTED_RVA: 0x4730220
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            args["resource_source"] = "character";
            if (string.IsNullOrEmpty(Resource))
            {
                logFunc(this, "resource field is empty");
                return false;
            }

            return ReferencesDebugger.CheckFunction("resource", new object[] { references, logFunc, this, Resource, args });
        }
    }
}
