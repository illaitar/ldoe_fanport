// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.MercenaryFractionItemView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Barracks
{
    public class MercenaryFractionItemView : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerUpHandler
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image icon;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateGraphicColor state;
        public event global::System.Action OnPointerDownEvent;
        public event global::System.Action OnPointerUpEvent;

        // PORTED_RVA: 0x52bc054
        public void UpdateData(global::Assets.Core.Manager.GameManager gameManager, global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryFractionDescription description)
        {
            icon.sprite = gameManager.LoadManager.GetSprite(description.Icon);
            if (state != null)
            {
                state.State = description.State;
            }
        }

        // PORTED_RVA: 0x52bc260
        public void Dispose()
        {
            OnPointerDownEvent = null;
            OnPointerUpEvent = null;
        }

        // PORTED_RVA: 0x52bc5b0
        public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            OnPointerDownEvent?.Invoke();
        }

        // PORTED_RVA: 0x52bc5cc
        public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            OnPointerUpEvent?.Invoke();
        }

        public MercenaryFractionItemView() { }
    }
}
