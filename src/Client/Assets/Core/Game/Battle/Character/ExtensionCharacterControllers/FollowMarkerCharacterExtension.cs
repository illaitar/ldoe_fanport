// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.FollowMarkerCharacterExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public class FollowMarkerCharacterExtension : global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.CharacterExtensionBase<global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription>
    {
        private global::Assets.Core.Game.Battle.Character.Npc.NpcFollowMarkerController _followMarker;

        // PORTED_RVA: 0x4bd1818
        public FollowMarkerCharacterExtension(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Character.CharacterController controller, global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription description)
            : base(manager, battleController, controller, description)
        {
        }

        // PORTED_RVA: 0x4bd1890
        protected override void OnActivate()
        {
            _followMarker = new global::Assets.Core.Game.Battle.Character.Npc.NpcFollowMarkerController();
            _followMarker.Init(_battleController, _controller);
            _controller.OnDead += CallOnDead;
        }

        // PORTED_RVA: 0x4bd196c
        protected override void OnUpdate(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4bd1970
        private void CallOnDead(global::Assets.Core.Game.Battle.Character.CharacterController obj)
        {
            ClearMarkers();
        }

        // PORTED_RVA: 0x4bd1974
        private void ClearMarkers()
        {
            _followMarker?.Dispose();
            _followMarker = null;
        }

        // PORTED_RVA: 0x4bd199c
        protected override void OnDeactivate()
        {
            if (_controller != null)
            {
                _controller.OnDead -= CallOnDead;
            }

            ClearMarkers();
        }
    }
}
