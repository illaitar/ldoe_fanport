// PORTED_CLASS: Assets.Core.Models.Trader.TraderRecipeItemDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Trader
{
    public class TraderRecipeItemDescription : Description.Description
    {
        private readonly string _stackId;
        private readonly int _amount;

        // PORTED_RVA: 0x5b997fc
        public int Amount => _amount;

        // PORTED_RVA: 0x5b99804
        public string StackId => _stackId;

        // PORTED_RVA: 0x5b99704
        public TraderRecipeItemDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _stackId = descrNode.GetString("stack_id");
            _amount = descrNode.GetInt("amount");
        }
    }
}
