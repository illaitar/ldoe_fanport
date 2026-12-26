// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterControllerGenerators.DogCharacterControllerGeneratorBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.CharacterControllerGenerators
{
    public abstract class DogCharacterControllerGeneratorBase : global::Assets.Core.Game.Battle.Character.CharacterControllerGenerators.CharacterControllerGeneratorBase
    {
        // PORTED_RVA: 0x4bdffa8
        protected DogCharacterControllerGeneratorBase(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x4be1300
        protected override string GetPrefabPath(global::Assets.Core.Game.Battle.BattleController battle, global::Assets.Core.Models.Avatar.View.AvatarViewDescription avatarViewDescription, global::Assets.Core.Models.Characters.CharacterModel character, bool isPlayer = false)
        {
            int breedIndex = (int)character.Stats["breed"].GetAmount();
            global::Assets.Core.Models.Pets.Breeds.IDogBreedDescription breed = battle.Manager.References.DogBreeds.GetBreedByNumber(breedIndex);
            return GetBreedPrefabPath(breed);
        }

        // PORTED_RVA: 0x4be14a8
        public override async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Models.Unit.Unit, global::Assets.Core.Game.Battle.Character.CharacterController>> GenerateAsync(global::Assets.Core.Game.Battle.BattleController battle, global::Assets.Core.Models.Avatar.View.AvatarViewDescription avatarViewDescription, global::Assets.Core.Models.Characters.CharacterModel character, global::Assets.Core.Any.SimpleCancellationToken cancellationToken, bool isPlayer = false)
        {
            global::Assets.Core.Manager.GameManager manager = battle.Manager;
            string prefabPath = GetPrefabPath(battle, avatarViewDescription, character, isPlayer);
            global::UnityEngine.GameObject prefab = await manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other).GetAsync<global::UnityEngine.GameObject>(prefabPath, null);
            if (cancellationToken.IsCancelled)
            {
                return _loadError;
            }

            if (prefab == null)
            {
                global::Assets.Core.Manager.AnalyticsManager.TrackClientError(
                    "error_id_57_reason_null_prefab_" + prefabPath,
                    "DogCharacterControllerGenerator.Generate");
            }

            return await InstantiateAsync(prefab, battle, character, cancellationToken);
        }

        protected abstract string GetBreedPrefabPath(global::Assets.Core.Models.Pets.Breeds.IDogBreedDescription breed);
    }
}
