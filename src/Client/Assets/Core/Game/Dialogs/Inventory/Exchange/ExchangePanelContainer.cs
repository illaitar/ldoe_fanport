// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Exchange.ExchangePanelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.HardMode;
using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.Exchange
{
    public class ExchangePanelContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x50d2e78
        // PORTED_RVA: 0x50d2e80
        [field: SerializeField]
        public ExchangeStackToResourceCellController CellPrefab { get; private set; }

        // PORTED_RVA: 0x50d2e88
        // PORTED_RVA: 0x50d2e90
        [field: SerializeField]
        public ExchangeItemsGroup GroupPrefab { get; private set; }

        // PORTED_RVA: 0x50d2e98
        // PORTED_RVA: 0x50d2ea0
        [field: SerializeField]
        public int MaxBigCellsCount { get; private set; }

        // PORTED_RVA: 0x50d2ea8
        // PORTED_RVA: 0x50d2eb0
        [field: SerializeField]
        public StateElementBase RowsType { get; private set; }

        // PORTED_RVA: 0x50d2eb8
        // PORTED_RVA: 0x50d2ec0
        [field: SerializeField]
        public Transform FirstRowParent { get; private set; }

        // PORTED_RVA: 0x50d2ec8
        // PORTED_RVA: 0x50d2ed0
        [field: SerializeField]
        public Transform SecondRowParent { get; private set; }

        // PORTED_RVA: 0x50d2ed8
        // PORTED_RVA: 0x50d2ee0
        [field: SerializeField]
        public Transform ThirdRowParent { get; private set; }

        // PORTED_RVA: 0x50d2ee8
        // PORTED_RVA: 0x50d2ef0
        [field: SerializeField]
        public Transform BigRowParent { get; private set; }

        // PORTED_RVA: 0x50d2ef8
        // PORTED_RVA: 0x50d2f00
        [field: SerializeField]
        public StackDropController StackDropController { get; private set; }

        // PORTED_RVA: 0x50d2f08
        public ExchangePanelContainer()
        {
        }
    }
}
