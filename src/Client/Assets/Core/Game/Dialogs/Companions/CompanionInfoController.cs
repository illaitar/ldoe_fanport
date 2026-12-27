// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionInfoController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Globalization;
using Assets.Core.Manager;
using Assets.Core.Models.Companions;
using Common.ReactCore;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal sealed class CompanionInfoController : IController
    {
        private const string ClickSound = "sounds_interface_main_click";
        private const string DamageTerm = "ui_mercenary_dialog_stat_damage";
        private readonly GameManager _manager;
        private readonly CompanionDialogModel _model;
        private readonly CompanionDialogContainer _view;

        // PORTED_RVA: 0x5304b88
        public CompanionInfoController(GameManager manager, CompanionDialogModel model, CompanionDialogContainer view)
        {
            _manager = manager;
            _model = model;
            _view = view;
        }

        // PORTED_RVA: 0x5305d48
        public void Activate()
        {
            _view.Damage.Title.Term = DamageTerm;
            _view.Info.InfoButton.clicked += OnInfoClicked;
            _model.Changed.OnCall += Draw;
            Draw();
        }

        // PORTED_RVA: 0x53061c4
        public void Deactivate()
        {
            _view.Info.InfoButton.clicked -= OnInfoClicked;
            _model.Changed.OnCall -= Draw;
        }

        // PORTED_RVA: 0x53062b4
        private void OnInfoClicked()
        {
            _manager.SoundManager.PlaySound(ClickSound);
            _model.ShowSidePanel(CompanionSidePanelTab.History);
        }

        // PORTED_RVA: 0x5305e78
        private void Draw()
        {
            if (!_model.TryGetCompanion(out CompanionDescription description, out CompanionViewDescription view))
            {
                return;
            }

            string companionId = description.Id;
            int level = _model.Companions.GetLevel(companionId);
            UiToolkitViewUtils.SetText(_view.Info.Name, LocalizationManager.GetTermTranslation(view.Name, true));
            UiToolkitViewUtils.SetText(_view.Info.Level, CompanionTexts.Level(level));
            UiToolkitViewUtils.SetText(_view.Damage.Value, ((int)Math.Round(_model.Companions.GetBaseDamage(companionId))).ToString(CultureInfo.InvariantCulture));
            int rank = _model.Companions.GetRank(companionId);
            UiToolkitViewUtils.SetText(_view.Info.Rank, rank.ToString(CultureInfo.InvariantCulture));
            CompanionStars.Draw(_view.Info.Stars, rank, description.MaxRank, _model.Companions.CanRankUp(companionId));
        }
    }
}
