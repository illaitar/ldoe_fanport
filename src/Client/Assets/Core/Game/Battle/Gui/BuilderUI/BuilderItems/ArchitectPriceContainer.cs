// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems.ArchitectPriceContainer
using System;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems
{
    public class ArchitectPriceContainer : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        public Image ResourceIcon;
        public CustomText ResourceAmount;
        public CustomText ResourceRequiredAmount;
        public StateCustomTextColor ResourceAmountState;
        public StateGroup ResourceState;

        // PORTED_RVA: 0x4cb69b8
        // PORTED_RVA: 0x4cb6a68
        public event Action<ArchitectPriceContainer> PointerUpped;

        // PORTED_RVA: 0x4cb6b18
        // PORTED_RVA: 0x4cb6bc8
        public event Action<ArchitectPriceContainer, PointerEventData> PointerDowned;

        // PORTED_RVA: 0x4cb6c78
        public void OnPointerDown(PointerEventData eventData)
        {
            PointerDowned?.Invoke(this, eventData);
        }

        // PORTED_RVA: 0x4cb6ca0
        public void OnPointerUp(PointerEventData eventData)
        {
            PointerUpped?.Invoke(this);
        }

        // PORTED_RVA: 0x4cb6cc0
        public ArchitectPriceContainer()
        {
        }
    }
}
