// PORTED_CLASS: Client.Models.Filters.Characters.FirstCharacterFilter
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;

namespace Client.Models.Filters.Characters
{
    public class FirstCharacterFilter : ICharacterFilter
    {
        // PORTED_RVA: 0x4c71718
        public IEnumerable<CharacterModel> GetFilteredOutCharacters(IEnumerable<CharacterModel> characterModels, Arguments arguments = default)
        {
            foreach (CharacterModel characterModel in characterModels)
            {
                yield return characterModel;
                yield break;
            }
        }

        // PORTED_RVA: 0x4c717cc
        public FirstCharacterFilter()
        {
        }
    }
}
