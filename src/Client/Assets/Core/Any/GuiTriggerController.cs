// PORTED_CLASS: Assets.Core.Any.GuiTriggerController
using System;
using Assets.Core.Game;
using UnityEngine.EventSystems;

namespace Assets.Core.Any
{
    public class GuiTriggerController : ControllerBase, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
    {
        // PORTED_RVA: 0x531da68
        private event Action<PointerEventData, bool> OnChange;

        // PORTED_RVA: 0x531dbc8
        public void OnPointerEnter(PointerEventData eventData)
        {
            OnChange?.Invoke(eventData, true);
        }

        // PORTED_RVA: 0x531dbe8
        public void OnPointerExit(PointerEventData eventData)
        {
            OnChange?.Invoke(eventData, false);
        }

        // PORTED_RVA: 0x531dc08
        public void AddAction(Action<PointerEventData, bool> action)
        {
            OnChange += action;
        }

        // PORTED_RVA: 0x531dc0c
        public void RemoveAction(Action<PointerEventData, bool> action)
        {
            OnChange -= action;
        }

        // PORTED_RVA: 0x531dc10
        public override void Dispose()
        {
            OnChange = null;
        }

        // PORTED_RVA: 0x531dc1c
        public GuiTriggerController()
        {
        }
    }
}
