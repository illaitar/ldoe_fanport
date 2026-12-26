// PORTED_CLASS: Client.Models.Filters.Characters.FalseCharacterFilter
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;

namespace Client.Models.Filters.Characters
{
    public class FalseCharacterFilter : ICharacterFilter
    {
        // PORTED_RVA: 0x4c71578
        public IEnumerable<CharacterModel> GetFilteredOutCharacters(IEnumerable<CharacterModel> characterModels, Arguments arguments = default)
        {
            yield break;
        }

        // PORTED_RVA: 0x4c71618
        public FalseCharacterFilter()
        {
        }
    }
}
