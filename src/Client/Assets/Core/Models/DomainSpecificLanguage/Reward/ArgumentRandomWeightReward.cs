// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ArgumentRandomWeightReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public sealed class ArgumentRandomWeightReward : RandomWeightReward
    {
        // PORTED_RVA: 0x46d5540
        public ArgumentRandomWeightReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46d5548
        protected override string GetRandomId(IArguments arguments)
        {
            if (arguments == null)
            {
                return "weight_reward";
            }
            return arguments.GetString("random", "weight_reward");
        }
    }
}
