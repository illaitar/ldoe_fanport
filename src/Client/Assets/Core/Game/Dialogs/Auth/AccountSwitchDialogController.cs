// PORTED_CLASS: Assets.Core.Game.Dialogs.Auth.AccountSwitchDialogController
using System.Diagnostics;
using Assets.Core.Manager;
using Client.Auth.Analytics;
using Client.Auth.Session;
using Assets.Core.Exceptions;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using Models.Model.Tag;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Auth
{
    public class AccountSwitchDialogController : ModalDialogController
    {
        private const string LevelTerm = "ui_level_number";
        private const string ClanTerm = "ui_new_auth_find_progress_clan_name";
        private const string ChapterTerm = "ui_new_auth_find_progress_tr_chapter";
        private const string ClanPlaceholder = "{Name}";
        private const string ChapterPlaceholder = "{Chapter}";
        private const string Missing = "-";

        [Space]
        public Button CancelButton;
        public CustomText NameLabel;
        public CustomText LevelLabel;
        public CustomText ClanLabel;
        public CustomText ChapterLabel;
        public GameObject CurrencyRoot;
        public Image CoinsIcon;
        public CustomText CoinsCount;
        public Image RationsIcon;
        public CustomText RationsCount;

        private string _jwt;
        private AccountPreview _preview;

        // PORTED_RVA: 0x52cc748
        public AccountPreview Preview => _preview;

        // PORTED_RVA: 0x52cc750
        public void Show(AccountPreview preview, string jwt)
        {
            if (!CanBeUsed)
            {
                return;
            }
            _preview = preview;
            _jwt = jwt;
            base.Show();
        }

        // PORTED_RVA: 0x52cc7ac
        protected override void OnInit()
        {
            base.OnInit();
            CancelButton.onClick.AddListener(OnCancelButtonClick);
        }

        // PORTED_RVA: 0x52cc848
        protected override void OnShow()
        {
            IsFastClose = true;
            CoinsIcon.sprite = _manager.LoadManager.GetSprite(_manager.References.ServerResourceViewDescriptions["coins"].Icon);
            RationsIcon.sprite = _manager.LoadManager.GetSprite(_manager.References.ServerResourceViewDescriptions["auto_tokens"].Icon);
        }

        // PORTED_RVA: 0x52cc978
        protected override void Localize()
        {
            if (_preview == null)
            {
                return;
            }

            LevelLabel.text = string.Format(LocalizationManager.GetTermTranslation(LevelTerm), _preview.Level);
            string chapterName = LocalizationManager.TryGetTranslation(_preview.ChapterNameTerm, out string translated)
                ? translated
                : Missing;
            ChapterLabel.text = LocalizationManager.GetTermTranslation(ChapterTerm).Replace(ChapterPlaceholder, chapterName);

            AccountServerInfo server = _preview.ServerInfo;
            NameLabel.text = BuildNickname(server);
            string clanName = server != null && !string.IsNullOrEmpty(server.ClanName)
                ? server.ClanName
                : Missing;
            ClanLabel.text = LocalizationManager.GetTermTranslation(ClanTerm).Replace(ClanPlaceholder, clanName);

            CurrencyRoot.SetSafeActive(server != null);
            if (server == null)
            {
                return;
            }

            CoinsCount.text = server.Coins.ToString();
            RationsCount.text = server.AutoTokens.ToString();
        }

        // PORTED_RVA: 0x52cccb4
        private string BuildNickname(AccountServerInfo server)
        {
            if (server != null && !string.IsNullOrEmpty(server.TagName))
            {
                ITagDescription tagDescription = TryGetTagDescription();
                if (tagDescription != null)
                {
                    return tagDescription.Format(server.TagName, server.TagIndex);
                }
            }

            return !string.IsNullOrEmpty(_preview.SaveName) ? _preview.SaveName : Missing;
        }

        // PORTED_RVA: 0x52ccdd0
        private ITagDescription TryGetTagDescription()
        {
            return _manager.References.SyncReferences.Get<ITagDescription>("tags").TryGetValue("0", out ITagDescription tagDescription)
                ? tagDescription
                : null;
        }

        // PORTED_RVA: 0x52ccf6c
        protected override void OnConfirmButtonClick()
        {
            _manager.Context.AuthAnalytics.TrackButtonClick(AuthAnalyticsConsts.Button.SwitchConfirm);
            PlayClickSound();
            RunAccountSwitch();
        }

        // PORTED_RVA: 0x52cd050
        private async void RunAccountSwitch()
        {
            AccountSwitchConfirmDialogController confirmDialog = _manager.ModalDialogsManager.AccountSwitchConfirmDialog;
            if (!confirmDialog.CanBeUsed)
            {
                return;
            }

            confirmDialog.Show(NameLabel.text);
            (bool confirmed, object _) = await confirmDialog.GetResult<object>();
            if (confirmed && IsShow)
            {
                string jwt = _jwt;
                string previewUid = _preview != null ? _preview.Uid : null;
                Hide();
                if (!string.IsNullOrEmpty(jwt))
                {
                    CrashlyticsManager.LogCustom("[switch] Account switch confirmed uid=" + previewUid);
                    await _manager.ReloadSessionAs(jwt);
                    VerifySwitchedAccount(jwt, previewUid);
                }
                return;
            }

            CrashlyticsManager.LogCustom("[switch] Account switch confirmation declined");
        }

        // PORTED_RVA: 0x52cd0f8
        private void VerifySwitchedAccount(string jwt, string previewUid)
        {
            IGameSession session = _manager.GameSessionManager.CurrentSession;
            string currentUid = _manager.GameSessionManager.UidSocket;
            SessionOpening opening = session.Opening;
            bool openedBySwitch = opening?.Intent is SessionIntent.KefirId kefirId && kefirId.Jwt == jwt;
            CrashlyticsManager.LogCustom(string.Format(
                "[switch] Account switch ended uid={0} opened_by_switch={1} source={2} new_account={3}",
                currentUid,
                openedBySwitch,
                opening != null ? opening.Source : default,
                opening != null && opening.NewAccount));
            if (openedBySwitch && (currentUid != previewUid || opening.NewAccount))
            {
                CrashlyticsManager.LogException(new FirstCustomException(
                    "[AccountSwitch] Switched to an account other than the previewed one",
                    new StackTrace().ToString()));
            }
        }

        // PORTED_RVA: 0x52cd608
        private void OnCancelButtonClick()
        {
            if (!IsShow)
            {
                return;
            }

            _manager.Context.AuthAnalytics.TrackButtonClick(AuthAnalyticsConsts.Button.SwitchCancel);
            CrashlyticsManager.LogCustom("[switch] Account switch cancelled");
            PlayClickSound();
            Hide();
        }

        // PORTED_RVA: 0x52cd754
        protected override void OnHidden()
        {
            _jwt = null;
            _preview = null;
        }

        // PORTED_RVA: 0x52cd78c
        protected override void OnNativeReturn()
        {
            OnCancelButtonClick();
        }

        // PORTED_RVA: 0x52cd79c
        public override void Dispose()
        {
            if (CancelButton != null)
            {
                CancelButton.onClick.RemoveListener(OnCancelButtonClick);
            }
            base.Dispose();
        }

        // PORTED_RVA: 0x52cd874
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x52cd908
        public AccountSwitchDialogController()
        {
        }
    }
}
