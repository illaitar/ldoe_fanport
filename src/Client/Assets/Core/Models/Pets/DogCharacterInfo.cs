// PORTED_CLASS: Assets.Core.Models.Pets.DogCharacterInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Characters;

namespace Assets.Core.Models.Pets
{
    public class DogCharacterInfo
    {
        // PORTED_RVA: 0x5cae090
        public string AvatarId { get; }

        // PORTED_RVA: 0x5cae098
        public CharacterModel CharacterModel { get; }

        // PORTED_RVA: 0x5cae0a0
        public DogCharacterInfo(string avatarId, CharacterModel characterModel)
        {
            AvatarId = avatarId;
            CharacterModel = characterModel;
        }
    }
}
