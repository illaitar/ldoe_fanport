// PORTED_CLASS: Assets.Core.Models.Resources.Description.ConsumableResourceDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Resources.Description
{
    public class ConsumableResourceDescription : ResourceDescription
    {
        private readonly IAmount _period;
        private readonly IAmount _step;
        private readonly int _maximum;

        // PORTED_RVA: 0x5c3dbec
        public IAmount Period => _period;

        // PORTED_RVA: 0x5c3dbf4
        public IAmount Step => _step;

        // PORTED_RVA: 0x5c3dbfc
        public int Maximum => _maximum;

        // PORTED_RVA: 0x5c3d3fc
        public ConsumableResourceDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _period = BuildTypedDescription<IAmount>(descrNode.GetValue("period", 1));
            _step = BuildTypedDescription<IAmount>(descrNode.GetValue("step", 1));
            _maximum = descrNode.GetInt("maximum", 0);
        }
    }
}
