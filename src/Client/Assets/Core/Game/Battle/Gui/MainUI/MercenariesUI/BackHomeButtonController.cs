// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI.BackHomeButtonController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager;
using Assets.Core.Models.NewMercenaries.Battler;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI
{
    public class BackHomeButtonController : ControllerBase
    {
        [SerializeField]
        private Button _backHomeButton;
        private GameManager _manager;
        private MercenariesMainUiDescription _description;

        // PORTED_RVA: 0x4cf4674
        public void Init(GameManager manager, MercenariesMainUiDescription description)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _description = description;
            _backHomeButton.onClick.AddListener(OnHomeButtonClicked);
        }

        // PORTED_RVA: 0x4cf475c
        private void OnHomeButtonClicked()
        {
            YesNoDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("yes_no");
            dialog.Setup(_description.YesNoContentId);
            dialog.AddOnConfirm(OnConfirmButtonClicked);
            dialog.Show();
        }

        // PORTED_RVA: 0x4cf4864
        private void OnConfirmButtonClicked(bool isUserAgree)
        {
            if (!isUserAgree)
            {
                return;
            }

            _description.ConfirmBackToHomeReward.Award(_manager.Player, _manager.EntityContext.Arguments);
            string lastStartedMission = _manager.Player.Context.SyncContext.SyncGameManager.Models.UserEntities.UserEntity.BattlerModel.LastStartedMission;
            BattlerMissionDescription missionDescription = _manager.References.BattlerMissions[lastStartedMission];
            _manager.Player.BattlerBattlerMissionModels.AwardLeaveMission(missionDescription);
        }

        // PORTED_RVA: 0x4cf4bd8
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _backHomeButton.onClick.RemoveListener(OnHomeButtonClicked);
        }

        // PORTED_RVA: 0x4cf4c88
        public BackHomeButtonController()
        {
        }
    }
}
