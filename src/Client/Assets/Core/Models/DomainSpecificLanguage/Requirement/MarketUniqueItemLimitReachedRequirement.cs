// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.MarketUniqueItemLimitReachedRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Content;
using Assets.Core.Models.Entity;
using Client.Game.Dialogs.Market;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class MarketUniqueItemLimitReachedRequirement : Requirement
    {
        // PORTED_RVA: 0x4769ff8
        public string Market { get; }

        // PORTED_RVA: 0x476a000
        public string Item { get; }

        // PORTED_RVA: 0x476a008
        public MarketUniqueItemLimitReachedRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Market = descrNode.GetString("market", "");
            Item = descrNode.GetString("item", "");
        }

        // PORTED_RVA: 0x476a0f0
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            int limit = entity.Context.References.ContentViews[Market].ParamsNode.TryGetNode("unique_items_limits").GetInt(Item, 0);
            int boughtCount = MarketStorage.GetBoughtCount(entity.Context.Player, Market, Item);
            return boughtCount >= limit;
        }

        // PORTED_RVA: 0x476a27c
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (!references.ContentViews.TryGetValue(Market, out ContentView contentView))
            {
                logFunc(this, "Market '" + Market + "' doesn't exist");
                return false;
            }
            if (!contentView.ParamsNode.TryGetNode("unique_items_limits").ContainsKey(Item))
            {
                logFunc(this, "Market '" + Market + "' has no unique items limit for '" + Item + "'");
                return false;
            }
            return true;
        }
    }
}
