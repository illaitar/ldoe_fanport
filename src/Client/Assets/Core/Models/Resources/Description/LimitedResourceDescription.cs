// PORTED_CLASS: Assets.Core.Models.Resources.Description.LimitedResourceDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Resources.Description
{
    public class LimitedResourceDescription : ResourceDescription
    {
        // PORTED_RVA: 0x5c3fb60
        public DoublePrivate MaxAmount { get; }

        // PORTED_RVA: 0x5c3fb68
        public double Default { get; }

        // PORTED_RVA: 0x5c3fb70
        public bool DontCutOverlappedAmount { get; }

        // PORTED_RVA: 0x5c3fb78
        public LimitedResourceDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            MaxAmount = new DoublePrivate(descrNode.GetDouble("max_amount", 0d));
            Default = descrNode.GetDouble("default", 0d);
            DontCutOverlappedAmount = descrNode.GetBool("dont_cut_overlapped_amount", false);
        }
    }
}
