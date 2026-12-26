// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.FrozenRewards.UntilFrozenRewardLifetime
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.FrozenRewards
{
    public sealed class UntilFrozenRewardLifetime : IFrozenRewardLifetime
    {
        // PORTED_RVA: 0x473eeec
        public IAmount Until { get; }

        // PORTED_RVA: 0x473eef4
        public UntilFrozenRewardLifetime(IDictionary<string, object> descrNode)
        {
            Until = Description.Description.BuildTypedDescription<IAmount>(descrNode.GetNode("until"));
        }

        // PORTED_RVA: 0x473ef84
        public bool TryGetMark(IEntity entity, out long mark)
        {
            mark = (long)Until.Generate(entity, entity.Context.Arguments);
            return entity.Context.TsNow.Now < mark;
        }
    }
}
