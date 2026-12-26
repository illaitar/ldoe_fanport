// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetBodypartSkinRewardFromStackArgument
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetBodypartSkinRewardFromStackArgument : SetBodypartSkinReward
    {
        // PORTED_RVA: 0x4723030
        public SetBodypartSkinRewardFromStackArgument(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4723034
        public override string GetSkinId(IEntity entity, IArguments arguments)
        {
            return arguments.GetString("stack", "");
        }
    }
}
