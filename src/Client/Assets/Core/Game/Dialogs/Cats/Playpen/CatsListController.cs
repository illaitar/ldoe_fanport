// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Playpen.CatsListController
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Cats;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Cats.Playpen
{
    public class CatsListController : BaseCoreController
    {
        private const string SORT_KEY_RANK = "rank";
        private const string SORT_KEY_AGE = "age";
        private const string SORT_KEY_GENDER = "gender";

        private readonly GameManager _manager;
        private readonly CatsModel _catsModel;
        private readonly Selection<int> _selection;
        private readonly Transform _itemsRoot;
        private readonly string _itemPrefab;
        private readonly Dictionary<CatsListItemController, CatsListItemContainer> _catsItemsControllersList = new Dictionary<CatsListItemController, CatsListItemContainer>();
        private readonly Stack<CatsListItemController> _emptyCatsSlots = new Stack<CatsListItemController>();
        private readonly CatsDisplaySettings _displaySettings;
        private int _currentSelectedId;
        private GameObject _containerPrefab;
        private CancellationTokenSource _cts;
        private (string, bool)? _currentSort;

        // PORTED_RVA: 0x5282140, 0x52821f0
        public event Action<string> Sorted;

        // PORTED_RVA: 0x52822a0
        public CatsListController(
            GameManager manager,
            CatsModel catsModel,
            Selection<int> selection,
            Transform itemsRoot,
            string itemPrefab,
            CatsDisplaySettings displaySettings,
            int currentSelectedId = -1)
        {
            _manager = manager;
            _catsModel = catsModel;
            _selection = selection;
            _itemsRoot = itemsRoot;
            _itemPrefab = itemPrefab;
            _displaySettings = displaySettings;
            _currentSelectedId = currentSelectedId;
        }

        // PORTED_RVA: 0x528241c
        public void UpdateCurrentSelectedId(int currentSelectedId)
        {
            _currentSelectedId = currentSelectedId;
            UpdateItemsCurrentSelectedId(currentSelectedId);
        }

        // PORTED_RVA: 0x5282424
        private void UpdateItemsCurrentSelectedId(int currentSelectedId)
        {
            foreach (CatsListItemController controller in _catsItemsControllersList.Keys)
            {
                controller.UpdateCurrentSelected(currentSelectedId);
            }
        }

        // PORTED_RVA: 0x5282598
        protected override void OnActivate()
        {
            _selection.Item = -1;
            _containerPrefab = _manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>(_itemPrefab);
            _catsModel.CatAdded += OnCatAdded;
            _cts = new CancellationTokenSource();
            InitCatStacksControllersAsync(_cts.Token).Forget();
        }

        // PORTED_RVA: 0x52827c4
        protected override void OnDeactivate()
        {
            if (_cts != null)
            {
                _cts.Cancel();
                _cts.Dispose();
                _cts = null;
            }

            _catsModel.CatAdded -= OnCatAdded;
            foreach (CatsListItemController controller in _catsItemsControllersList.Keys)
            {
                controller.CatRemoved -= OnCatRemoved;
            }

            _manager.LoadManager.GetLoader(LoaderType.Other).ReleaseAsset(_itemPrefab);
            DisposeCatStacksControllers();
        }

        // PORTED_RVA: 0x5282d18
        private void OnCatRemoved(CatsListItemController controller)
        {
            _emptyCatsSlots.Push(controller);
        }

        // PORTED_RVA: 0x5282700, 0x5283b34, 0x5283b64, 0x52849d0
        private UniTask InitCatStacksControllersAsync(CancellationToken token)
        {
            UniTaskCompletionSource tcs = new UniTaskCompletionSource();
            RunAsync();
            return tcs.Task;

            async void RunAsync()
            {
                try
                {
                    int yieldCounter = 0;
                    await UniTask.Yield();
                    IEnumerable<(int catIndex, CatInventoryStackBase catStack)> cats = _catsModel.GetCats();
                    if (_currentSort.HasValue)
                    {
                        (string sortId, bool ascending) = _currentSort.Value;
                        cats = GetSorted(cats, cat => cat.catStack, sortId, ascending);
                    }

                    foreach ((int, CatInventoryStackBase) catData in cats)
                    {
                        if (token.IsCancellationRequested)
                        {
                            return;
                        }

                        GameObject itemObj = UnityEngine.Object.Instantiate(_containerPrefab, _itemsRoot);
                        CatsListItemContainer itemContainer = itemObj.GetComponent<CatsListItemContainer>();
                        CatsListItemController itemController = new CatsListItemController(
                            _manager,
                            _selection,
                            itemContainer,
                            catData,
                            _catsModel,
                            _displaySettings);
                        itemController.Activate();
                        itemController.CatRemoved += OnCatRemoved;
                        _catsItemsControllersList.Add(itemController, itemContainer);

                        if (yieldCounter++ % 2 != 0)
                        {
                            await UniTask.Yield();
                        }
                    }

                    for (int i = _catsItemsControllersList.Count; i < _catsModel.GetCatsSlotCount(); i++)
                    {
                        if (token.IsCancellationRequested)
                        {
                            return;
                        }

                        GameObject itemObj = UnityEngine.Object.Instantiate(_containerPrefab, _itemsRoot);
                        CatsListItemContainer itemContainer = itemObj.GetComponent<CatsListItemContainer>();
                        CatsListItemController itemController = new CatsListItemController(
                            _manager,
                            _selection,
                            itemContainer,
                            (-1, null),
                            _catsModel,
                            _displaySettings);
                        itemController.Activate();
                        itemController.CatRemoved += OnCatRemoved;
                        _catsItemsControllersList.Add(itemController, itemContainer);
                        _emptyCatsSlots.Push(itemController);

                        if (yieldCounter++ % 2 != 0)
                        {
                            await UniTask.Yield();
                        }
                    }

                    if (token.IsCancellationRequested)
                    {
                        return;
                    }

                    UpdateItemsCurrentSelectedId(_currentSelectedId);
                    if (_currentSort.HasValue)
                    {
                        (string sortId, bool ascending) = _currentSort.Value;
                        ApplySort(sortId, ascending);
                    }

                    if (_displaySettings.CatsFilter != null)
                    {
                        UpdateFilterAndRefreshItems(_displaySettings.CatsFilter);
                    }
                }
                finally
                {
                    tcs.TrySetResult();
                }
            }
        }

        // PORTED_RVA: 0x5282adc
        private void DisposeCatStacksControllers()
        {
            foreach (CatsListItemController controller in _catsItemsControllersList.Keys)
            {
                controller.Deactivate();
                UnityEngine.Object.Destroy(_catsItemsControllersList[controller].gameObject);
            }

            _emptyCatsSlots.Clear();
            _catsItemsControllersList.Clear();
        }

        // PORTED_RVA: 0x5282d70
        public int GetFirstActiveCatIndexOrDefault()
        {
            int minSiblingIndex = int.MaxValue;
            CatsListItemController firstController = null;
            foreach (KeyValuePair<CatsListItemController, CatsListItemContainer> pair in _catsItemsControllersList)
            {
                CatsListItemController controller = pair.Key;
                CatsListItemContainer container = pair.Value;
                if (!controller.IsActive)
                {
                    continue;
                }

                int siblingIndex = container.transform.GetSiblingIndex();
                if (siblingIndex < minSiblingIndex)
                {
                    minSiblingIndex = siblingIndex;
                    firstController = controller;
                }
            }

            return firstController != null ? firstController.CatIndex : -1;
        }

        // PORTED_RVA: 0x5282f2c
        public void UpdateFilterAndRefreshItems(CatListFilter filter)
        {
            _displaySettings.CatsFilter = filter;
            foreach (CatsListItemController controller in _catsItemsControllersList.Keys)
            {
                controller.UpdateDisplaySettingsAndRefreshActive(_displaySettings);
            }
        }

        // PORTED_RVA: 0x52830c8
        public void RefreshItems()
        {
            foreach (CatsListItemController controller in _catsItemsControllersList.Keys)
            {
                controller.RefreshActive();
            }
        }

        // PORTED_RVA: 0x5283218, 0x5283b3c
        public int GetActiveItemsCountItems()
        {
            return _catsItemsControllersList.Keys.Count(controller => controller.IsActive);
        }

        // PORTED_RVA: 0x5283344
        public void SortDefault()
        {
            _currentSort = null;
            int siblingIndex = 0;
            foreach (CatsListItemController controller in _catsItemsControllersList.Keys)
            {
                if (controller.CatStack != null)
                {
                    _catsItemsControllersList[controller].transform.SetSiblingIndex(siblingIndex);
                    siblingIndex++;
                }
            }

            foreach (CatsListItemController controller in _catsItemsControllersList.Keys)
            {
                if (controller.CatStack == null)
                {
                    _catsItemsControllersList[controller].transform.SetSiblingIndex(siblingIndex);
                    siblingIndex++;
                }
            }
        }

        // PORTED_RVA: 0x5283638
        public void Sort(string sortId, bool ascending, string sortRuleLabelTerm)
        {
            _currentSort = (sortId, ascending);
            ApplySort(sortId, ascending);
            _selection.Item = -1;
            Sorted?.Invoke(sortRuleLabelTerm);
        }

        // PORTED_RVA: 0x5283754, 0x5283b50
        private void ApplySort(string sortId, bool ascending)
        {
            List<CatsListItemController> sorted = GetSorted(
                _catsItemsControllersList.Keys,
                x => x.CatStack,
                sortId,
                ascending);
            for (int i = 0; i < sorted.Count; i++)
            {
                _catsItemsControllersList[sorted[i]].transform.SetSiblingIndex(i);
            }
        }

        // PORTED_RVA: 0x65ca728, 0x69aef90, 0x69aefa8, 0x69af020
        private static List<T> GetSorted<T>(
            IEnumerable<T> items,
            Func<T, CatInventoryStackBase> getStack,
            string sortId,
            bool ascending)
        {
            if (sortId == SORT_KEY_RANK)
            {
                return GetSortedByKey(items, getStack, stack => stack.Experience, ascending);
            }

            if (sortId == SORT_KEY_AGE)
            {
                return GetSortedByKey(
                    items,
                    getStack,
                    stack => stack is KittenInventoryStack kitten ? kitten.EndTs : 0.0,
                    ascending);
            }

            if (sortId == SORT_KEY_GENDER)
            {
                return GetSortedByKey(items, getStack, stack => (int)stack.Gender, ascending);
            }

            return items.ToList();
        }

        // PORTED_RVA: 0x65cb3ac, 0x69be554, 0x69be584, 0x69be5c4
        private static List<T> GetSortedByKey<T, TKey>(
            IEnumerable<T> items,
            Func<T, CatInventoryStackBase> getStack,
            Func<CatInventoryStackBase, TKey> keySelector,
            bool ascending)
        {
            IOrderedEnumerable<T> ordered = items.OrderBy(item => getStack(item) == null);
            return (ascending
                ? ordered.ThenBy(item => keySelector(getStack(item)))
                : ordered.ThenByDescending(item => keySelector(getStack(item)))).ToList();
        }

        // PORTED_RVA: 0x5283944
        private void OnCatAdded((int, CatInventoryStackBase) catStackData)
        {
            if (_emptyCatsSlots.Count == 0)
            {
                RebuildControllers().Forget();
                return;
            }

            _emptyCatsSlots.Pop().UpdateCat(catStackData);
        }

        // PORTED_RVA: 0x5283a04, 0x52849dc, 0x5284f4c
        private UniTaskVoid RebuildControllers()
        {
            RunRebuild();
            return default;

            async void RunRebuild()
            {
                foreach (CatsListItemController controller in _catsItemsControllersList.Keys)
                {
                    controller.CatRemoved -= OnCatRemoved;
                }

                DisposeCatStacksControllers();
                _emptyCatsSlots.Clear();
                await InitCatStacksControllersAsync(_cts.Token);
                UpdateItemsCurrentSelectedId(_currentSelectedId);
            }
        }
    }
}
