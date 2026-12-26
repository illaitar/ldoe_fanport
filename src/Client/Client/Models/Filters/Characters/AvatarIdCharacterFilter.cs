// PORTED_CLASS: Client.Models.Filters.Characters.AvatarIdCharacterFilter
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Extensions;

namespace Client.Models.Filters.Characters
{
    public class AvatarIdCharacterFilter : ICharacterFilter
    {
        private readonly HashSet<string> _validIds;
        private readonly bool _include;

        // PORTED_RVA: 0x4c70734
        public AvatarIdCharacterFilter(IDictionary<string, object> initNode)
        {
            _validIds = initNode.GetHashSetString("valid_ids");
            _include = initNode.GetBool("include", false);
        }

        // PORTED_RVA: 0x4c707dc
        public IEnumerable<CharacterModel> GetFilteredOutCharacters(IEnumerable<CharacterModel> characterModels, Arguments arguments = default)
        {
            foreach (CharacterModel characterModel in characterModels)
            {
                if (_include == _validIds.Contains(characterModel.AvatarDescription.Id))
                {
                    yield return characterModel;
                }
            }
        }
    }
}
