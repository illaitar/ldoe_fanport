// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.EnterSyncHomeLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Resources;
using Framework.Legacy.Core.Value;
using I2.Loc;
using LdoeClient.Callbacks;
using LdoeClient.Controllers;
using LdoeClient.Models.Battle;
using Models.Model.BattleDescription;
using Models.Model.SkinGroup;
using Models.Model.SkinScheme;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class EnterSyncHomeLocationActionView : LocationActionView<EnterSyncHomeLocationAction, EnterSyncHomeLocationLocationActionViewDescription>
    {
        // PORTED_RVA: 0x4604934
        public EnterSyncHomeLocationActionView(GameManager manager, BattleController battleController, EnterSyncHomeLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x46049a4
        protected override void OnInit()
        {
            AddListeners();
            if (Manager.SyncChecker.IsSyncAllow)
            {
                EnterSyncLocation();
                return;
            }
            Action.Fail();
        }

        // PORTED_RVA: 0x46050ac
        private void EnterSyncLocation()
        {
            ShowLocationEnterViews();
            if (Manager.SyncGameManager.Models.UserModel.AppearanceModel.IsSkinSchemeSelected)
            {
                FindBattle();
            }
            else
            {
                SetAppearance();
            }
        }

        // PORTED_RVA: 0x46053f4
        private void SetAppearance()
        {
            IAppearanceModel appearanceModel = Manager.SyncGameManager.Models.UserModel.AppearanceModel;
            int schemeIndex = (int)Manager.Player.Resources[ViewDescription.GenderResourceId].GetAmount();
            if (schemeIndex < 0 || schemeIndex >= appearanceModel.Description.Schemes.Count)
            {
                schemeIndex = 0;
            }
            ISkinSchemeDescription scheme = appearanceModel.Description.Schemes[schemeIndex];
            IDictionary<string, IResource> characterStats = Manager.Player.Character.Stats;
            Dictionary<string, string> skins = new Dictionary<string, string>();
            foreach (KeyValuePair<string, string> kvp in ViewDescription.SkinGroupsStats)
            {
                int index = (int)characterStats[kvp.Value].GetAmount();
                int emptyOffset = ViewDescription.EmptySkinGroups.IndexOf(kvp.Key) != -1 ? 1 : 0;
                ISkinGroupDescription group = scheme.Groups[kvp.Key];
                index += emptyOffset;
                if (index >= group.Skins.Count)
                {
                    index = group.Skins.Count - 1;
                }
                skins.Add(kvp.Key, group.Skins[index].Id);
            }
            Manager.SyncGameManager.Senders.SetAppearanceMessageSender.Send(scheme.Id, skins, new SimpleCallbacks(SetAppearanceCompleted, SetAppearanceFailed));
        }

        // PORTED_RVA: 0x46063c4
        private void SetAppearanceCompleted(IValue value)
        {
            FindBattle();
        }

        // PORTED_RVA: 0x46063c8
        private void SetAppearanceFailed(IValue value)
        {
            RemoveListeners();
            HideLocationEnterViews();
            ShowSyncAllowDialog("sync_dialog_error_title", "sync_pls_try_again_later");
        }

        // PORTED_RVA: 0x46063c0
        private void ConnectToBattle()
        {
            FindBattle();
        }

        // PORTED_RVA: 0x4606c98
        private void FindBattle()
        {
            Manager.SyncGameManager.Models.FindBattleModel.FindStart(FindBattleType.Default);
        }

        // PORTED_RVA: 0x4606dcc
        private void OnFindFail(IValue value)
        {
            RemoveListeners();
            HideLocationEnterViews();
            string reason = value != null ? value.AsString() : null;
            string bodyTerm = reason == "already_requesting"
                ? "sync_already_requesting_error_name"
                : reason == "already_have_room"
                    ? "sync_already_have_room_error_name"
                    : reason == "same_battle"
                        ? "sync_same_battle_error_name"
                        : reason == "in_party"
                            ? "sync_in_party_error_name"
                            : reason == "busy"
                                ? "sync_service_are_busy_error_name"
                                : "sync_pls_try_again_later";
            ShowSyncAllowDialog("sync_dialog_error_title", bodyTerm);
        }

        // PORTED_RVA: 0x460700c
        private void OnNotifyDialogClosed(bool result)
        {
            Action.Fail();
        }

        // PORTED_RVA: 0x4607024
        private void CompleteActionAck()
        {
            Action.Ack();
        }

        // PORTED_RVA: 0x460703c
        private void OnBattleSessionRun()
        {
            Action.Ack();
        }

        // PORTED_RVA: 0x4604a7c
        private void AddListeners()
        {
            RemoveListeners();
            ISyncModels models = Manager.SyncGameManager.Models;
            models.FindBattleModel.SearchingBattleChanged += UserBattleModelOnSearchingBattleChanged;
            models.UserModel.CurrentRoomField.ValueChanged += CurrentRoomChanged;
            models.UserBattleModel.RoomChanged += RoomChanged;
            models.BattleSessionModel.NewBattleSessionStarted += OnBattleSessionRun;
            models.FindBattleModel.FindFailed += OnFindFail;
        }

        // PORTED_RVA: 0x4606440
        private void RemoveListeners()
        {
            ISyncModels models = Manager.SyncGameManager.Models;
            models.FindBattleModel.SearchingBattleChanged -= UserBattleModelOnSearchingBattleChanged;
            models.UserModel.CurrentRoomField.ValueChanged -= CurrentRoomChanged;
            models.UserBattleModel.RoomChanged -= RoomChanged;
            models.BattleSessionModel.NewBattleSessionStarted -= OnBattleSessionRun;
            models.FindBattleModel.FindFailed -= OnFindFail;
        }

        // PORTED_RVA: 0x4607054
        private bool IsLocationEnterInProgress()
        {
            ISyncModels models = Manager.SyncGameManager.Models;
            if (models.UserModel.CurrentRoom != null)
            {
                return true;
            }
            if (models.UserBattleModel.Room != null)
            {
                return true;
            }
            return models.FindBattleModel.FieldSearchBattle != null;
        }

        // PORTED_RVA: 0x4607348
        private void UpdateLocationEnterView()
        {
            if (!IsLocationEnterInProgress())
            {
                Action.Fail();
            }
        }

        // PORTED_RVA: 0x4605290
        private void ShowLocationEnterViews()
        {
            ShowMessageNotifyDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<ShowMessageNotifyDialog>("sync_start_battle");
            string header = LocalizationManager.GetTermTranslation("sync_clan_base_check_before_load");
            string body = LocalizationManager.GetTermTranslation("sync_clan_base_check_before_load_discription");
            dialog.SetText(header, body);
            dialog.Show();
            dialog.DisableNativeClose();
        }

        // PORTED_RVA: 0x4606a68
        private void HideLocationEnterViews()
        {
            Manager.ModelView.DialogsModel.OverlayDialogs.Hide("sync_start_battle");
        }

        // PORTED_RVA: 0x4606b08
        private void ShowSyncAllowDialog(string headerTerm, string bodyTerm)
        {
            ShowMessageNotifyDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<ShowMessageNotifyDialog>("show_message_notify");
            string header = LocalizationManager.GetTermTranslation(headerTerm);
            string body = LocalizationManager.GetTermTranslation(bodyTerm);
            dialog.SetText(header, body);
            dialog.AddOnConfirm(OnNotifyDialogClosed);
            dialog.Show();
        }

        // PORTED_RVA: 0x4607378
        private void UserBattleModelOnSearchingBattleChanged(IBattleDescription battleDescription)
        {
            UpdateLocationEnterView();
        }

        // PORTED_RVA: 0x460737c
        private void CurrentRoomChanged(string entity, string oldValue, string newValue)
        {
            UpdateLocationEnterView();
        }

        // PORTED_RVA: 0x4607380
        private void RoomChanged(string newValue)
        {
            UpdateLocationEnterView();
        }

        // PORTED_RVA: 0x4607384
        protected override void OnActionComplete(ILocationAction action)
        {
            HideLocationEnterViews();
        }

        // PORTED_RVA: 0x4607388
        protected override void OnDispose()
        {
            base.OnDispose();
            RemoveListeners();
        }
    }
}
