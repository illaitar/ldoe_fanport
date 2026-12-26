// PORTED_CLASS: Assets.Core.Models.Resources.Description.ReadonlyResourceDescription
using System.Collections.Generic;

namespace Assets.Core.Models.Resources.Description
{
    public class ReadonlyResourceDescription : ResourceDescription
    {
        // PORTED_RVA: 0x5c3fca0
        public ReadonlyResourceDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}
