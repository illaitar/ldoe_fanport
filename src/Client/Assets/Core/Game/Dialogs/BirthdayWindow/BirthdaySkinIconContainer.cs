// PORTED_CLASS: Assets.Core.Game.Dialogs.BirthdayWindow.BirthdaySkinIconContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Game.Dialogs.Wardrobe;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.BirthdayWindow
{
    public sealed class BirthdaySkinIconContainer : SkinButtonContainer, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [SerializeField]
        private GameObject _root;

        public event Action PointerDowned;
        public event Action PointerUpped;

        public GameObject Root
        {
            // PORTED_RVA: 0x52a819c
            get => _root;
        }

        // PORTED_RVA: 0x52a81a4
        public void OnPointerDown(PointerEventData eventData)
        {
            PointerDowned?.Invoke();
        }

        // PORTED_RVA: 0x52a81c0
        public void OnPointerUp(PointerEventData eventData)
        {
            PointerUpped?.Invoke();
        }

        // PORTED_RVA: 0x52a81dc
        public BirthdaySkinIconContainer()
        {
        }
    }
}
