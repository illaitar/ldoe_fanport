// PORTED_CLASS: Assets.Core.Manager.ModelViews.DecorativeNotifyQueue
using System;
using System.Collections.Generic;
using Assets.Core.Any;

namespace Assets.Core.Manager.ModelViews
{
    public class DecorativeNotifyQueue : BaseCoreController
    {
        private readonly DialogModelView _dialogsModel;
        private readonly Queue<ValueTuple<string, Action>> _queue = new Queue<ValueTuple<string, Action>>();
        private string _activeNotificationId;
        private bool _isProcessing;

        // PORTED_RVA: 0x583945c
        public DecorativeNotifyQueue(DialogModelView dialogsModel)
        {
            _dialogsModel = dialogsModel;
        }

        // PORTED_RVA: 0x58394f8
        protected override void OnActivate()
        {
            _dialogsModel.OverlayDialogHidden += OnOverlayDialogHidden;
        }

        // PORTED_RVA: 0x5839634
        protected override void OnDeactivate()
        {
            _dialogsModel.OverlayDialogHidden -= OnOverlayDialogHidden;
            Clear();
        }

        // PORTED_RVA: 0x58397ac
        public void Clear()
        {
            _queue.Clear();
            _activeNotificationId = null;
            _isProcessing = false;
        }

        // PORTED_RVA: 0x5839814
        public bool IsActiveOrQueued(string dialogId)
        {
            if (_activeNotificationId == dialogId)
            {
                return true;
            }

            foreach (var item in _queue)
            {
                if (item.Item1 == dialogId)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5839990
        public void Enqueue(string dialogId, Action showAction)
        {
            if (_activeNotificationId == null)
            {
                _activeNotificationId = dialogId;
                _isProcessing = true;
                showAction();
                _isProcessing = false;
            }
            else
            {
                _queue.Enqueue(new ValueTuple<string, Action>(dialogId, showAction));
            }
        }

        // PORTED_RVA: 0x5839a6c
        private void OnOverlayDialogHidden(string dialogId)
        {
            if (_isProcessing || dialogId != _activeNotificationId)
            {
                return;
            }

            _activeNotificationId = null;
            ProcessNext();
        }

        // PORTED_RVA: 0x5839ac8
        private void ProcessNext()
        {
            if (_queue.Count == 0)
            {
                return;
            }

            var (dialogId, showAction) = _queue.Dequeue();
            _activeNotificationId = dialogId;
            _isProcessing = true;
            showAction();
            _isProcessing = false;
        }
    }
}
