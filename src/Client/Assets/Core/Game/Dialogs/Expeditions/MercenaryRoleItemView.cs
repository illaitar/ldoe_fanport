// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.MercenaryRoleItemView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class MercenaryRoleItemView : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [SerializeField]
        private Image icon;

        // PORTED_RVA: 0x5190534
        // PORTED_RVA: 0x519073c
        public event Action OnPointerDownEvent;

        // PORTED_RVA: 0x51905d0
        // PORTED_RVA: 0x51907d8
        public event Action OnPointerUpEvent;

        // PORTED_RVA: 0x519036c
        public void UpdateData(Sprite spriteItem)
        {
            icon.sprite = spriteItem;
        }

        // PORTED_RVA: 0x51908dc
        public void Dispose()
        {
            OnPointerDownEvent = null;
            OnPointerUpEvent = null;
        }

        // PORTED_RVA: 0x5195c48
        public void OnPointerDown(PointerEventData eventData)
        {
            OnPointerDownEvent?.Invoke();
        }

        // PORTED_RVA: 0x5195c64
        public void OnPointerUp(PointerEventData eventData)
        {
            OnPointerUpEvent?.Invoke();
        }

        // PORTED_RVA: 0x5195c80
        public MercenaryRoleItemView()
        {
        }
    }
}
