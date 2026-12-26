// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CircularSaw.WorkbenchInputInventoryCellContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.CircularSaw
{
    public class WorkbenchInputInventoryCellContainer : MonoBehaviour, IDropHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler
    {
        // PORTED_RVA: 0x5150488
        // PORTED_RVA: 0x5150524
        public event Action OnDropped;

        // PORTED_RVA: 0x51505c0
        // PORTED_RVA: 0x515065c
        public event Action PointerUpped;

        // PORTED_RVA: 0x51506f8
        // PORTED_RVA: 0x5150794
        public event Action PointerDowned;

        // PORTED_RVA: 0x5150830
        // PORTED_RVA: 0x5150838
        [field: SerializeField]
        public GameObject Root { get; private set; }

        // PORTED_RVA: 0x5150840
        // PORTED_RVA: 0x5150848
        [field: SerializeField]
        public RectTransform RootTransform { get; private set; }

        // PORTED_RVA: 0x5150850
        // PORTED_RVA: 0x5150858
        [field: SerializeField]
        public Image Image { get; private set; }

        // PORTED_RVA: 0x5150860
        // PORTED_RVA: 0x5150868
        [field: SerializeField]
        public CustomText Count { get; private set; }

        // PORTED_RVA: 0x5150870
        // PORTED_RVA: 0x5150878
        [field: SerializeField]
        public StateElementBase WrongStackState { get; private set; }

        // PORTED_RVA: 0x5150880
        // PORTED_RVA: 0x5150888
        [field: SerializeField]
        public StateElementBase BlockedCellState { get; private set; }

        // PORTED_RVA: 0x5150890
        // PORTED_RVA: 0x5150898
        [field: SerializeField]
        public Image Highlight { get; private set; }

        // PORTED_RVA: 0x51508a0
        public void OnDrop(PointerEventData eventData)
        {
            OnDropped?.Invoke();
        }

        // PORTED_RVA: 0x51508bc
        public void OnPointerUp(PointerEventData eventData)
        {
            PointerUpped?.Invoke();
        }

        // PORTED_RVA: 0x51508d8
        public void OnPointerDown(PointerEventData eventData)
        {
            PointerDowned?.Invoke();
        }

        // PORTED_RVA: 0x51508f4
        public WorkbenchInputInventoryCellContainer()
        {
        }
    }
}
