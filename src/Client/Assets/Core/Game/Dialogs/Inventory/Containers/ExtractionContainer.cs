// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.ExtractionContainer
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class ExtractionContainer : ConversionContainer
    {
        [field: SerializeField]
        // PORTED_RVA: 0x514423c
        // PORTED_RVA: 0x5144244
        public CustomText DescriptionText { get; private set; }
        [field: SerializeField]
        // PORTED_RVA: 0x514424c
        // PORTED_RVA: 0x5144254
        public StateGroup FuelTimerState { get; private set; }
        [field: SerializeField]
        // PORTED_RVA: 0x514425c
        // PORTED_RVA: 0x5144264
        public CustomText FuelTimerText { get; private set; }
        [field: SerializeField]
        // PORTED_RVA: 0x514426c
        // PORTED_RVA: 0x5144274
        public Image HeadImage { get; private set; }

        // PORTED_RVA: 0x514427c
        public ExtractionContainer()
        {
        }
    }
}
