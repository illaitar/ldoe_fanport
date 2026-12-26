// PORTED_CLASS: Assets.Core.Models.Builder.Grid.SellableBuilderPlotDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Builder.Grid
{
    public class SellableBuilderPlotDescription : Description.Description
    {
        // PORTED_RVA: 0x5ed833c
        public string DisplayName { get; }
        // PORTED_RVA: 0x5ed8344
        public int Tier { get; }
        // PORTED_RVA: 0x5ed834c
        public IReward OnUnlock { get; }

        // PORTED_RVA: 0x5ed8354
        public SellableBuilderPlotDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DisplayName = descrNode.GetString("display_name", null);
            Tier = descrNode.GetInt("tier", 0);
            OnUnlock = descrNode.ContainsKey("on_unlock")
                ? BuildTypedDescription<IReward>(descrNode.GetNode("on_unlock"))
                : null;
        }
    }
}
