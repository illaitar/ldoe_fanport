// PORTED_CLASS: Assets.Core.Models.PetColor.PetColorDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.PetColor
{
    public class PetColorDescription : Description.Description
    {
        // PORTED_RVA: 0x5cbb6a0
        public bool IsRare { get; }

        // PORTED_RVA: 0x5cbb6a8
        public PetColorDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IsRare = descrNode.GetBool("is_rare", false);
        }
    }
}
