// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.CompanionModeButtonController
using Assets.Core.Models.Companions;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class CompanionModeButtonController : CompanionHudButtonController
    {
        private const string HasEnergyState = "is_energy_exist";
        private const string NoEnergyState = "is_energy_null";
        private const string CallToEatBarTerm = "ui_companion_call_to_eat_bar";

        private string _exhaustedCompanionId;

        // PORTED_RVA: 0x4d04584
        public override string KeyId => "companion_mode_button";

        // PORTED_RVA: 0x4d045c4
        private bool IsRiding => Manager.ModelView.TransportModeModelView.IsAciveMode;

        // PORTED_RVA: 0x4d045f0
        protected override void OnHudInit()
        {
            Manager.ModelView.TransportModeModelView.OnModeChange += OnTransportModeChanged;
        }

        // PORTED_RVA: 0x4d04688
        protected override void StateDeactivated()
        {
            if (!Companions.TryGetFieldCompanion(out string companionId))
            {
                return;
            }

            if (Companions.IsExhausted(companionId))
            {
                ShowExhaustedHint(companionId);
                return;
            }

            if (!TryGetView(companionId, out CompanionViewDescription view))
            {
                return;
            }

            string mode;
            if (IsRiding)
            {
                mode = CompanionService.PassiveMode;
            }
            else
            {
                Manager.SoundManager.PlaySound(ClickSound);
                mode = Companions.GetNextMode(companionId);
                if (!Companions.SetMode(companionId, mode))
                {
                    return;
                }
            }

            ShowHintTerm(view.GetMode(mode).Name);
        }

        // PORTED_RVA: 0x4d04864
        protected override void Refresh(string companionId, CompanionViewDescription view)
        {
            bool exhausted = Companions.IsExhausted(companionId);
            SetIcon(view.HudPortrait);
            string state = exhausted || IsRiding
                ? CompanionService.PassiveMode
                : Companions.GetMode(companionId);
            HudContainer.SetState(state);
            HudContainer.SetEnergy(Companions.GetStamina(companionId), Companions.GetMaxStamina(companionId));
            HudContainer.SetEnergyState(exhausted ? NoEnergyState : HasEnergyState);
            HudContainer.SetLocked(exhausted);
            if (exhausted)
            {
                if (_exhaustedCompanionId != companionId)
                {
                    ShowExhaustedHint(companionId);
                }
                _exhaustedCompanionId = companionId;
            }
            else
            {
                _exhaustedCompanionId = null;
            }
        }

        // PORTED_RVA: 0x4d049f8
        protected override void OnSecondTick()
        {
            RefreshFieldCompanion();
        }

        // PORTED_RVA: 0x4d049fc
        protected override void OnDispose()
        {
            Manager.ModelView.TransportModeModelView.OnModeChange -= OnTransportModeChanged;
            base.OnDispose();
        }

        // PORTED_RVA: 0x4d04a9c
        private void OnTransportModeChanged(bool oldMode, bool newMode)
        {
            RefreshFieldCompanion();
        }

        // PORTED_RVA: 0x4d047e0
        private void ShowExhaustedHint(string companionId)
        {
            string term = Companions.CanRestoreWithItem(companionId)
                ? CallToEatBarTerm
                : CompanionCommandFeedback.GetTerm(CompanionCommandResult.Exhausted);
            ShowHintTerm(term);
        }

        // PORTED_RVA: 0x4d04aa0
        public CompanionModeButtonController()
        {
        }
    }
}
