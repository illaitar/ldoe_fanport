// PORTED_CLASS: Assets.Core.Models.Builder.RaidGraph.RaidBreakPriceDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Models.Builder.RaidGraph
{
    public class RaidBreakPriceDescription : global::Assets.Core.Models.Description.Description
    {
        private float _amount;

        public float Amount
        {
            // PORTED_RVA: 0x5ed3224
            get => _amount;
        }

        // PORTED_RVA: 0x5ed31a8
        public RaidBreakPriceDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _amount = descrNode.GetFloat("amount");
        }
    }
}
