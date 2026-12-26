using Assets.Core.Game.Shop.RewardInfo;
using Client.UI.Common.ClickHoldController;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Client.UI.Common.Rewards.CoopRewards
{
    public class CoopEquipmentItemContainer : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler
    {
        [field: SerializeField]
        public GameObject Root { get; private set; }

        [field: SerializeField]
        public GameObject RadiationGO { get; private set; }

        [field: SerializeField]
        public GameObject DurabilityGO { get; private set; }

        [field: SerializeField]
        public GameObject PerkGO { get; private set; }

        [field: SerializeField]
        public RewardCell RewardCell { get; private set; }

        [field: SerializeField]
        public GuiClickController StackGuiClickController { get; private set; }

        [field: SerializeField]
        public Button TargetButton { get; private set; }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (TargetButton != null)
            {
                ExecuteEvents.Execute(TargetButton.gameObject, eventData, ExecuteEvents.pointerClickHandler);
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (TargetButton != null)
            {
                ExecuteEvents.Execute(TargetButton.gameObject, eventData, ExecuteEvents.pointerDownHandler);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (TargetButton != null)
            {
                ExecuteEvents.Execute(TargetButton.gameObject, eventData, ExecuteEvents.pointerUpHandler);
            }
        }
    }
}
