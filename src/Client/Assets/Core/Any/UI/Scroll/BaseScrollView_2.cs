// PORTED_CLASS: Assets.Core.Any.UI.Scroll.BaseScrollView`2
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Any.UI.Scroll
{
    public abstract class BaseScrollView<TItemData, TContext> : MonoBehaviour
        where TContext : class, new()
    {
        [Range(0.01f, 1f)]
        [SerializeField]
        protected float cellInterval = 0.2f;

        [Range(0f, 1f)]
        [SerializeField]
        protected float scrollOffset = 0.5f;

        [SerializeField]
        protected bool loop;

        [SerializeField]
        protected Transform cellContainer;

        protected readonly IList<BaseScrollCell<TItemData, TContext>> pool = new List<BaseScrollCell<TItemData, TContext>>();
        protected bool initialized;
        protected float currentPosition;

        protected abstract GameObject CellPrefab { get; }

        // PORTED_RVA: 0x7f86d88
        protected IList<TItemData> ItemsSource { get; set; } = new List<TItemData>();

        // PORTED_RVA: 0x7f86d98
        protected TContext Context { get; } = new TContext();

        // PORTED_RVA: 0x7f86da0
        protected virtual void Initialize()
        {
        }

        // PORTED_RVA: 0x7f86da4
        protected virtual void UpdateContents(IList<TItemData> itemsSource)
        {
            ItemsSource = itemsSource;
            Refresh();
        }

        // PORTED_RVA: 0x7f86dc8
        protected virtual void Relayout()
        {
            UpdatePosition(currentPosition, false);
        }

        // PORTED_RVA: 0x7f86de0
        protected virtual void Refresh()
        {
            UpdatePosition(currentPosition, true);
        }

        // PORTED_RVA: 0x7f86df8
        protected virtual void UpdatePosition(float position)
        {
            UpdatePosition(position, false);
        }

        // PORTED_RVA: 0x7f86e0c
        private void UpdatePosition(float position, bool forceRefresh)
        {
            if (!initialized)
            {
                Initialize();
                initialized = true;
            }
            currentPosition = position;
            float p = position - scrollOffset / cellInterval;
            float ceilP = Mathf.Ceil(p);
            float firstPosition = (ceilP - p) * cellInterval;
            if (firstPosition + pool.Count * cellInterval < 1f)
            {
                ResizePool(firstPosition);
            }
            UpdateCells(firstPosition, (int)ceilP, forceRefresh);
        }

        // PORTED_RVA: 0x7f86fa8
        private void ResizePool(float firstPosition)
        {
            int addCount = Mathf.CeilToInt((1f - firstPosition) / cellInterval) - pool.Count;
            for (int i = 0; i < addCount; i++)
            {
                BaseScrollCell<TItemData, TContext> cell = Instantiate(CellPrefab, cellContainer).GetComponent<BaseScrollCell<TItemData, TContext>>();
                if (cell == null)
                {
                    throw new MissingComponentException(string.Format("BaseScrollCell<{0}, {1}> component not found in {2}.", typeof(TItemData).FullName, typeof(TContext).FullName, CellPrefab.name));
                }
                cell.SetContext(Context);
                cell.Initialize();
                cell.SetVisible(false);
                pool.Add(cell);
            }
        }

        // PORTED_RVA: 0x7f87348
        private void UpdateCells(float firstPosition, int firstIndex, bool forceRefresh)
        {
            for (int i = 0; i < pool.Count; i++)
            {
                int index = firstIndex + i;
                float position = firstPosition + i * cellInterval;
                BaseScrollCell<TItemData, TContext> cell = pool[CircularIndex(index, pool.Count)];
                if (loop)
                {
                    index = CircularIndex(index, ItemsSource.Count);
                }
                if (index < 0 || index >= ItemsSource.Count || position > 1f)
                {
                    cell.SetVisible(false);
                    continue;
                }
                if (forceRefresh || cell.Index != index || !cell.IsVisible)
                {
                    cell.Index = index;
                    cell.SetVisible(true);
                    cell.UpdateContent(ItemsSource[index]);
                }
                cell.UpdatePosition(position);
            }
        }

        // PORTED_RVA: 0x7f877e0
        private int CircularIndex(int i, int size)
        {
            return size < 1 ? 0 : i < 0 ? size - 1 + (i + 1) % size : i % size;
        }

        // PORTED_RVA: 0x7f87818
        protected BaseScrollView()
        {
        }
    }
}
