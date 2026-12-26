// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CircularSaw.WorkbenchDragBoxSlotContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.CircularSaw
{
    public class WorkbenchDragBoxSlotContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x514edc0
        // PORTED_RVA: 0x514edc8
        [field: SerializeField]
        public Image Icon { get; private set; }

        // PORTED_RVA: 0x514edd0
        // PORTED_RVA: 0x514edd8
        [field: SerializeField]
        public Localize BoxName { get; private set; }

        // PORTED_RVA: 0x514ede0
        // PORTED_RVA: 0x514ede8
        [field: SerializeField]
        public StateElementBase SlotEmptyState { get; private set; }

        // PORTED_RVA: 0x514edf0
        public WorkbenchDragBoxSlotContainer()
        {
        }
    }
}
