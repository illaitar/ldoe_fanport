// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.Settings.SettingsNotifyController
using System;
using System.Collections;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Content;
using Client.Auth.Session;
using Client.Game.Dialogs.HelpshiftProvider;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.Settings
{
    public class SettingsNotifyController : BaseCoreController
    {
        private readonly SettingsNotifyContainer _container;
        private readonly GameManager _manager;
        private readonly SettingsNotifyDescription _description;
        private readonly YieldInstruction _waiter = new WaitForSeconds(15f);
        private readonly YieldInstruction _waiterStart = new WaitForSeconds(5f);
        private readonly YieldInstruction _endFrameWaiter = new WaitForSeconds(1f);
        private Coroutine _refreshMessageCount;

        // PORTED_RVA: 0x4d140a0
        public SettingsNotifyController(SettingsNotifyContainer container, GameManager manager)
        {
            _container = container;
            _manager = manager;
            ContentView contentView = _manager.References.ContentViews["settings_button_notify"];
            _description = new SettingsNotifyDescription(string.Empty, contentView.ParamsNode);
        }

        // PORTED_RVA: 0x4d14688
        protected override void OnActivate()
        {
            _refreshMessageCount = _manager.StartCoroutine(RefreshHelpshiftMessageCount());
            RefreshNotify();
            _manager.GameSessionManager.CurrentSession.IdentityChanged += OnKefirIdLinkChanged;
        }

        // PORTED_RVA: 0x4d14838
        private IEnumerator RefreshHelpshiftMessageCount()
        {
            yield return _waiterStart;
            while (true)
            {
                HelpshiftProvider.RequestUnreadMessageCount();
                yield return _endFrameWaiter;
                RefreshNotify();
                yield return _waiter;
            }
        }

        // PORTED_RVA: 0x4d14cec
        private void OnKefirIdLinkChanged(PlayerIdentity identity)
        {
            RefreshNotify();
        }

        // PORTED_RVA: 0x4d148a4
        private void RefreshNotify()
        {
            if (_container.NotifyGo != null)
            {
                bool show = _manager.AnalyticsManager.CountMessage > 0 ||
                            _description.NeedShowLoginNotify.Check(_manager.Player, _manager.EntityContext.Arguments);
                _container.NotifyGo.SetActive(show);
            }

            if (_container.NotifyImage != null)
            {
                string spriteId = _description.SpriteOfNotifyId.GetLabel(_manager.Player, _manager.EntityContext.Arguments);
                Sprite sprite = _manager.LoadManager.GetSprite(spriteId);
                if (sprite != null)
                {
                    _container.NotifyImage.sprite = sprite;
                }
            }

            if (_container.ColorNotifyState != null)
            {
                _container.ColorNotifyState.State = Convert.ToInt32(_description.ColorOfNotify.Generate(_manager.Player, _manager.EntityContext.Arguments));
            }
        }

        // PORTED_RVA: 0x4d14cf0
        protected override void OnDeactivate()
        {
            if (_refreshMessageCount != null)
            {
                _manager.StopCoroutine(_refreshMessageCount);
                _refreshMessageCount = null;
            }

            _manager.GameSessionManager.CurrentSession.IdentityChanged -= OnKefirIdLinkChanged;
        }
    }
}
