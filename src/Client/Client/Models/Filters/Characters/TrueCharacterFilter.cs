// PORTED_CLASS: Client.Models.Filters.Characters.TrueCharacterFilter
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;

namespace Client.Models.Filters.Characters
{
    public class TrueCharacterFilter : ICharacterFilter
    {
        // PORTED_RVA: 0x4c71c24
        public IEnumerable<CharacterModel> GetFilteredOutCharacters(IEnumerable<CharacterModel> characterModels, Arguments arguments = default)
        {
            return characterModels;
        }

        // PORTED_RVA: 0x4c71c2c
        public TrueCharacterFilter()
        {
        }
    }
}
