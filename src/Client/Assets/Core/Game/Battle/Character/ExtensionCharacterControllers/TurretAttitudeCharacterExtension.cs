// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.TurretAttitudeCharacterExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public class TurretAttitudeCharacterExtension : global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.SimpleAttitudeCharacterExtension
    {
        // PORTED_RVA: 0x4bd58fc
        public TurretAttitudeCharacterExtension(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Character.CharacterController controller, global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription description)
            : base(manager, battleController, controller, description)
        {
        }

        // PORTED_RVA: 0x4bd5900
        protected override global::UnityEngine.Mesh GetLiveIconMesh(int attitude)
        {
            return _battleController.CharacterGenerationController.GenerationContainer.TurretMinimapMeshes[attitude];
        }
    }
}
