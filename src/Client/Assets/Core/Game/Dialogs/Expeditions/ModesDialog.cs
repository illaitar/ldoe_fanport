// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ModesDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Models.Model.Battler.BattlerData;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class ModesDialog : DialogController
    {
        [SerializeField]
        private ModesContainer _container;
        private ModesDescription _description;
        private IBattlerModel _battlerModel;

        // PORTED_RVA: 0x519864c
        public override string DialogId => "modes_dialog";

        // PORTED_RVA: 0x519868c
        protected override void OnInit()
        {
            _description = Manager.References.Modes;
            _battlerModel = Manager.Player.Context.SyncModels.UserEntities.UserEntity.BattlerModel;
            _container.ExpeditionsPanel.Init(Manager, _description.Expeditions, _container.MercenariesButton);
            _container.MercenariesPanel.Init(Manager, _description.Expeditions.MercenariesPanelDescription);
            _container.SetExpeditionLabel(_description.Expeditions.ExpeditionsLabelTerm);
            _container.SetExpeditionDescription(_description.Expeditions.ExpeditionsDescriptionTerm);
            var timerInfo = _battlerModel.GetTimerInfo();
            _container.SetExpeditionTimer(timerInfo.Item1, timerInfo.Item2);
            _container.CloseButton.onClick.AddListener(CloseDialog);
            _container.ExpeditionButton.onClick.AddListener(OnExpeditionButtonClick);
            _container.ExpeditionCloseButton.onClick.AddListener(OnExpeditionCloseButtonClick);
            _container.MercenariesButton.onClick.AddListener(OnMercenariesButtonClick);
            _container.MercenariesCloseButton.onClick.AddListener(OnMercenariesCloseButtonClick);
        }

        // PORTED_RVA: 0x5198b84
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x5198b9c
        protected override void OnShow()
        {
            _container.SetActive(true);
            _container.PlayAppearAnimations();
            Manager.Player.BattlerBattlerMissionModels.SyncMissionsRewards();
            _description.OnShowReward.Award(Manager.Player, Manager.EntityContext.Arguments);
            Manager.ModelView.SecondsRate.OnTick += OnSecondRateTick;
        }

        // PORTED_RVA: 0x5198d44
        private void OnSecondRateTick()
        {
            var timerInfo = _battlerModel.GetTimerInfo();
            _container.SetExpeditionTimer(timerInfo.Item1, timerInfo.Item2);
        }

        // PORTED_RVA: 0x5198e00
        private void OnExpeditionButtonClick()
        {
            SwitchPanels(1);
        }

        // PORTED_RVA: 0x5198fa4
        private void OnExpeditionCloseButtonClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            SwitchPanels(0);
        }

        // PORTED_RVA: 0x519900c
        private void OnMercenariesButtonClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            SwitchPanels(2);
        }

        // PORTED_RVA: 0x5199074
        private void OnMercenariesCloseButtonClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            SwitchPanels(1);
        }

        // PORTED_RVA: 0x5198e08
        private void SwitchPanels(int state)
        {
            if (state == 2)
            {
                ExpeditionDescription expeditionDesc = _description.Expeditions.Expeditions[_container.ExpeditionsPanel.CurrentExpeditionIndex];
                string currentMissionId = expeditionDesc.GetCurrentMissionId(_battlerModel);
                if (expeditionDesc.IsLastMissionsCompleted(_battlerModel))
                {
                    return;
                }

                _container.SetDialogState(2);
                _container.MercenariesPanel.Show(currentMissionId);
                _container.ExpeditionsPanel.Hide();
            }
            else if (state == 1)
            {
                _container.SetDialogState(1);
                _container.ExpeditionsPanel.Show();
                _container.MercenariesPanel.Hide();
            }
            else if (state == 0)
            {
                _container.InstantlySetFullAlpha();
                _container.SetDialogState(0);
                _container.ExpeditionsPanel.Hide();
                _container.MercenariesPanel.Hide();
            }
        }

        // PORTED_RVA: 0x51990dc
        protected override void OnHide()
        {
            _container.SetActive(false);
            Manager.ModelView.SecondsRate.OnTick -= OnSecondRateTick;
        }

        // PORTED_RVA: 0x519918c
        protected override void OnNativeReturn()
        {
        }

        // PORTED_RVA: 0x5199190
        protected override void OnDispose()
        {
            Manager.ModelView.SecondsRate.OnTick -= OnSecondRateTick;
            _container.CloseButton.onClick.RemoveListener(CloseDialog);
            _container.ExpeditionButton.onClick.RemoveListener(OnExpeditionButtonClick);
            _container.ExpeditionCloseButton.onClick.RemoveListener(OnExpeditionCloseButtonClick);
            _container.MercenariesButton.onClick.RemoveListener(OnMercenariesButtonClick);
            _container.MercenariesCloseButton.onClick.RemoveListener(OnMercenariesCloseButtonClick);
            _container.ExpeditionsPanel.Dispose();
            _container.MercenariesPanel.Dispose();
        }

        // PORTED_RVA: 0x5199434
        public ModesDialog()
        {
        }
    }
}
