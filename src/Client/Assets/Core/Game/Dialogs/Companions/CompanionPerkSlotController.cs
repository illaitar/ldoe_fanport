// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionPerkSlotController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Models.Companions;
using Common.ReactCore;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal sealed class CompanionPerkSlotController : IController
    {
        private readonly GameManager _manager;
        private readonly CompanionDialogModel _model;
        private readonly CompanionDialogContainer _view;
        private readonly CompanionTooltipController _tooltip;
        private readonly CompanionTooltipController _fireTooltip;
        private CompanionElementalAttack _attack;

        // PORTED_RVA: 0x5304ec0
        public CompanionPerkSlotController(GameManager manager, CompanionDialogModel model, CompanionDialogContainer view)
        {
            _manager = manager;
            _model = model;
            _view = view;
            _tooltip = new CompanionTooltipController(manager, view.PerkSlot, GetText, GetExpiring);
            _fireTooltip = new CompanionTooltipController(manager, view.FirePerkSlot, GetFireText);
        }

        // PORTED_RVA: 0x5309514
        public void Activate()
        {
            _attack = new CompanionElementalAttack();
            _model.Changed.OnCall += Draw;
            _tooltip.Activate();
            _fireTooltip.Activate();
            Draw();
        }

        // PORTED_RVA: 0x5309758
        public void Deactivate()
        {
            _model.Changed.OnCall -= Draw;
            _tooltip.Deactivate();
            _fireTooltip.Deactivate();
        }

        // PORTED_RVA: 0x53096b8
        private void Draw()
        {
            if (!_attack.Refresh(_manager, _model.Companions, _model.CompanionId))
            {
                return;
            }

            _attack.DrawIcon(_view.PerkSlot, _view.PerkIcon);
            _attack.DrawFire(_view.FirePerkSlot);
        }

        // PORTED_RVA: 0x53098c0
        private (string, double) GetExpiring()
        {
            if (_model.TryGetCompanion(out _, out CompanionViewDescription view) &&
                !string.IsNullOrEmpty(view.Buff.Name) &&
                !string.IsNullOrEmpty(view.Buff.ExpiringTerm) &&
                view.Buff.ExpiringTs != null)
            {
                double expiringTs = view.Buff.ExpiringTs.Generate(_manager.Player, _manager.EntityContext.Arguments);
                if (_manager.TsNow.Now < expiringTs)
                {
                    return (LocalizationManager.GetTermTranslation(view.Buff.ExpiringTerm, true), expiringTs);
                }
            }

            return (null, 0.0);
        }

        // PORTED_RVA: 0x5309b64
        private (string, string) GetText()
        {
            if (_model.TryGetCompanion(out _, out CompanionViewDescription view) &&
                !string.IsNullOrEmpty(view.Buff.Name))
            {
                return (
                    LocalizationManager.GetTermTranslation(view.Buff.Name, true),
                    LocalizationManager.GetTermTranslation(view.Buff.Description, true)
                );
            }

            return (_attack?.Description ?? string.Empty, string.Empty);
        }

        // PORTED_RVA: 0x5309cf8
        private (string, string) GetFireText()
        {
            if (!_model.TryGetCompanion(out _, out CompanionViewDescription view))
            {
                return (string.Empty, string.Empty);
            }

            string description = string.IsNullOrEmpty(view.FireBuff.Description)
                ? string.Empty
                : LocalizationManager.GetTermTranslation(view.FireBuff.Description, true);

            return (
                LocalizationManager.GetTermTranslation(view.FireBuff.Name, true),
                description
            );
        }
    }
}
