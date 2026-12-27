// PORTED_CLASS: Assets.CoopEquipmentHeroRotation
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets
{
    public class CoopEquipmentHeroRotation : HeroRotation, IPointerClickHandler, IEventSystemHandler
    {
        [field: SerializeField]
        public Button TargetButton { get; private set; }

        // PORTED_RVA: 0x53c6da0
        public void OnPointerClick(PointerEventData eventData)
        {
            if (TargetButton != null)
            {
                ExecuteEvents.Execute(TargetButton.gameObject, eventData, ExecuteEvents.pointerClickHandler);
            }
        }

        // PORTED_RVA: 0x53c6ec0
        public CoopEquipmentHeroRotation()
        {
        }
    }
}
