// PORTED_CLASS: Assets.Core.Manager.ModelViews.SkinObserver
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Characters.Skins;
using Assets.Core.Models.PaintPatterns;
using Assets.Core.Models.Sync.Skins;
using LdoeClient.Models.Skins;

namespace Assets.Core.Manager.ModelViews
{
    public class SkinObserver : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly DialogModelView _dialogsModel;
        private readonly SyncSkinsNotifyController _syncSkinsNotifyController;
        private readonly SkinNotificationController _skinNotificationController;
        private readonly ITimer _updateNotifyTimer;
        private readonly ISkinsModel _skinsModel;
        private readonly HashSet<(string, string)> _skinsDataToNotify = new HashSet<(string, string)>();
        private readonly Dictionary<ISkinModel, string> _syncSkinsToGroup = new Dictionary<ISkinModel, string>();
        private readonly Dictionary<string, Action> _skinsAnalyticActions = new Dictionary<string, Action>();
        private readonly DecorativeNotifyQueue _decorativeNotifyQueue;

        // PORTED_RVA: 0x584a9c8
        public SkinObserver(GameManager manager)
        {
            _manager = manager;
            _updateNotifyTimer = _manager.ModelView.Timers.BuildTimer(0.1f, false);
            _dialogsModel = _manager.EntityContext.ModelView.DialogsModel;
            // DISABLED_SCOPE: SyncSkinsNotifyController skipped in offline mode
            _skinNotificationController = new SkinNotificationController(_manager);
            _skinsModel = _manager.SyncGameManager?.Models?.UserModel?.SkinsModel;
            _decorativeNotifyQueue = _manager.ModelView.DecorativeNotifyQueue;
        }

        // PORTED_RVA: 0x584ad9c
        private void FillSkinToGroupTable(ISkinGroupModel backpackSkinGroupModel)
        {
            foreach (ISkinModel skin in backpackSkinGroupModel.Skins)
            {
                _syncSkinsToGroup.Add(skin, backpackSkinGroupModel.Description.Id);
            }
        }

        // PORTED_RVA: 0x584b1d8
        protected override void OnActivate()
        {
            _skinNotificationController.Init();
            if (_skinsModel != null)
            {
                FillSkinToGroupTable(_skinsModel.GetBackpackSkinGroupModel());
                FillSkinToGroupTable(_skinsModel.GetUnderwearSkinGroupModel());
                FillSkinToGroupTable(_skinsModel.GetBikeSkinGroupModel());
            }
            Attach();
        }

        // PORTED_RVA: 0x584b4cc
        private void OnSyncSkinOpened(string header, ISkinModel skinModel, SyncCharacterSkinViewDescription viewDescription)
        {
            if (_skinsDataToNotify.Contains((header, viewDescription.NotifySprite)))
            {
                return;
            }

            _skinsAnalyticActions[viewDescription.SkinId] = () => NewSkinAnalyticsSender.SendNewSyncSkinData(_syncSkinsToGroup, _skinsModel, skinModel, _manager.EntityContext, viewDescription);
            if (string.IsNullOrEmpty(viewDescription.NotifySprite))
            {
                return;
            }

            _skinsDataToNotify.Add((header, viewDescription.NotifySprite));
            UpdateNotifications();
        }

        // PORTED_RVA: 0x584b788
        private void OnSingleTransportSkinOpened(TransportPattern skin)
        {
            string message = skin.ViewDescription.NotificationMessage;
            string sprite = skin.ViewDescription.NotificationSprite;
            if (_skinsDataToNotify.Contains((message, sprite)))
            {
                return;
            }

            _skinsAnalyticActions[skin.Description.Id] = () => NewSkinAnalyticsSender.SendNewTransportSkinData(_manager.EntityContext, skin);
            if (skin.ViewDescription.AutoNotification)
            {
                _skinsDataToNotify.Add((message, sprite));
            }

            UpdateNotifications();
        }

        // PORTED_RVA: 0x584b994
        private void OnSingleSkinOpened(CharacterSkin skin)
        {
            string message = skin.ViewDescription.NotificationMessage;
            string sprite = skin.ViewDescription.NotificationSprite;
            if (_skinsDataToNotify.Contains((message, sprite)))
            {
                return;
            }

            _skinsAnalyticActions[skin.Description.Id] = () => NewSkinAnalyticsSender.SendNewSkinData(_manager.EntityContext, skin);
            if (skin.ViewDescription.AutoNotification)
            {
                _skinsDataToNotify.Add((message, sprite));
            }

            UpdateNotifications();
        }

        // PORTED_RVA: 0x584b6e0
        private async void UpdateNotifications()
        {
            if (!_updateNotifyTimer.IsCompleted)
            {
                _updateNotifyTimer.Restart();
                return;
            }

            _updateNotifyTimer.Restart();
            await _updateNotifyTimer.WaitForCompletion();
            foreach ((string caption, string spriteId) in _skinsDataToNotify)
            {
                _decorativeNotifyQueue.Enqueue("new_skin_notify", () => ShowDialog(caption, spriteId));
            }

            _skinsDataToNotify.Clear();
            foreach (Action action in _skinsAnalyticActions.Values)
            {
                action();
            }

            _skinsAnalyticActions.Clear();
        }

        // PORTED_RVA: 0x584bcdc
        private void ShowDialog(string caption, string spriteId)
        {
            Dictionary<string, object> dialogParams = new Dictionary<string, object>
            {
                { "caption_term", caption },
                { "sprite", spriteId }
            };
            _dialogsModel.ShowOverlayDialog(new DialogParams("new_skin_notify", dialogParams));
        }

        // PORTED_RVA: 0x584b38c
        private void Attach()
        {
            if (_syncSkinsNotifyController != null)
            {
                _syncSkinsNotifyController.SkinUnlocked += OnSyncSkinOpened;
            }
            _skinNotificationController.OnSkinOpened += OnSingleSkinOpened;
            _skinNotificationController.OnTransportSkinOpened += OnSingleTransportSkinOpened;
        }

        // PORTED_RVA: 0x584be58
        private void Detach()
        {
            if (_syncSkinsNotifyController != null)
            {
                _syncSkinsNotifyController.SkinUnlocked -= OnSyncSkinOpened;
            }
            _skinNotificationController.OnSkinOpened -= OnSingleSkinOpened;
            _skinNotificationController.OnTransportSkinOpened -= OnSingleTransportSkinOpened;
        }

        // PORTED_RVA: 0x584bf98
        protected override void OnDeactivate()
        {
            Detach();
            _syncSkinsToGroup.Clear();
            _skinNotificationController.Dispose();
            _syncSkinsNotifyController?.Dispose();
        }
    }
}
