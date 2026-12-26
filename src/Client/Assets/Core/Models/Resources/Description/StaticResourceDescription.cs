// PORTED_CLASS: Assets.Core.Models.Resources.Description.StaticResourceDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Resources.Description
{
    public class StaticResourceDescription : ResourceDescription
    {
        // PORTED_RVA: 0x5c4072c
        public double Default { get; }

        // PORTED_RVA: 0x5c40734
        public bool Init { get; }

        // PORTED_RVA: 0x5c4073c
        public StaticResourceDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Init = descrNode.GetBool("init", false);
            Default = descrNode.GetDouble("default", 0.0);
        }
    }
}
