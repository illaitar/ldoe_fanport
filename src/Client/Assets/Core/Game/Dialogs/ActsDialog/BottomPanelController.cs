// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.BottomPanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.ActsDialog.Core;
using LdoeClient.Utils;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public class BottomPanelController : BaseCoreController
    {
        private readonly ActsAndBunkersModel _model;
        private readonly IDictionary<ButtonView, IPanelModel> _buttonsModelsAssociation;
        private readonly ActsPanelModel _actsPanelModel;

        // PORTED_RVA: 0x52da9a4
        public BottomPanelController(BottomPanelContainer container, ActsAndBunkersModel model)
        {
            _model = model;
            _actsPanelModel = model.ActModel;
            _buttonsModelsAssociation = new Dictionary<ButtonView, IPanelModel>
            {
                { container.ActsButton, model.ActModel },
                { container.BunkersButton, model.BunkersModel }
            };
        }

        // PORTED_RVA: 0x52daab8
        protected override void OnActivate()
        {
            Attach();
            foreach (KeyValuePair<ButtonView, IPanelModel> pair in _buttonsModelsAssociation)
            {
                pair.Value.IsPanelInDefaultState = true;
            }

            UpdateButtonsStates(_model.SelectionPanel.Item);
        }

        // PORTED_RVA: 0x52db754
        private void OnButtonClicked(ButtonView button)
        {
            IPanelModel panel = _buttonsModelsAssociation[button];
            _model.SelectionPanel.Item = panel;
            panel.IsPanelInDefaultState = true;
        }

        // PORTED_RVA: 0x52db8a8
        private void OnSelected(Selection<IPanelModel> self, IPanelModel oldItem, IPanelModel newItem)
        {
            if (newItem != null)
            {
                UpdateButtonsStates(newItem);
            }
        }

        // PORTED_RVA: 0x52db8c0
        private void OnModelUpdated(IPanelModel panelModel)
        {
            if (_model.SelectionPanel.Item != null)
            {
                UpdateButtonsStates(_model.SelectionPanel.Item);
            }
        }

        // PORTED_RVA: 0x52db340
        private void UpdateButtonsStates(IPanelModel selectedButton)
        {
            if (selectedButton == null)
            {
                return;
            }

            foreach (KeyValuePair<ButtonView, IPanelModel> pair in _buttonsModelsAssociation)
            {
                int state = pair.Value == selectedButton
                    ? (selectedButton.IsPanelInDefaultState ? 1 : 2)
                    : 0;
                if (!pair.Value.IsInit)
                {
                    state = 3;
                }

                pair.Key.SetState(state);
                UpdateNotifyCount(pair, state);
            }
        }

        // PORTED_RVA: 0x52db9c0
        private static void UpdateNotifyCount(KeyValuePair<ButtonView, IPanelModel> button, int buttonState)
        {
            int count = button.Value.GetCountNotify();
            if (buttonState == 1 && count > 0)
            {
                button.Key.ShowNotify(count);
            }
            else
            {
                button.Key.HideNotify();
            }
        }

        // PORTED_RVA: 0x52dae7c
        private void Attach()
        {
            foreach (KeyValuePair<ButtonView, IPanelModel> pair in _buttonsModelsAssociation)
            {
                pair.Key.Clicked += OnButtonClicked;
                pair.Value.ModelUpdated += OnModelUpdated;
            }

            _actsPanelModel.PremiumUnlocked += OnPremiumUnlocked;
            _model.SelectionPanel.Selected += OnSelected;
        }

        // PORTED_RVA: 0x52dbbdc
        private void Detach()
        {
            foreach (KeyValuePair<ButtonView, IPanelModel> pair in _buttonsModelsAssociation)
            {
                pair.Key.Clicked -= OnButtonClicked;
                pair.Value.ModelUpdated -= OnModelUpdated;
            }

            _actsPanelModel.PremiumUnlocked -= OnPremiumUnlocked;
            _model.SelectionPanel.Selected -= OnSelected;
        }

        // PORTED_RVA: 0x52dc150
        private void OnPremiumUnlocked()
        {
            if (_model.SelectionPanel.Item != null)
            {
                UpdateButtonsStates(_model.SelectionPanel.Item);
            }
        }

        // PORTED_RVA: 0x52dc1a4
        protected override void OnDeactivate()
        {
            Detach();
        }
    }
}
