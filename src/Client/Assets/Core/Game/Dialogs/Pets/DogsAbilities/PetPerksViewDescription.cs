// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.DogsAbilities.PetPerksViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Pets.DogsAbilities
{
    public class PetPerksViewDescription
    {
        // PORTED_RVA: 0x4efa804, 0x4efa80c
        public Dictionary<string, PerkViewDescription> PerkDescriptions { get; private set; }

        // PORTED_RVA: 0x4efa814
        public PetPerksViewDescription(IDictionary<string, object> paramsNode)
        {
            PerkDescriptions = new Dictionary<string, PerkViewDescription>();
            IDictionary<string, object> perksNode = paramsNode.GetNode("perks");
            foreach (KeyValuePair<string, object> pair in perksNode)
            {
                PerkDescriptions.Add(pair.Key, new PerkViewDescription((IDictionary<string, object>)pair.Value));
            }
        }
    }
}
