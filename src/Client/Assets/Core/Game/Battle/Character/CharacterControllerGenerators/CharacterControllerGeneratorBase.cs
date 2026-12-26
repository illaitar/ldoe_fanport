// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterControllerGenerators.CharacterControllerGeneratorBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.CharacterControllerGenerators
{
    public abstract class CharacterControllerGeneratorBase : global::Assets.Core.Models.Description.TypedDescription, global::Assets.Core.Game.Battle.Character.CharacterControllerGenerators.ICharacterControllerGenerator, global::Assets.Core.Models.Description.ITypedDescription, global::Assets.Core.Models.Description.IDescription, global::Assets.Core.Models.Identified.IIdentified, global::Core.Models.Typed.ITyped
    {
        protected readonly global::Framework.Legacy.Core.Either.IEither<global::Models.Unit.Unit, global::Assets.Core.Game.Battle.Character.CharacterController> _loadError = new global::Framework.Legacy.Core.Either.Left<global::Models.Unit.Unit, global::Assets.Core.Game.Battle.Character.CharacterController>(global::Models.Unit.Unit.unit);

        // PORTED_RVA: 0x4be0068
        protected CharacterControllerGeneratorBase(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x4be0b74
        protected async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Models.Unit.Unit, global::Assets.Core.Game.Battle.Character.CharacterController>> InstantiateAsync(global::UnityEngine.GameObject prefab, global::Assets.Core.Game.Battle.BattleController battle, global::Assets.Core.Models.Characters.CharacterModel character, global::Assets.Core.Any.SimpleCancellationToken cancellationToken)
        {
            global::Assets.Core.Manager.GameManager manager = battle.Manager;
            if (prefab == null)
            {
                return _loadError;
            }

            if (!await battle.LocationCharactersController.WaitForSpawnFrameAsync(cancellationToken))
            {
                return _loadError;
            }

            global::UnityEngine.GameObject gameObject = global::UnityEngine.Object.Instantiate(
                prefab,
                new global::UnityEngine.Vector3(10000f, 10000f, 10000f),
                global::UnityEngine.Quaternion.identity,
                battle.LocationController.LocationContainer.LocationTransform);
            global::Assets.Core.Game.Battle.Character.CharacterController characterController = gameObject.GetComponent<global::Assets.Core.Game.Battle.Character.CharacterController>();
            characterController.Init(manager, battle, character);
            return new global::Framework.Legacy.Core.Either.Right<global::Models.Unit.Unit, global::Assets.Core.Game.Battle.Character.CharacterController>(characterController);
        }

        protected abstract string GetPrefabPath(global::Assets.Core.Game.Battle.BattleController battle, global::Assets.Core.Models.Avatar.View.AvatarViewDescription avatarViewDescription, global::Assets.Core.Models.Characters.CharacterModel character, bool isPlayer = false);
        public abstract global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Models.Unit.Unit, global::Assets.Core.Game.Battle.Character.CharacterController>> GenerateAsync(global::Assets.Core.Game.Battle.BattleController battle, global::Assets.Core.Models.Avatar.View.AvatarViewDescription avatarViewDescription, global::Assets.Core.Models.Characters.CharacterModel character, global::Assets.Core.Any.SimpleCancellationToken cancellationToken, bool isPlayer = false);
    }
}
