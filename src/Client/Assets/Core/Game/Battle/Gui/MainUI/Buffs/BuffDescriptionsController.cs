// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buffs.BuffDescriptionsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.Buffs
{
    public class BuffDescriptionsController : global::Assets.Core.Game.ControllerBase
    {
        private const float MinHeight = 124f;
        private const float MaxHeight = 610f;
        private const float ScrollViewBottomMargin = 24f;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Gui.MainUI.Buffs.BuffDescriptionsContainer _container;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Gui.MainUI.Buffs.BuffDescriptionCellController> _cells = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Gui.MainUI.Buffs.BuffDescriptionCellController>();
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Gui.MainUI.Buffs.BuffDescriptionCellController> _expiredCells = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Gui.MainUI.Buffs.BuffDescriptionCellController>();
        private global::Assets.Core.Manager.GameManager _manager;
        private global::UnityEngine.RectTransform _rectTransform;

        // PORTED_RVA: 0x4cfc7f0
        public event global::System.Action Closed;

        // PORTED_RVA: 0x4cfc928
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            _manager = manager;
            _rectTransform = _container.Root;
            _manager.ModelView.SecondsRate.OnTick += OnSecondsTick;
            gameObject.SetActive(false);
            _container.Background.onClick.RemoveAllListeners();
            _container.Background.onClick.AddListener(Hide);
        }

        // PORTED_RVA: 0x4cfca9c
        private void OnSecondsTick()
        {
            if (_cells.Count == 0)
            {
                return;
            }

            double now = _manager.TsNow.Now;
            _expiredCells.Clear();
            foreach (var cell in _cells)
            {
                if (cell.EndTs <= now)
                {
                    _expiredCells.Add(cell);
                }
                else
                {
                    cell.Tick(now);
                }
            }

            if (_expiredCells.Count > 0)
            {
                foreach (var expired in _expiredCells)
                {
                    _cells.Remove(expired);
                    expired.Dispose();
                    expired.transform.SetParent(null);
                    global::UnityEngine.Object.Destroy(expired.gameObject);
                }

                if (_cells.Count == 0)
                {
                    Hide();
                }
                else
                {
                    Resize();
                }
            }
        }

        // PORTED_RVA: 0x4cfd0f8
        public void Show(global::Assets.Core.Models.PlayerPerks.ItemPerkGroup group, int visibleCellIndex, global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Models.Effects.ActiveItemPerkInfo> perks, bool generalActive)
        {
            _container.StateRectTransform.State = visibleCellIndex;
            if (visibleCellIndex > 0 && !generalActive)
            {
                var pos = _rectTransform.anchoredPosition;
                _rectTransform.anchoredPosition = new global::UnityEngine.Vector2(pos.x - _container.SeparatorGapOffsetX, pos.y);
            }

            gameObject.SetActive(true);
            UpdateCells(perks);
            Resize();
        }

        // PORTED_RVA: 0x4cfd1b0
        private void UpdateCells(global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Models.Effects.ActiveItemPerkInfo> perks)
        {
            foreach (var cell in _cells)
            {
                cell.Dispose();
                cell.transform.SetParent(null);
                global::UnityEngine.Object.Destroy(cell.gameObject);
            }
            _cells.Clear();

            using (global::UnityEngine.Pool.CollectionPool<global::System.Collections.Generic.List<global::Assets.Core.Models.Effects.ActiveItemPerkInfo>, global::Assets.Core.Models.Effects.ActiveItemPerkInfo>.Get(out var sortedPerks))
            {
                sortedPerks.AddRange(perks);
                sortedPerks.Sort((a, b) => GetStartTs(b).CompareTo(GetStartTs(a)));
                foreach (var perk in sortedPerks)
                {
                    var cell = global::UnityEngine.Object.Instantiate(_container.CellPrefab, _container.Scroll.content);
                    cell.Show(perk, _manager);
                    _cells.Add(cell);
                }
            }
        }

        // PORTED_RVA: 0x4cfd7c8
        private static double GetStartTs(global::Assets.Core.Models.Effects.ActiveItemPerkInfo perk)
        {
            return perk.EndTs - perk.TotalSeconds;
        }

        // PORTED_RVA: 0x4cfcf54
        private void Resize()
        {
            var content = _container.Scroll.content;
            global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(content);
            float contentHeight = content.rect.height;
            float height = global::UnityEngine.Mathf.Clamp(contentHeight + ScrollViewBottomMargin, MinHeight, MaxHeight);
            _rectTransform.sizeDelta = new global::UnityEngine.Vector2(_rectTransform.sizeDelta.x, height);

            var scrollRectTransform = (global::UnityEngine.RectTransform)_container.Scroll.transform;
            float scrollHeight = height - ScrollViewBottomMargin;
            scrollRectTransform.sizeDelta = new global::UnityEngine.Vector2(scrollRectTransform.sizeDelta.x, scrollHeight);

            _container.Scroll.vertical = contentHeight > scrollHeight;
            content.anchoredPosition = new global::UnityEngine.Vector2(content.anchoredPosition.x, 0f);
        }

        // PORTED_RVA: 0x4cfcef0
        public void Hide()
        {
            if (gameObject.activeSelf)
            {
                gameObject.SetActive(false);
                Closed?.Invoke();
            }
        }

        // PORTED_RVA: 0x4cfd7d4
        public override void Dispose()
        {
            foreach (var cell in _cells)
            {
                cell.Dispose();
            }
            _cells.Clear();

            if (_manager != null)
            {
                _manager.ModelView.SecondsRate.OnTick -= OnSecondsTick;
            }
        }

        // PORTED_RVA: 0x4cfda00
        public BuffDescriptionsController()
        {
        }
    }
}
