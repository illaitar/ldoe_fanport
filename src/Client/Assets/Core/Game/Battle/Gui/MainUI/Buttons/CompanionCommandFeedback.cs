// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.CompanionCommandFeedback
using Assets.Core.Any.NotifyHud;
using Assets.Core.Manager;
using Assets.Core.Models.Companions;
using I2.Loc;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public sealed class CompanionCommandFeedback
    {
        private readonly GameManager _manager;
        private readonly CompanionCommandButtonController[] _buttons;

        // PORTED_RVA: 0x4d034bc
        public CompanionCommandFeedback(GameManager manager, params CompanionCommandButtonController[] buttons)
        {
            _manager = manager;
            _buttons = buttons;
        }

        // PORTED_RVA: 0x4d03500
        public void Activate()
        {
            _manager.Player.Companions.Commands.Rejected += OnRejected;
        }

        // PORTED_RVA: 0x4d035a4
        public void Deactivate()
        {
            _manager.Player.Companions.Commands.Rejected -= OnRejected;
        }

        // PORTED_RVA: 0x4d00024
        public static string GetTerm(CompanionCommandResult result)
        {
            switch (result)
            {
                case CompanionCommandResult.NoBody:
                    return "companion_hint_no_body";
                case CompanionCommandResult.Exhausted:
                    return "ui_companion_no_energy";
                case CompanionCommandResult.SkillLocked:
                    return "companion_hint_skill_locked";
                case CompanionCommandResult.Cooldown:
                    return "companion_hint_cooldown";
                case CompanionCommandResult.NotEnoughStamina:
                    return "ui_companion_no_energy_skill";
                case CompanionCommandResult.MissingTarget:
                    return "companion_hint_missing_target";
                case CompanionCommandResult.Busy:
                    return "companion_hint_busy";
                case CompanionCommandResult.NoTarget:
                    return "companion_hint_no_target";
                case CompanionCommandResult.Interrupted:
                    return "companion_hint_interrupted";
                case CompanionCommandResult.CantReach:
                    return "companion_hint_cant_reach";
                default:
                    return null;
            }
        }

        // PORTED_RVA: 0x4d03648
        private void OnRejected(string companionId, string commandId, CompanionCommandResult reason)
        {
            if (!_manager.Player.Companions.TryGetFieldCompanion(out string fieldCompanionId) || fieldCompanionId != companionId)
            {
                return;
            }

            for (int i = 0; i < _buttons.Length; i++)
            {
                CompanionCommandButtonController button = _buttons[i];
                if (button != null && button.TryShowRejection(commandId, reason))
                {
                    return;
                }
            }

            ShowNotify(GetTerm(reason));
        }

        // PORTED_RVA: 0x4d03784
        private void ShowNotify(string term)
        {
            if (string.IsNullOrEmpty(term))
            {
                return;
            }

            Notify notify = new Notify
            {
                Text = LocalizationManager.GetTermTranslation(term),
                Icon = string.Empty
            };
            _manager.Player.ShowNotificationMessage(notify, string.Empty);
        }
    }
}
