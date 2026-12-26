// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.CompanionUseButtonController
using Assets.Core.Models.Companions;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class CompanionUseButtonController : CompanionCommandButtonController
    {
        private const int ReadyState = 0;
        private const int NoStaminaState = 1;
        private const int LockedState = 2;
        private const int NoTargetState = 3;

        private bool _hasTarget;
        private Graphic _coveredIcon;
        private CompanionHudButtonController _hintButton;

        // PORTED_RVA: 0x4d04c40
        public override string KeyId => "companion_use_button";

        // PORTED_RVA: 0x4d04c80
        public void Cover(Graphic icon)
        {
            _coveredIcon = icon;
        }

        // PORTED_RVA: 0x4d04c88
        public void ShowHintsOn(CompanionHudButtonController hintButton)
        {
            _hintButton = hintButton;
        }

        // PORTED_RVA: 0x4d04c90
        protected override void ShowHintTerm(string term)
        {
            if (_hintButton != null)
            {
                _hintButton.ShowHint(term);
            }
            else if (HudContainer != null)
            {
                HudContainer.ShowHint(term);
            }
        }

        // PORTED_RVA: 0x4d04d38
        protected override string GetCommandId(CompanionDescription description)
        {
            return description.UseCommand;
        }

        // PORTED_RVA: 0x4d04d4c
        protected override int GetState(CompanionCommandResult result, bool canRestore)
        {
            switch (result)
            {
                case CompanionCommandResult.Accepted:
                    return _hasTarget ? ReadyState : NoTargetState;
                case CompanionCommandResult.Exhausted:
                case CompanionCommandResult.NotEnoughStamina:
                    return canRestore ? NoStaminaState : LockedState;
                case CompanionCommandResult.Cooldown:
                case CompanionCommandResult.Busy:
                    return NoTargetState;
                default:
                    return LockedState;
            }
        }

        // PORTED_RVA: 0x4d04db0
        protected override void OnUpdate()
        {
            base.OnUpdate();
            if (Companions != null)
            {
                SetShown(HasShownTarget());
            }
        }

        // PORTED_RVA: 0x4d04f04
        protected override void SelfOnDisable()
        {
            SetShown(false);
            base.SelfOnDisable();
        }

        // PORTED_RVA: 0x4d04f20
        protected override void OnDispose()
        {
            SetShown(false);
            base.OnDispose();
        }

        // PORTED_RVA: 0x4d04f3c
        protected override void OnCommandUpdate(string companionId, CompanionCommandDescription command)
        {
            _hasTarget = Companions.TryGetObjectTarget(companionId, command.Id, Manager.Player.Character.UseTarget.Item, out _);
        }

        // PORTED_RVA: 0x4d04ff0
        protected override void OnNoCommand()
        {
            _hasTarget = false;
        }

        // PORTED_RVA: 0x4d04ff8
        protected override void StateDeactivated()
        {
            if (!TryGetFieldCommand(out string companionId, out CompanionCommandDescription command)
                || TryHandleMissingStamina(companionId, command))
            {
                return;
            }

            CompanionCommandResult result = Companions.Commands.Check(companionId, command.Id);
            if (result == CompanionCommandResult.Accepted)
            {
                if (!Companions.TryGetObjectTarget(companionId, command.Id, Manager.Player.Character.UseTarget.Item, out CompanionCommand order))
                {
                    result = CompanionCommandResult.NoTarget;
                }
                else
                {
                    Manager.SoundManager.PlaySound(ClickSound);
                    result = Companions.Commands.TryIssue(companionId, order);
                }
            }

            ShowHintTerm(CompanionCommandFeedback.GetTerm(result));
        }

        // PORTED_RVA: 0x4d04e64
        private void SetShown(bool shown)
        {
            if (HudContainer != null)
            {
                HudContainer.SetContentVisible(shown);
            }
            if (_coveredIcon != null)
            {
                _coveredIcon.enabled = !shown;
            }
        }

        // PORTED_RVA: 0x4d04de8
        private bool HasShownTarget()
        {
            if (!_hasTarget || !TryGetFieldCommand(out string companionId, out CompanionCommandDescription command))
            {
                return false;
            }

            CompanionCommandResult result = Companions.Commands.Check(companionId, command.Id);
            return result == CompanionCommandResult.Accepted
                || result == CompanionCommandResult.Exhausted
                || result == CompanionCommandResult.SkillLocked
                || result == CompanionCommandResult.Cooldown
                || result == CompanionCommandResult.NotEnoughStamina
                || result == CompanionCommandResult.Busy;
        }

        // PORTED_RVA: 0x4d05180
        public CompanionUseButtonController()
        {
        }
    }
}
