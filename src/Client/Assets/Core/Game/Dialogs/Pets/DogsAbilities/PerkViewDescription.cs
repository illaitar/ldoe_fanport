// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.DogsAbilities.PerkViewDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Extensions;

namespace Assets.Core.Game.Dialogs.Pets.DogsAbilities
{
    public class PerkViewDescription
    {
        // PORTED_RVA: 0x4ef867c, 0x4ef8684
        public string Title { get; private set; }

        // PORTED_RVA: 0x4ef868c, 0x4ef8694
        public ILabel Description { get; private set; }

        // PORTED_RVA: 0x4ef869c, 0x4ef86a4
        public string RarityDescription { get; private set; }

        // PORTED_RVA: 0x4ef86ac, 0x4ef86b4
        public string RarityColorSetName { get; private set; }

        // PORTED_RVA: 0x4ef86bc, 0x4ef86c4
        public string IconName { get; private set; }

        // PORTED_RVA: 0x4ef86cc
        public PerkViewDescription(IDictionary<string, object> descrNode)
        {
            Title = descrNode.GetString("title", string.Empty);
            Description = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue<object>("description"));
            RarityDescription = descrNode.GetString("rarity_description", string.Empty);
            RarityColorSetName = descrNode.GetString("color_set_name", string.Empty);
            IconName = descrNode.GetString("icon", string.Empty);
        }
    }
}
