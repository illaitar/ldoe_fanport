// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionCloseController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Common.ReactCore;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal sealed class CompanionCloseController : IController
    {
        private const string ClickSound = "sounds_interface_main_click";
        private const string CloseTerm = "ui_close_button";
        private const string BackTerm = "ui_mercenary_dialog_back_btn";
        private readonly GameManager _manager;
        private readonly CompanionDialogModel _model;
        private readonly CompanionDialogContainer _view;

        // PORTED_RVA: 0x5300550
        public CompanionCloseController(GameManager manager, CompanionDialogModel model, CompanionDialogContainer view)
        {
            _manager = manager;
            _model = model;
            _view = view;
        }

        // PORTED_RVA: 0x53005b0
        public void Activate()
        {
            _view.CloseButton.clicked += OnCloseClicked;
            _model.Escape.OnCall += Close;
            _model.UpgradeChanged.OnCall += Draw;
            Draw();
        }

        // PORTED_RVA: 0x5300888
        public void Deactivate()
        {
            _view.CloseButton.clicked -= OnCloseClicked;
            _model.Escape.OnCall -= Close;
            _model.UpgradeChanged.OnCall -= Draw;
        }

        // PORTED_RVA: 0x5300a2c
        private void OnCloseClicked()
        {
            _manager.SoundManager.PlaySound(ClickSound);
            Close();
        }

        // PORTED_RVA: 0x5300a90
        private void Close()
        {
            if (_model.IsUpgrading)
            {
                _model.StopUpgrade();
                return;
            }

            _model.Hide();
        }

        // PORTED_RVA: 0x5300804
        private void Draw()
        {
            _view.CloseButtonText.Term = _model.IsUpgrading ? BackTerm : CloseTerm;
        }
    }
}
