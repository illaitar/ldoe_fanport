// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.SwitchCharacterButtonController
using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Extensions;
using I2.Loc;
using LdoeClient.Models.Battle;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class SwitchCharacterButtonController : UiPushButtonController
    {
        // PORTED_RVA: 0x4d0c1d8
        public override string KeyId => "switch_character_button";

        // PORTED_RVA: 0x4d0c218
        public override string InputActionId => "GlobalMap/SwitchCharacter";

        // PORTED_RVA: 0x4d0c258
        // PORTED_RVA: 0x4d0c260
        public SwitchCharacterButtonContainer SwitchCharacterButtonContainer { get; private set; }

        // PORTED_RVA: 0x4d0c268
        protected override void OnInit()
        {
            SwitchCharacterButtonContainer = (SwitchCharacterButtonContainer)Container;
            InitHighlight();
            IAppearanceModel appearanceModel = Manager.SyncGameManager.Models.UserModel.AppearanceModel;
            double gender = Manager.Player.Character.Stats["gender"].GetAmount();
            bool rightIsMale = appearanceModel.IsSkinSchemeSelected
                ? appearanceModel.SelectedSkinScheme.Id == "male"
                : (int)gender != 0;
            SetCharacterIcons((int)gender == 0, rightIsMale);

            Manager.SyncGameManager.Models.SquadBlockerModel.Blocked += OnBlocked;
            SwitchCharacterButtonContainer.Changed += OnButtonChanged;
            Enable(!Manager.SyncGameManager.Models.SquadBlockerModel.IsBlocked);
        }

        // PORTED_RVA: 0x4d0cc30
        private void OnBlocked(bool isBlocked)
        {
            Enable(!isBlocked);
        }

        // PORTED_RVA: 0x4d0cbb0
        private void Enable(bool isEnabled)
        {
            Container.Group.alpha = GetEnabledAlpha(isEnabled);
            Container.Group.blocksRaycasts = isEnabled;
            Container.Group.interactable = isEnabled;
        }

        // PORTED_RVA: 0x4d0cc3c
        protected override void OnUp(PointerEventData eventData)
        {
            base.OnUp(eventData);

            if (Manager.IsSyncScene || Manager.GameSceneManager.CurrentScene.View?.Id == "sync_global_map")
            {
                ShowConfirmDialog();
                return;
            }

            bool eventComplete = Manager.Player.BoolFlags["sync_event_complete"].IsActive;
            bool syncAvailable = Manager.Player.BoolFlags["sync_available"].IsActive;
            bool reachLevel = Manager.References.Requirements["player_reach_level_to_enter_sync"]
                .Requirement.Check(Manager.Player, Manager.EntityContext.Arguments);

            if (!eventComplete)
            {
                if (!syncAvailable && !reachLevel)
                {
                    ShowNeedLevelDialog();
                }
                else
                {
                    ShowNeedCompletedEventDialog();
                }

                return;
            }

            if (!Manager.SyncChecker.IsSyncAllow)
            {
                ShowNeedUpdateGameDialog();
                return;
            }

            if (!syncAvailable && !reachLevel)
            {
                ShowNeedLevelDialog();
                return;
            }

            ShowConfirmDialog();
        }

        // PORTED_RVA: 0x4d0d128
        private void ShowNeedUpdateGameDialog()
        {
            string caption = LocalizationManager.GetTermTranslation("ui_update_game_dialog_caption");
            string description = LocalizationManager.GetTermTranslation("ui_sync_update_game_dialog_message");
            ShowMessageNotifyDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<ShowMessageNotifyDialog>("show_message_notify");
            dialog.SetText(caption, description);
            dialog.Show();
        }

        // PORTED_RVA: 0x4d0d27c
        private void ShowNeedLevelDialog()
        {
            string caption = LocalizationManager.GetTermTranslation("sync_request_to_multiplayer_caption");
            int levelReq = Manager.References.ContentViews["enter_sync_level_data"].ParamsNode.GetInt("level_requirement");
            string description = string.Format(LocalizationManager.GetTermTranslation("sync_request_to_multiplayer_description"), levelReq);
            ShowMessageNotifyDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<ShowMessageNotifyDialog>("show_message_notify");
            dialog.SetText(caption, description);
            dialog.Show();
        }

        // PORTED_RVA: 0x4d0d48c
        private void ShowNeedCompletedEventDialog()
        {
            var mapLocation = Manager.Player.GlobalMapMovement.Events["sync_transition_event"].MapLocation;
            if (mapLocation == null)
            {
                string caption = LocalizationManager.GetTermTranslation("sync_request_to_multiplayer_caption");
                string description = LocalizationManager.GetTermTranslation("sync_compelete_multiplayer_event_description");
                ShowMessageNotifyDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<ShowMessageNotifyDialog>("show_message_notify");
                dialog.SetText(caption, description);
                dialog.Show();
                return;
            }

            var eventsList = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("sync_transition_event", mapLocation.Id)
            };
            EmergenceDialogBase emergence = Manager.ModelView.DialogsModel.OverlayDialogs.Get<EmergenceDialogBase>("emergence");
            emergence.Process(Manager.Player.GlobalMapMovement, SwitchCharacterButtonContainer.CameraDrag, eventsList);
            emergence.Show();
        }

        // PORTED_RVA: 0x4d0d018
        private void ShowConfirmDialog()
        {
            YesNoDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("yes_no");
            dialog.Setup("switch_characters_button_dialog");
            dialog.AddOnConfirm(OnDialogConfirmed);
            dialog.Show();
        }

        // PORTED_RVA: 0x4d0d8a4
        private void OnDialogConfirmed(bool confirmed)
        {
            if (!confirmed)
            {
                return;
            }

            SwitchCharacterButtonContainer.CharacterType type = SwitchCharacterButtonContainer.characterType;
            if (type == SwitchCharacterButtonContainer.CharacterType.Sync)
            {
                bool eventComplete = Manager.Player.BoolFlags["sync_event_complete"].IsActive;
                bool syncAvailable = Manager.Player.BoolFlags["sync_available"].IsActive;
                bool reachLevel = Manager.References.Requirements["player_reach_level_to_enter_sync"]
                    .Requirement.Check(Manager.Player, Manager.EntityContext.Arguments);
                if (!eventComplete || !syncAvailable || !reachLevel || !Manager.SyncChecker.IsSyncAllow)
                {
                    return;
                }

                if (string.IsNullOrEmpty(Manager.SyncGameManager.Models.UserModel.TagName))
                {
                    ShowRenameDialog();
                    return;
                }

                Manager.Player.Character.States["is_sync"].Activate(Manager.Player.Character);
                Manager.SyncGameManager.Senders.JoinDormitoryMessageSender.ClearCounter();
                Manager.LoadingScreensManager.SetSingleSyncSwitchScreen();
                Manager.GameSceneManager.SwitchLevel("sync_global_map");
            }
            else if (type == SwitchCharacterButtonContainer.CharacterType.Single)
            {
                Manager.Player.Character.States["is_sync"].Deactivate(Manager.Player.Character);
                LdoePlayerPrefs.SetInt("sync_has_left", 0);
                Manager.LoadingScreensManager.SetSingleSyncSwitchScreen();
                Manager.GameSceneManager.SwitchLevel("global_map");
            }
            else
            {
                throw new Exception("Unknown character type!");
            }
        }

        // PORTED_RVA: 0x4d0df48
        private void ShowRenameDialog()
        {
            Manager.ModalDialogsManager.SyncRenameDialog.Confirmed += OnRenameConfirmed;
            Manager.ModalDialogsManager.SyncRenameDialog.Show();
        }

        // PORTED_RVA: 0x4d0dfec
        private void OnRenameConfirmed(string name)
        {
            Manager.ModalDialogsManager.SyncRenameDialog.Confirmed -= OnRenameConfirmed;
            Manager.Player.Character.States["is_sync"].Activate(Manager.Player.Character);
            Manager.SyncGameManager.Senders.JoinDormitoryMessageSender.ClearCounter();
            Manager.LoadingScreensManager.SetSingleSyncSwitchScreen();
            Manager.GameSceneManager.SwitchLevel("sync_global_map");
        }

        // PORTED_RVA: 0x4d0c950
        private void InitHighlight()
        {
            if (SwitchCharacterButtonContainer.characterType == SwitchCharacterButtonContainer.CharacterType.Sync &&
                Manager.SyncChecker.IsSyncAllow &&
                Manager.Player.BoolFlags["sync_event_complete"].IsActive &&
                !Manager.Player.BoolFlags["sync_has_visited"].IsActive)
            {
                SwitchCharacterButtonContainer.EnableHighlight();
                return;
            }

            if (SwitchCharacterButtonContainer.characterType == SwitchCharacterButtonContainer.CharacterType.Single &&
                !LdoePlayerPrefs.HasKey("sync_has_left"))
            {
                SwitchCharacterButtonContainer.EnableHighlight();
            }
        }

        // PORTED_RVA: 0x4d0cb28
        private void SetCharacterIcons(bool leftIsMale, bool rightIsMale)
        {
            SwitchCharacterButtonContainer.maleLeft.SetSafeActive(leftIsMale);
            SwitchCharacterButtonContainer.femaleLeft.SetSafeActive(!leftIsMale);
            SwitchCharacterButtonContainer.maleRight.SetSafeActive(rightIsMale);
            SwitchCharacterButtonContainer.femaleRight.SetSafeActive(!rightIsMale);
        }

        // PORTED_RVA: 0x4d0e244
        private void OnButtonChanged(bool isEnabled)
        {
            if (isEnabled)
            {
                if (SwitchCharacterButtonContainer.IsHighlighted)
                {
                    SwitchCharacterButtonContainer.EnableHighlight();
                }

                return;
            }

            SwitchCharacterButtonContainer.highlightAnimation[SwitchCharacterButtonContainer.highlightAnimation.clip.name].normalizedTime = 0f;
        }

        // PORTED_RVA: 0x4d0e2b8
        protected override void OnDispose()
        {
            Manager.SyncGameManager.Models.SquadBlockerModel.Blocked -= OnBlocked;
            SwitchCharacterButtonContainer.Changed -= OnButtonChanged;
        }

        // PORTED_RVA: 0x4d0e494
        public SwitchCharacterButtonController()
        {
        }
    }
}
