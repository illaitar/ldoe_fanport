// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ModesDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class ModesDescription : Description
    {
        public ExpeditionsDescription Expeditions { get; }
        public IReward OnShowReward { get; }

        // PORTED_RVA: 0x5198538
        public ModesDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Expeditions = new ExpeditionsDescription(descrNode.GetNode("expeditions"));
            OnShowReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("on_show_reward"));
        }
    }
}
