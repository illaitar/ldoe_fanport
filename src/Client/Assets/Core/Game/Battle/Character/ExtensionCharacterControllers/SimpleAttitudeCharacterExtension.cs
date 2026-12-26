// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.SimpleAttitudeCharacterExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public class SimpleAttitudeCharacterExtension : global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.CharacterExtensionBase<global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription>
    {
        private global::Assets.Core.Models.Resources.IResource _attitude;
        private global::UnityEngine.MeshFilter _iconLiveMeshFilter;
        private global::UnityEngine.MeshFilter _iconLootMeshFilter;

        // PORTED_RVA: 0x4bd5180
        public SimpleAttitudeCharacterExtension(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Character.CharacterController controller, global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription description)
            : base(manager, battleController, controller, description)
        {
        }

        // PORTED_RVA: 0x4bd51f8
        protected override void OnActivate()
        {
            _iconLiveMeshFilter = _controller.CharacterContainer.MiniMapIconLive.GetComponent<global::UnityEngine.MeshFilter>();
            _iconLootMeshFilter = _controller.CharacterContainer.MiniMapIconLoot.GetComponent<global::UnityEngine.MeshFilter>();
            _attitude = _controller.Model.Stats["attitude"];
            _attitude.AmountChanged += OnAttitudeAmountChanged;
            UpdateAttitude();
        }

        // PORTED_RVA: 0x4bd5534
        protected override void OnUpdate(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4bd5538
        private void OnAttitudeAmountChanged(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            UpdateAttitude();
        }

        // PORTED_RVA: 0x4bd5420
        private void UpdateAttitude()
        {
            int attitude = (int)_attitude.GetAmount();
            _iconLiveMeshFilter.mesh = GetLiveIconMesh(attitude);
            _iconLootMeshFilter.mesh = GetLootIconMesh(attitude);
        }

        // PORTED_RVA: 0x4bd553c
        protected virtual global::UnityEngine.Mesh GetLiveIconMesh(int attitude)
        {
            return _battleController.CharacterGenerationController.GenerationContainer.EnemyMinimapMeshes[attitude];
        }

        // PORTED_RVA: 0x4bd55ac
        protected virtual global::UnityEngine.Mesh GetLootIconMesh(int attitude)
        {
            return _battleController.CharacterGenerationController.GenerationContainer.EnemyMinimapCorpseMeshes[attitude];
        }

        // PORTED_RVA: 0x4bd561c
        protected override void OnDeactivate()
        {
            _attitude.AmountChanged -= OnAttitudeAmountChanged;
            _iconLiveMeshFilter = null;
            _iconLootMeshFilter = null;
        }
    }
}
