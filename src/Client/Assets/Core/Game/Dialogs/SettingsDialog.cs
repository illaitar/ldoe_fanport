// PORTED_CLASS: Assets.Core.Game.Dialogs.SettingsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Assets.Core.Any;
using Assets.Core.Game.Battle.Location.SunLight;
using Assets.Core.Game.Dialogs.Auth;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.News;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs
{
    public sealed class SettingsDialog : DialogController, ICancelHandler, IEventSystemHandler
    {
        public SettingsDialogContainer Container;
        private readonly NewsInfoLoader _newsInfoLoader;
        private string _licenseURL;
        private double _fpsShowButtonClickTime;
        private bool _newsActive;
        private SettingsSocialButtonsController _socialButtonsController;
        private KefirIdConnectController _kefirIdConnectController;
        private SettingsDialogDescription _description;
        private SupportButtonController _supportButtonController;
        private List<string> _dropdownLanguages;

        // PORTED_RVA: 0x4d30cb4
        public override string DialogId => "settings";

        // PORTED_RVA: 0x4d30cf4
        protected override void OnInit()
        {
            Container.GooglePlayButtonGo.SetSafeActive(false);
            Container.GCButtonGo.SetSafeActive(false);
            Container.HuaweiButtonGo.SetSafeActive(false);
            Container.UIDLabel.enabled = true;
            Container.UIDLabel.text = string.Empty;
            _description = new SettingsDialogDescription(string.Empty, DialogDescription.Params);
            _supportButtonController = new SupportButtonController(Manager, Container.SupportButtonContainer);
            _supportButtonController.Activate();
            Container.CancelButton.onClick.AddListener(CloseDialog);
            Container.UIDButton.onClick.AddListener(OnUIDButtonClick);
            Container.LicenseButton.onClick.AddListener(OnLicenseButtonClick);
            Container.TermsAndPrivacyButton.onClick.AddListener(OnTermsAndPrivacyClick);
            Container.MusicToggle.Button.onClick.AddListener(OnMusicChange);
            Container.SoundToggle.Button.onClick.AddListener(OnSoundChange);
            Container.QualityToggle.Init(Manager.QualityChanged.Item, SceneController);
            Container.QualityToggle.ChangeState += OnQualityChange;
            Container.BikeControlsSettingsController.Init(Manager, SceneController);
            _licenseURL = Manager.BaseRawData.GetNode("license").GetNode(Platform.CurrentName).GetString("url", "");
            _dropdownLanguages = LocalizationManager.GetAllLanguages();
            List<string> list = new List<string>(_dropdownLanguages.Count);
            for (int i = 0; i < _dropdownLanguages.Count; i++)
            {
                list.Add(GetLocalizeDropDownStr(_dropdownLanguages[i]));
            }
            Container.Dropdown.AddOptions(list);
            Container.Dropdown.value = _dropdownLanguages.IndexOf(LocalizationManager.CurrentLanguage);
            Container.Dropdown.onValueChanged.AddListener(OnDropdownChanged);
            Container.Dropdown.OnDropdownShown += DropdownOnShown;
            _socialButtonsController = new SettingsSocialButtonsController(Manager, Container, _description);
            _socialButtonsController.Activate();
            Container.KeyboardSettingsDoubleToggle.Init(!Manager.InputController.ExternalInputPreferred ? 1 : 0, SceneController);
            Container.KeyboardSettingsDoubleToggle.ChangeState += OnExternalInputSettingEnabled;
            Manager.InputController.KeyboardEnabled += OnKeyboardEnabled;
            Container.NotificationsButton.onClick.AddListener(OnNotificationsButtonClick);
            // LDOE_PATCH: hide third-party Kefir/online/social/legal leaf buttons in standalone offline Settings
            // (NOTE: never hide Container.SocialButtonsState.gameObject — it lives on the main Content panel!)
            _newsActive = false;
            Container.NewsButton.onClick.AddListener(OnNewsButtonClick);
            HideOfflineOnlyButtons();
            if (Container.Recording != null)
            {
                Container.Recording.Init(Manager);
            }
            Localize();
            InitFpsToggle();
            _newsInfoLoader.OnSuccess += NewsInfoLoaderOnSuccess;
            _kefirIdConnectController = new KefirIdConnectController(Container, Manager);
            _kefirIdConnectController.Init();
            HideOfflineOnlyButtons();
        }

        // LDOE_PATCH: keep dead online/social/legal/Kefir leaf buttons hidden without touching Content root
        private void HideOfflineOnlyButtons()
        {
            Container.GooglePlayButtonGo.SetSafeActive(false);
            Container.GCButtonGo.SetSafeActive(false);
            Container.HuaweiButtonGo.SetSafeActive(false);
            Container.NewsButtonGo.SetSafeActive(false);
            if (Container.LicenseButton != null) Container.LicenseButton.gameObject.SetActive(false);
            if (Container.TermsAndPrivacyButton != null) Container.TermsAndPrivacyButton.gameObject.SetActive(false);
            if (Container.NotificationsButton != null) Container.NotificationsButton.gameObject.SetActive(false);
            if (Container.UIDButton != null) Container.UIDButton.gameObject.SetActive(false);
            if (Container.DiscordButton != null) Container.DiscordButton.gameObject.SetActive(false);
            if (Container.VkontakteButton != null) Container.VkontakteButton.gameObject.SetActive(false);
            if (Container.FacebookButton != null) Container.FacebookButton.gameObject.SetActive(false);
            if (Container.DevBlogButton != null) Container.DevBlogButton.gameObject.SetActive(false);
            if (Container.SupportButtonContainer != null) Container.SupportButtonContainer.gameObject.SetActive(false);
            if (Container.KefirIdButton != null) Container.KefirIdButton.gameObject.SetActive(false);
            if (Container.KefirIdLogoutButton != null) Container.KefirIdLogoutButton.gameObject.SetActive(false);
            if (Container.KefirIdRewardSticker != null) Container.KefirIdRewardSticker.SetActive(false);
            if (Container.KefirIdRewardStickerButton != null) Container.KefirIdRewardStickerButton.gameObject.SetActive(false);
            if (Container.Recording != null) Container.Recording.gameObject.SetActive(false);
            Transform mainPanel = Container.QualityToggle != null ? Container.QualityToggle.transform.parent?.parent : null;
            if (mainPanel != null)
            {
                Transform priv = mainPanel.Find("PrivacyButton");
                if (priv != null) priv.gameObject.SetActive(false);
                Transform sticker = mainPanel.Find("StickerButton");
                if (sticker != null) sticker.gameObject.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4d31eb4
        private void DropdownOnShown(object sender, EventArgs e)
        {
            ScrollToSelected();
        }

        // PORTED_RVA: 0x4d31f60
        private void NewsInfoLoaderOnSuccess(RemoteNewsData remoteNewsData)
        {
            var notViewedNews = remoteNewsData.GetNotViewedNews(Manager);
            Container.NewsNotification.SetActive(notViewedNews.Count > 0);
        }

        // PORTED_RVA: 0x4d31fdc
        protected override GameObject GetRoot()
        {
            return Container.Root;
        }

        // PORTED_RVA: 0x4d31ff4
        private void OnTermsAndPrivacyClick()
        {
            Manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("terms_and_privacy"));
        }

        // PORTED_RVA: 0x4d31bd8
        private static string GetLocalizeDropDownStr(string str)
        {
            return LocalizationManager.GetTermTranslation(str);
        }

        // PORTED_RVA: 0x4d320bc
        private void OnNewsButtonClick()
        {
            var newsDialog = Manager.ModalDialogsManager.NewsDialog;
            if (!newsDialog.IsShow)
            {
                newsDialog.SetActiveShopButtons(!Manager.Player.Character.States["is_sync"].Activated);
                newsDialog.Show();
                Container.NewsNotification.SetActive(false);
                Manager.AnalyticsManager.CustomTrack(true, true, "news_group", "click", string.Empty, 1, string.Empty);
            }
        }

        // PORTED_RVA: 0x4d32294
        private void OnDropdownChanged(int option)
        {
            LocalizationManager.CurrentLanguage = _dropdownLanguages[option];
            Manager.SyncGameManager.Models?.UpdateClanRegion(LocalizationManager.CurrentLanguageCode);
        }

        // PORTED_RVA: 0x4d31eb8
        private async void ScrollToSelected()
        {
            await Task.Yield();
            Scrollbar verticalScrollbar = Container.Dropdown.GetComponentInChildren<ScrollRect>().verticalScrollbar;
            float num = (float)Container.Dropdown.value / (float)(Container.Dropdown.options.Count - 1);
            verticalScrollbar.value = Mathf.Max(0.001f, verticalScrollbar.direction != Scrollbar.Direction.TopToBottom ? 1f - num : num);
        }

        // PORTED_RVA: 0x4d32340
        protected override void Localize()
        {
            // LDOE_PATCH: display offline mode instead of online server name
            if (Container.ServerNameLabel != null)
            {
                Container.ServerNameLabel.text = "Offline";
            }
        }

        // PORTED_RVA: 0x4d31cb8
        private void InitFpsToggle()
        {
            bool devMode = Manager.ConnectionInfo.Force30Fps;
            if (!devMode)
            {
                Container.FpsToggleShowButton.AddOnTapAction(OnFpsToggleShowButtonClick);
                Container.FpsToggle.ChangeState += OnFpsChange;
                int targetFrameRate = Application.targetFrameRate;
                Container.FpsToggle.Init(targetFrameRate < 60 ? 1 : 0, SceneController);
            }
            Container.FpsButtonGo.SetActive(!devMode);
        }

        // PORTED_RVA: 0x4d32624
        private void OnLicenseButtonClick()
        {
            Application.OpenURL(_licenseURL);
        }

        // PORTED_RVA: 0x4d32680
        private void OnUIDButtonClick()
        {
            string text = "ws:" + Manager.GameSessionManager.UidSocket;
            UniClipboard.SetText(Manager.GameSessionManager.UidSocket);
            Container.UIDLabel.text = text;
        }

        // PORTED_RVA: 0x4d32804
        protected override void OnShow()
        {
            Container.Root.SetActive(true);
            Container.Dropdown.Hide();
            Container.BikeControlsSettingsController.Dispose();
            Container.BikeControlsSettingsController.Init(Manager, SceneController);
            Container.Dropdown.value = _dropdownLanguages.IndexOf(LocalizationManager.CurrentLanguage);
            Container.QualityToggle.SetCurrentState(Manager.QualityChanged.Item);
            Container.KeyboardSettingsDoubleToggle.SetCurrentState(!Manager.InputController.ExternalInputPreferred ? 1 : 0);
            OnKeyboardEnabled(Manager.InputController.IsKeyboardEnabled);
            Container.MusicToggle.ChangeState(Manager.SoundManager.IsMuteBattle);
            Container.SoundToggle.ChangeState(Manager.SoundManager.IsMute);
            Container.StatesLabel.text = string.Empty;
            _supportButtonController.UpdateNotificationVisibility();
            if (Container.Recording != null)
            {
                Container.Recording.UpdateButtons();
            }
            if (_newsActive)
            {
                _newsInfoLoader.Load();
            }
            _kefirIdConnectController.OnShow();
            // LDOE_PATCH: re-hide offline-only buttons after KefirId/Social controllers run
            HideOfflineOnlyButtons();
            Manager.AnalyticsManager.CustomTrack(true, true, "settings", "open", DialogId, 1, string.Empty);
        }

        // PORTED_RVA: 0x4d32c48
        private void OnNotificationsButtonClick()
        {
            Manager.ModelView.DialogsModel.OverlayDialogs.Get("notifications").Show();
        }

        // PORTED_RVA: 0x4d32b68
        private void OnKeyboardEnabled(bool founded)
        {
            Container.KeyboardControlPanelGo.SetActive(founded);
        }

        // PORTED_RVA: 0x4d32d2c
        private void OnExternalInputSettingEnabled(int state)
        {
            Manager.InputController.SetExternalControlDeviceEnable(state == 0);
            SetChangedLabel();
        }

        // PORTED_RVA: 0x4d32e58
        private void OnFpsToggleShowButtonClick(PointerEventData eventData, bool state)
        {
            if (Container.FpsButtonGo.activeSelf || SystemRequirementHelper.GetDeviceType() == 0)
            {
                return;
            }
            if (!state)
            {
                if (Manager.TsNow.Now - _fpsShowButtonClickTime > 5.0)
                {
                    Container.FpsButtonGo.SetActive(true);
                }
            }
            else
            {
                _fpsShowButtonClickTime = Manager.TsNow.Now;
            }
        }

        // PORTED_RVA: 0x4d32ff0
        private void OnFpsChange(int state)
        {
            if (state == 0)
            {
                var yesNoDialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("yes_no");
                yesNoDialog.Setup("ui_hard_mode_dialog_caption", "60_fps_option_description", "ui_confirm_button", true);
                yesNoDialog.AddOnConfirm(OnCloseFpsNotificationDialog);
                yesNoDialog.Show();
                return;
            }
            SetTargetFrameRate(state);
            Manager.AnalyticsManager.Set60Fps("off", SystemRequirementHelper.GetAutoQualityLevel());
            LdoePlayerPrefs.SetInt("fps", 30);
            LdoePlayerPrefs.Save();
        }

        // PORTED_RVA: 0x4d331d8
        private void SetTargetFrameRate(int state)
        {
            int highFps = SystemRequirementHelper.GetDeviceDefaultFps(Manager.Player, Manager.References);
            if (highFps < 60) highFps = 60;
            Application.targetFrameRate = state == 0 ? (Manager.ConnectionInfo.Force30Fps ? 30 : highFps) : 30;
            SetChangedLabel();
        }

        // PORTED_RVA: 0x4d33274
        private void OnCloseFpsNotificationDialog(bool userIsAgree)
        {
            if (!userIsAgree)
            {
                Container.FpsToggle.SetCurrentState(1);
                LdoePlayerPrefs.SetInt("fps", 30);
            }
            else
            {
                int highFps = SystemRequirementHelper.GetDeviceDefaultFps(Manager.Player, Manager.References);
                if (highFps < 60) highFps = 60;
                Application.targetFrameRate = Manager.ConnectionInfo.Force30Fps ? 30 : highFps;
                LdoePlayerPrefs.SetInt("fps", Application.targetFrameRate);
                Manager.AnalyticsManager.Set60Fps("on", SystemRequirementHelper.GetAutoQualityLevel());
            }
            SetChangedLabel();
            LdoePlayerPrefs.Save();
        }

        // PORTED_RVA: 0x4d33404
        protected override void OnHide()
        {
            Container.Dropdown.Hide();
            Container.Root.SetActive(false);
            _newsInfoLoader.Dispose();
        }

        // PORTED_RVA: 0x4d33458
        private void OnMusicChange()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            bool flag = !Manager.SoundManager.IsMuteBattle;
            LdoePlayerPrefs.SetInt("music_mute", flag ? 1 : 0);
            Container.MusicToggle.ChangeState(flag);
            Manager.SoundManager.SetMusicMute(flag);
            SetChangedLabel();
        }

        // PORTED_RVA: 0x4d33568
        private void OnSoundChange()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            bool flag = !Manager.SoundManager.IsMute;
            LdoePlayerPrefs.SetInt("mute", flag ? 1 : 0);
            Container.SoundToggle.ChangeState(flag);
            Manager.SoundManager.SetSoundMute(flag);
            SetChangedLabel();
        }

        // PORTED_RVA: 0x4d32d68
        private void SetChangedLabel()
        {
            Container.StatesLabel.text = LocalizationManager.GetTermTranslation("ui_settings_changed");
            Container.AlphaAnimation.StopAndReset();
            Container.AlphaAnimation.Play();
        }

        // PORTED_RVA: 0x4d33678
        private void OnQualityChange(GraphicsQuality tripleToggleStates)
        {
            Manager.GraphicsQualityController.SetQuality(tripleToggleStates);
            SetChangedLabel();
        }

        // PORTED_RVA: 0x4d336a8
        public void OnCancel(BaseEventData eventData)
        {
            OnNativeReturn();
        }

        // PORTED_RVA: 0x4d336b0
        protected override void OnNativeReturn()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x4d336b8
        private void DisposeFpsToggle()
        {
            Container.FpsToggleShowButton.RemoveOnTapAction(OnFpsToggleShowButtonClick);
            Container.FpsToggle.ChangeState -= OnFpsChange;
            Container.FpsToggle.Dispose();
        }

        // PORTED_RVA: 0x4d33824
        private static void Log(string text)
        {
        }

        // PORTED_RVA: 0x4d33828
        protected override void OnDispose()
        {
            Container.QualityToggle.ChangeState -= OnQualityChange;
            Container.QualityToggle.Dispose();
            _supportButtonController.Deactivate();
            _socialButtonsController.Deactivate();
            Container.MusicToggle.Button.onClick.RemoveListener(OnMusicChange);
            Container.SoundToggle.Button.onClick.RemoveListener(OnSoundChange);
            Container.CancelButton.onClick.RemoveListener(CloseDialog);
            Container.UIDButton.onClick.RemoveListener(OnUIDButtonClick);
            Container.LicenseButton.onClick.RemoveListener(OnLicenseButtonClick);
            Container.TermsAndPrivacyButton.onClick.RemoveListener(OnTermsAndPrivacyClick);
            Container.KeyboardSettingsDoubleToggle.ChangeState -= OnExternalInputSettingEnabled;
            Container.KeyboardSettingsDoubleToggle.Dispose();
            Container.BikeControlsSettingsController.Dispose();
            DisposeFpsToggle();
            Container.NotificationsButton.onClick.RemoveListener(OnNotificationsButtonClick);
            Manager.InputController.KeyboardEnabled -= OnKeyboardEnabled;
            Container.Dropdown.onValueChanged.RemoveListener(OnDropdownChanged);
            Container.Dropdown.OnDropdownShown -= DropdownOnShown;
            if (Container.Recording != null)
            {
                Container.Recording.Dispose();
            }
            _newsInfoLoader.OnSuccess -= NewsInfoLoaderOnSuccess;
            _kefirIdConnectController.Dispose();
        }

        // PORTED_RVA: 0x4d33ee8
        public SettingsDialog()
        {
            _newsInfoLoader = new NewsInfoLoader();
        }
    }
}
