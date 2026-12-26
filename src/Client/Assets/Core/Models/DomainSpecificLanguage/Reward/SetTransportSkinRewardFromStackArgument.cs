// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetTransportSkinRewardFromStackArgument
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetTransportSkinRewardFromStackArgument : global::Assets.Core.Models.DomainSpecificLanguage.Reward.SetTransportSkinReward
    {
        // PORTED_RVA: 0x47282a4
        public SetTransportSkinRewardFromStackArgument(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47282a8
        public override string GetSkinId(IEntity entity, IArguments arguments)
        {
            return arguments.GetString("stack", string.Empty);
        }
    }
}
