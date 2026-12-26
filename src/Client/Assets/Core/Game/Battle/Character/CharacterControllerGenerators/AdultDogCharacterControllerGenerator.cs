// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterControllerGenerators.AdultDogCharacterControllerGenerator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.CharacterControllerGenerators
{
    public class AdultDogCharacterControllerGenerator : global::Assets.Core.Game.Battle.Character.CharacterControllerGenerators.DogCharacterControllerGeneratorBase
    {
        // PORTED_RVA: 0x4bdffa4
        public AdultDogCharacterControllerGenerator(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x4bdffac
        protected override string GetBreedPrefabPath(global::Assets.Core.Models.Pets.Breeds.IDogBreedDescription breed)
        {
            return breed.PrefabBundle;
        }
    }
}
