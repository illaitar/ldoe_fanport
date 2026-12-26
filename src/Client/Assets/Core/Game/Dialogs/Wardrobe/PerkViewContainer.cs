// PORTED_CLASS: Assets.Core.Game.Dialogs.Wardrobe.PerkViewContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.UI.State;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Wardrobe
{
    public class PerkViewContainer : MonoBehaviour, IPointerUpHandler, IEventSystemHandler, IPointerDownHandler
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private CustomText _label;
        [SerializeField]
        private CustomText _description;
        [SerializeField]
        private Image _icon;
        [SerializeField]
        private StateGroup _state;

        // PORTED_RVA: 0x4f07d8c
        // PORTED_RVA: 0x4f07e28
        public event Action PointerUpped;

        // PORTED_RVA: 0x4f07ec4
        // PORTED_RVA: 0x4f07f64
        public event Action PointerDowned;

        // PORTED_RVA: 0x4f08004
        public Image Icon => _icon;

        // PORTED_RVA: 0x4f0800c
        public void SetActive(bool isActive)
        {
            _root.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x4f08018
        public void SetLabel(string label)
        {
            if (_label != null)
            {
                _label.text = label;
            }
        }

        // PORTED_RVA: 0x4f080b0
        public void SetDescription(string description)
        {
            if (_description != null)
            {
                _description.text = description;
            }
        }

        // PORTED_RVA: 0x4f08148
        public void SetIcon(Sprite icon)
        {
            _icon.sprite = icon;
        }

        // PORTED_RVA: 0x4f08160
        public void SetLockState(bool isActive)
        {
            _state.State = isActive ? 1 : 0;
        }

        // PORTED_RVA: 0x4f08180
        public void OnPointerUp(PointerEventData eventData)
        {
            PointerUpped?.Invoke();
        }

        // PORTED_RVA: 0x4f0819c
        public void OnPointerDown(PointerEventData eventData)
        {
            PointerDowned?.Invoke();
        }

        // PORTED_RVA: 0x4f081b8
        public PerkViewContainer()
        {
        }
    }
}
