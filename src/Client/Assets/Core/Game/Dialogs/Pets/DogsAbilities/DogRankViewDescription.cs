// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.DogsAbilities.DogRankViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Pets.DogsAbilities
{
    public class DogRankViewDescription
    {
        // PORTED_RVA: 0x4ef713c
        public List<PerkInRankViewDescription> Perks { get; }

        // PORTED_RVA: 0x4ef7144
        public string Title { get; }

        // PORTED_RVA: 0x4ef714c
        public DogRankViewDescription(IDictionary<string, object> descrNode)
        {
            Title = descrNode.GetString("title", string.Empty);
            Perks = new List<PerkInRankViewDescription>();
            foreach (IDictionary<string, object> perkNode in descrNode.GetNodeList("perks"))
            {
                Perks.Add(new PerkInRankViewDescription(string.Empty, perkNode));
            }
        }
    }
}
