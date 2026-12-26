// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.CompanionCommandButtonController
using Assets.Core.Models.Companions;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public abstract class CompanionCommandButtonController : CompanionHudButtonController
    {
        protected abstract string GetCommandId(CompanionDescription description);

        protected abstract int GetState(CompanionCommandResult result, bool canRestore);

        // PORTED_RVA: 0x4d0289c
        public bool TryShowRejection(string commandId, CompanionCommandResult reason)
        {
            if (Companions == null || !isActiveAndEnabled)
            {
                return false;
            }

            if (!TryGetFieldCommand(out _, out CompanionCommandDescription command) || command.Id != commandId)
            {
                return false;
            }

            ShowHintTerm(CompanionCommandFeedback.GetTerm(reason));
            return true;
        }

        // PORTED_RVA: 0x4d0293c
        protected override void Refresh(string companionId, CompanionViewDescription view)
        {
            if (TryGetCommand(companionId, out CompanionCommandDescription command))
            {
                SetIcon(view.GetCommand(command).Icon);
            }

            HudContainer.SetRestoreCount(GetRestoreItemCount(companionId));
        }

        // PORTED_RVA: 0x4d02df4
        protected override void OnSecondTick()
        {
            RefreshRestoreCount();
        }

        // PORTED_RVA: 0x4d02e4c
        protected override void OnInventoryChanged()
        {
            RefreshRestoreCount();
        }

        // PORTED_RVA: 0x4d02e50
        protected override void OnUpdate()
        {
            if (Companions == null)
            {
                return;
            }

            if (!TryGetFieldCommand(out string companionId, out CompanionCommandDescription command))
            {
                HudContainer.SetState(GetState(CompanionCommandResult.UnknownCommand, false));
                OnNoCommand();
                return;
            }

            OnCommandUpdate(companionId, command);
            double cooldownLeft = Companions.GetCooldownLeft(companionId, command.Id);
            double commandCooldown = Companions.GetCommandCooldown(companionId, command.Id);
            CompanionCommandResult result = Companions.Commands.Check(companionId, command.Id);
            float fill = commandCooldown > 0d ? (float)(cooldownLeft / commandCooldown) : 0f;
            HudContainer.SetFill(fill);
            HudContainer.SetEnergy(Companions.GetLevelStat(companionId, command.CostStat));
            bool canRestore = NeedsStamina(result) && Companions.CanRestoreWithItem(companionId);
            HudContainer.SetState(GetState(result, canRestore));
        }

        // PORTED_RVA: 0x4d033ac
        protected virtual void OnCommandUpdate(string companionId, CompanionCommandDescription command)
        {
        }

        // PORTED_RVA: 0x4d033b0
        protected virtual void OnNoCommand()
        {
        }

        // PORTED_RVA: 0x4cffc58
        protected bool TryGetFieldCommand(out string companionId, out CompanionCommandDescription command)
        {
            command = null;
            return Companions.TryGetFieldCompanion(out companionId) && TryGetCommand(companionId, out command);
        }

        // PORTED_RVA: 0x4cfff94
        protected bool TryHandleMissingStamina(string companionId, CompanionCommandDescription command)
        {
            CompanionCommandResult result = Companions.Commands.Check(companionId, command.Id);
            if (!NeedsStamina(result))
            {
                return false;
            }

            if (!TryRestoreStamina(companionId))
            {
                ShowHintTerm(CompanionCommandFeedback.GetTerm(result));
            }
            return true;
        }

        // PORTED_RVA: 0x4cff738
        protected static bool NeedsStamina(CompanionCommandResult result)
        {
            return result == CompanionCommandResult.NotEnoughStamina || result == CompanionCommandResult.Exhausted;
        }

        // PORTED_RVA: 0x4cff748
        protected static bool IsLocked(CompanionCommandResult result)
        {
            return (uint)result > 9u
                || (result != CompanionCommandResult.Accepted
                    && result != CompanionCommandResult.Exhausted
                    && result != CompanionCommandResult.Cooldown
                    && result != CompanionCommandResult.NotEnoughStamina
                    && result != CompanionCommandResult.Busy);
        }

        // PORTED_RVA: 0x4d02df8
        private void RefreshRestoreCount()
        {
            if (Companions.TryGetFieldCompanion(out string companionId))
            {
                HudContainer.SetRestoreCount(GetRestoreItemCount(companionId));
            }
        }

        // PORTED_RVA: 0x4d029b8
        private bool TryGetCommand(string companionId, out CompanionCommandDescription command)
        {
            command = null;
            if (!Companions.TryGetDescription(companionId, out CompanionDescription description))
            {
                return false;
            }

            string commandId = GetCommandId(description);
            return !string.IsNullOrEmpty(commandId) && description.Commands.TryGetValue(commandId, out command);
        }

        // PORTED_RVA: 0x4d01dd0
        protected CompanionCommandButtonController()
        {
        }
    }
}
