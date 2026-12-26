// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.CustomResourceHudCharacterExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public sealed class CustomResourceHudCharacterExtension : global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.CharacterExtensionBase<global::Assets.Core.Models.Avatar.View.CustomResourceHudExtensionDescription>
    {
        private readonly global::Assets.Core.Models.Resources.IResource _resource;

        // PORTED_RVA: 0x4bd0924
        public CustomResourceHudCharacterExtension(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Character.CharacterController controller, global::Assets.Core.Models.Avatar.View.CustomResourceHudExtensionDescription description)
            : base(manager, battleController, controller, description)
        {
            _resource = _description.ResourceId.GetResource(manager.Player, out _);
        }

        // PORTED_RVA: 0x4bd0a58
        protected override void OnActivate()
        {
            _resource.AmountChanged += OnResourceAmountChanged;
        }

        // PORTED_RVA: 0x4bd0b48
        private void OnResourceAmountChanged(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            if (newValue > oldValue)
            {
                _controller.ShowQuestHud(string.Format("+{0}", newValue - oldValue), _description.HudIcon);
            }
        }

        // PORTED_RVA: 0x4bd0c00
        protected override void OnUpdate(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4bd0c04
        protected override void OnDeactivate()
        {
            _resource.AmountChanged -= OnResourceAmountChanged;
        }
    }
}
