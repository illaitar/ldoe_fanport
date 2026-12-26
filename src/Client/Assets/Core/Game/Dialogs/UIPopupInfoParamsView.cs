// PORTED_CLASS: Assets.Core.Game.Dialogs.UIPopupInfoParamsView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public class UIPopupInfoParamsView : MonoBehaviour
    {
        [Space]
        public GameObject Root;
        public RectTransform RootTransform;
        public Transform CellsRoot;
        public UIPopupInfoParamCellView CellPrefab;
        private readonly List<UIPopupInfoParamCellView> _runtimeCells = new List<UIPopupInfoParamCellView>();

        // PORTED_RVA: 0x4d3e48c
        public RectTransform ViewRectTransform
        {
            get
            {
                if (RootTransform != null)
                {
                    return RootTransform;
                }

                return Root != null ? Root.GetComponent<RectTransform>() : null;
            }
        }

        // PORTED_RVA: 0x4d3e530
        public float Setup(IReadOnlyList<UIPopupInfoParamCellData> cells)
        {
            ClearRuntimeCells();
            if (cells == null || cells.Count == 0 || CellPrefab == null || CellsRoot == null)
            {
                SetVisible(false);
                return 0f;
            }

            SetVisible(true);
            for (int i = 0; i < cells.Count; i++)
            {
                UIPopupInfoParamCellView cell = UnityEngine.Object.Instantiate(CellPrefab, CellsRoot);
                if (cell != null)
                {
                    UIPopupInfoParamCellData data = cells[i];
                    cell.Setup(data.Icon, data.Text, data.FirstAmount, data.SecondAmount);
                    _runtimeCells.Add(cell);
                }
            }

            RectTransform rectTransform = ViewRectTransform;
            if (rectTransform == null)
            {
                return 0f;
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
            return rectTransform.rect.height;
        }

        // PORTED_RVA: 0x4d3ea9c
        public void Clear()
        {
            ClearRuntimeCells();
            SetVisible(false);
        }

        // PORTED_RVA: 0x4d3e870
        private void SetVisible(bool value)
        {
            if (Root != null)
            {
                Root.SetActive(value);
            }
        }

        // PORTED_RVA: 0x4d3e900
        private void ClearRuntimeCells()
        {
            for (int i = 0; i < _runtimeCells.Count; i++)
            {
                UIPopupInfoParamCellView cell = _runtimeCells[i];
                if (cell != null)
                {
                    cell.Hide();
                    UnityEngine.Object.Destroy(cell.gameObject);
                }
            }

            _runtimeCells.Clear();
        }

        // PORTED_RVA: 0x4d3eac0
        public UIPopupInfoParamsView()
        {
        }
    }
}
