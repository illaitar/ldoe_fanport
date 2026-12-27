// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.RobodogModeButtonController
using Assets.Core.Manager;
using Assets.Core.Models.Pets;
using Assets.Core.Models.Resources;
using I2.Loc;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class RobodogModeButtonController : UiPushButtonController
    {
        private RobodogModeButtonContainer _container;
        private RobodogModel _robodogModel;
        private LimitedResource _energyResource;

        // PORTED_RVA: 0x4d09b98
        public override string KeyId => "robodog_mode_button";

        // PORTED_RVA: 0x4d09bd8
        private bool IsDischarged => Manager.Player.RobodogModel.EnergyResource.GetAmount() <= 0d;

        // PORTED_RVA: 0x4d09c24
        protected override void OnInit()
        {
            _container = (RobodogModeButtonContainer)Container;
            _robodogModel = Manager.Player.RobodogModel;
            _energyResource = _robodogModel.EnergyResource;
            UpdateIcon();
            UpdateEnergy();
            UpdateInteractableLook();
            Attach();
        }

        // PORTED_RVA: 0x4d09e18
        private void Attach()
        {
            _robodogModel.ModeChanged += OnModeChanged;
            _energyResource.AmountChanged += OnEnergyChanged;
        }

        // PORTED_RVA: 0x4d09f18
        private void Detach()
        {
            _robodogModel.ModeChanged -= OnModeChanged;
            _energyResource.AmountChanged -= OnEnergyChanged;
        }

        // PORTED_RVA: 0x4d0a018
        protected override void StateDeactivated()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (IsDischarged)
            {
                string termTranslation = LocalizationManager.GetTermTranslation(Manager.References.RobodogModelDescription.NeedChargeHintTerm);
                _container.ShowHint(termTranslation);
                return;
            }

            _robodogModel.ToggleBehaviourMode();
            ShowModeHint();
        }

        // PORTED_RVA: 0x4d0a250
        private void OnModeChanged()
        {
            UpdateIcon();
        }

        // PORTED_RVA: 0x4d0a12c
        private void ShowModeHint()
        {
            RobodogModelDescription description = Manager.References.RobodogModelDescription;
            string term;
            if (_robodogModel.IsFollowMode)
            {
                term = description.FollowHintTerm;
            }
            else if (_robodogModel.HasTransportDragBoxSpace())
            {
                term = description.DragBoxHintTerm;
            }
            else if (_robodogModel.HasAtv())
            {
                term = description.AtvStorageFullHintTerm;
            }
            else if (_robodogModel.HasMotorcycle())
            {
                term = description.MotorcycleStorageFullHintTerm;
            }
            else
            {
                term = description.DragBoxHintTerm;
            }

            _container.ShowHint(LocalizationManager.GetTermTranslation(term));
        }

        // PORTED_RVA: 0x4d0a254
        private void OnEnergyChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateEnergy();
            UpdateInteractableLook();
        }

        // PORTED_RVA: 0x4d09dd8
        private void UpdateInteractableLook()
        {
            Container.Group.alpha = GetEnabledAlpha(!IsDischarged);
        }

        // PORTED_RVA: 0x4d0a284
        protected override void OnSetButtonEnable(bool state)
        {
            UpdateInteractableLook();
        }

        // PORTED_RVA: 0x4d09d3c
        private void UpdateIcon()
        {
            _container.SetFollowMode(_robodogModel.IsFollowMode);
        }

        // PORTED_RVA: 0x4d09d74
        private void UpdateEnergy()
        {
            _container.SetEnergy((float)_energyResource.GetAmount(), (float)_energyResource.Maximum);
        }

        // PORTED_RVA: 0x4d0a288
        protected override void SelfOnDisable()
        {
            ((RobodogModeButtonContainer)Container).HideHint();
        }

        // PORTED_RVA: 0x4d0a304
        protected override void OnDispose()
        {
            Detach();
        }

        // PORTED_RVA: 0x4d0a308
        public RobodogModeButtonController()
        {
        }
    }
}
