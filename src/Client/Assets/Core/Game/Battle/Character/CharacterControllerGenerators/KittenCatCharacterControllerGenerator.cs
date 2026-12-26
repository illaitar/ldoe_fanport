// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterControllerGenerators.KittenCatCharacterControllerGenerator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.CharacterControllerGenerators
{
    public class KittenCatCharacterControllerGenerator : global::Assets.Core.Game.Battle.Character.CharacterControllerGenerators.CatCharacterControllerGeneratorBase
    {
        // PORTED_RVA: 0x4be2984
        public KittenCatCharacterControllerGenerator(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x4be298c
        protected override string GetBreedPrefabPath(global::Assets.Core.Models.Cats.CatBreedDescription breed)
        {
            return breed.KittenPrefabBundle;
        }
    }
}
