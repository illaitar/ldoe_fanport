// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.DogsAbilities.DogPerkRarityColorSetViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Pets.DogsAbilities
{
    public class DogPerkRarityColorSetViewDescription
    {
        // PORTED_RVA: 0x4ef69f0, 0x4ef69f8
        public Dictionary<string, DogRarityColorsViewDescription> RarityColorSets { get; private set; }

        // PORTED_RVA: 0x4eec248
        public DogPerkRarityColorSetViewDescription(IDictionary<string, object> paramsNode)
        {
            RarityColorSets = new Dictionary<string, DogRarityColorsViewDescription>();
            IDictionary<string, object> colorsNode = paramsNode.GetNode("rarity_colors");
            foreach (KeyValuePair<string, object> pair in colorsNode)
            {
                RarityColorSets.Add(pair.Key, new DogRarityColorsViewDescription((IDictionary<string, object>)pair.Value));
            }
        }
    }
}
