// PORTED_CLASS: Client.Models.Filters.Characters.ExternalAvatarIdCharacterFilter
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Client.Models.References;
using Extensions;

namespace Client.Models.Filters.Characters
{
    public class ExternalAvatarIdCharacterFilter : ICharacterFilter
    {
        private readonly string _externalBehaviourAvatarsId;
        private readonly bool _include;

        // PORTED_RVA: 0x4c70d90
        public ExternalAvatarIdCharacterFilter(IDictionary<string, object> initNode)
        {
            _include = initNode.GetBool("include", false);
            _externalBehaviourAvatarsId = initNode.GetString("external_behaviour_avatars_id", string.Empty);
        }

        // PORTED_RVA: 0x4c70e54
        public IEnumerable<CharacterModel> GetFilteredOutCharacters(IEnumerable<CharacterModel> characterModels, Arguments arguments = default)
        {
            if (!global::Client.Models.References.References.Instance.ExternalBehaviorAvatars.TryGetValue(_externalBehaviourAvatarsId, out HashSet<string> validIds))
            {
                validIds = new HashSet<string>();
            }
            if (validIds.Count == 0)
            {
                yield break;
            }
            foreach (CharacterModel characterModel in characterModels)
            {
                if (_include == validIds.Contains(characterModel.AvatarDescription.Id))
                {
                    yield return characterModel;
                }
            }
        }
    }
}
