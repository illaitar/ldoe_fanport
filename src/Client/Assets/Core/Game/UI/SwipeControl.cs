// PORTED_CLASS: Assets.Core.Game.UI.SwipeControl
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.UI
{
    public class SwipeControl : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler
    {
        [SerializeField]
        private float _swipeThreshold = 1f;

        // PORTED_RVA: 0x47fdf20
        // PORTED_RVA: 0x47fdfd0
        public event Action<Vector2> Swiped;

        // PORTED_RVA: 0x47fe080
        // PORTED_RVA: 0x47fe11c
        public event Action SwipeEnded;

        // PORTED_RVA: 0x47fe1b8
        void IDragHandler.OnDrag(PointerEventData eventData)
        {
        }

        // PORTED_RVA: 0x47fe1bc
        void IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
        {
            if (eventData.delta.magnitude > _swipeThreshold)
            {
                Swiped?.Invoke(eventData.delta);
            }
        }

        // PORTED_RVA: 0x47fe26c
        void IEndDragHandler.OnEndDrag(PointerEventData eventData)
        {
            SwipeEnded?.Invoke();
        }

        // PORTED_RVA: 0x47fe288
        public SwipeControl()
        {
        }
    }
}
