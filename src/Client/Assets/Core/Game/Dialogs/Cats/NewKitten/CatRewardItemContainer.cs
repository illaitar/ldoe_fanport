// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.NewKitten.CatRewardItemContainer
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using Client.UI.Common.ClickHoldController;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Cats.NewKitten
{
    public class CatRewardItemContainer : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler
    {
        // PORTED_RVA: 0x528a2a8, 0x528a2b0
        [field: SerializeField]
        public RewardCell RewardCell { get; private set; }

        // PORTED_RVA: 0x528a2b8, 0x528a2c0
        [field: SerializeField]
        public StateElementBase RewardState { get; private set; }

        // PORTED_RVA: 0x528a2c8, 0x528a2d0
        [field: SerializeField]
        public StateElementBase RewardRankState { get; private set; }

        // PORTED_RVA: 0x528a2d8, 0x528a2e0
        [field: SerializeField]
        public StateElementBase RewardRankActiveState { get; private set; }

        // PORTED_RVA: 0x528a2e8, 0x528a2f0
        [field: SerializeField]
        public StateElementBase IconActiveState { get; private set; }

        // PORTED_RVA: 0x528a2f8, 0x528a300
        [field: SerializeField]
        public GuiClickController GuiClickController { get; private set; }

        // PORTED_RVA: 0x528a308, 0x528a310
        public Button TargetButton { get; set; }

        // PORTED_RVA: 0x528a678
        public CatRewardItemContainer()
        {
        }

        // PORTED_RVA: 0x528a318
        public void OnPointerClick(PointerEventData eventData)
        {
            if (TargetButton != null)
            {
                ExecuteEvents.Execute(TargetButton.gameObject, eventData, ExecuteEvents.pointerClickHandler);
            }
        }

        // PORTED_RVA: 0x528a438
        public void OnPointerDown(PointerEventData eventData)
        {
            if (TargetButton != null)
            {
                ExecuteEvents.Execute(TargetButton.gameObject, eventData, ExecuteEvents.pointerDownHandler);
            }
        }

        // PORTED_RVA: 0x528a558
        public void OnPointerUp(PointerEventData eventData)
        {
            if (TargetButton != null)
            {
                ExecuteEvents.Execute(TargetButton.gameObject, eventData, ExecuteEvents.pointerUpHandler);
            }
        }
    }
}
