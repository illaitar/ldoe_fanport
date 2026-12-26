// PORTED_CLASS: Assets.Core.Models.Resources.DynamicResource.PerkDynamicResourceModifiersExtractor
using System.Collections.Generic;
using Assets.Core.Models.PlayerPerks;

namespace Assets.Core.Models.Resources.DynamicResource
{
    public sealed class PerkDynamicResourceModifiersExtractor : IDynamicResourceModifiersExtractor
    {
        private readonly PlayerPerks.PlayerPerks _perks;

        // PORTED_RVA: 0x5c3baa4
        public PerkDynamicResourceModifiersExtractor(PlayerPerks.PlayerPerks perks)
        {
            _perks = perks;
        }

        // PORTED_RVA: 0x5c3bad4
        public IEnumerable<DynamicResourceModifier> Extract(string dynamicResourceId)
        {
            foreach (KeyValuePair<string, PlayerPerk> pair in _perks)
            {
                PlayerPerk perk = pair.Value;
                for (int i = 0; i <= perk.CurrentGradeIndex; i++)
                {
                    PlayerPerkGradeDescription grade = perk.Description.Grades[i];
                    if (grade.DynamicResource == dynamicResourceId)
                    {
                        yield return grade.DynamicResourceModifier;
                    }
                }
            }
        }
    }
}
