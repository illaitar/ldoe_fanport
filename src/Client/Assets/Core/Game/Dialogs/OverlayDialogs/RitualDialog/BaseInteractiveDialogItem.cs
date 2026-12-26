// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog.BaseInteractiveDialogItem
using System;
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog
{
    public abstract class BaseInteractiveDialogItem : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerClickHandler, IInteractiveDialogItem
    {
        [SerializeField]
        protected Image _icon;

        // PORTED_RVA: 0x4f36268
        public event Action<BaseInteractiveDialogItem, string> ItemClicked;

        // PORTED_RVA: 0x4f363c8
        public event Action<BaseInteractiveDialogItem, string> OnItemPointerDown;

        // PORTED_RVA: 0x4f36528
        public string Id { get; private set; }

        // PORTED_RVA: 0x4f36538
        protected bool _isInited { get; private set; }

        // PORTED_RVA: 0x4f36548
        protected GameManager _manager { get; private set; }

        // PORTED_RVA: 0x4f36558
        public void Init(GameManager manager, string id, params object[] args)
        {
            if (_isInited)
            {
                return;
            }

            _isInited = true;
            _manager = manager;
            Id = id;
            OnInit(args);
        }

        protected abstract void OnInit(params object[] args);

        // PORTED_RVA: 0x4f365b8
        public void SetItemSelected(bool selected)
        {
            if (!_isInited)
            {
                return;
            }

            OnItemSelected(selected);
        }

        // PORTED_RVA: 0x4f365d8
        public void SetIcon(GameManager manager, string iconId)
        {
            _icon.sprite = manager.LoadManager.GetSprite(iconId);
        }

        // PORTED_RVA: 0x4f36618
        public void OnPointerDown(PointerEventData eventData)
        {
            InnerOnPointerDown();
            OnItemPointerDown?.Invoke(this, Id);
        }

        // PORTED_RVA: 0x4f3665c
        public void OnPointerUp(PointerEventData eventData)
        {
            InnerOnPointerUp();
        }

        // PORTED_RVA: 0x4f3666c
        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_isInited || !IsCallClicked())
            {
                return;
            }

            InnerOnPointerClick();
            ItemClicked?.Invoke(this, Id);
        }

        protected abstract bool IsCallClicked();

        protected abstract void OnItemSelected(bool isSelected);

        protected abstract void InnerDispose();

        protected abstract void InnerOnPointerDown();

        protected abstract void InnerOnPointerUp();

        protected abstract void InnerOnPointerClick();

        // PORTED_RVA: 0x4f366d0
        public void Dispose()
        {
            if (!_isInited)
            {
                return;
            }

            _isInited = false;
            Id = string.Empty;
            InnerDispose();
        }

        // PORTED_RVA: 0x4f3671c
        protected BaseInteractiveDialogItem()
        {
        }
    }
}
