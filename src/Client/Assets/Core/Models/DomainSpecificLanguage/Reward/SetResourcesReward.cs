// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetResourcesReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetResourcesReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly List<string> _resources;
        private readonly IAmount _amount;

        // PORTED_RVA: 0x4727018
        public SetResourcesReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resources = descrNode.GetStringList("resources");
            IDictionary<string, object> amountNode = descrNode.TryGetNode("amount");
            _amount = FactoryManager.Factory.Build<IAmount>(amountNode.GetString("type", string.Empty), amountNode);
        }

        // PORTED_RVA: 0x47271e0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            double amount = _amount.Generate(entity, arguments);
            foreach (string resourceId in _resources)
            {
                entity.Get<IResourceCollection>("resources")[resourceId].SetAmount(amount);
            }

            return new EmptyRewardResult(Type);
        }
    }
}
