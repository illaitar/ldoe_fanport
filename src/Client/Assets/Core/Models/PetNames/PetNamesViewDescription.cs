// PORTED_CLASS: Assets.Core.Models.PetNames.PetNamesViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.PetNames
{
    public class PetNamesViewDescription
    {
        // PORTED_RVA: 0x5cbb478
        public List<string> FemaleNames { get; private set; }

        // PORTED_RVA: 0x5cbb488
        public List<string> MaleNames { get; private set; }

        // PORTED_RVA: 0x5cbb498
        public PetNamesViewDescription(IDictionary<string, object> descrNode)
        {
            MaleNames = descrNode.GetStringList("male");
            FemaleNames = descrNode.GetStringList("female");
        }
    }
}
