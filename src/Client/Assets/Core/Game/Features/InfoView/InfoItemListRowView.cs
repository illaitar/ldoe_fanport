// PORTED_CLASS: Assets.Core.Game.Features.InfoView.InfoItemListRowView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.Features.InfoView
{
    public class InfoItemListRowView : MonoBehaviour
    {
        [SerializeField]
        private RectTransform _cellsRoot;

        // PORTED_RVA: 0x4868808
        public RectTransform CellsRoot => _cellsRoot != null ? _cellsRoot : (RectTransform)transform;

        // PORTED_RVA: 0x4868ae8
        public InfoItemListRowView()
        {
        }
    }
}
