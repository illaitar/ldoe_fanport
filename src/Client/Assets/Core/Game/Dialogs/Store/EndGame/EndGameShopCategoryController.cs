// PORTED_CLASS: Assets.Core.Game.Dialogs.Store.EndGame.EndGameShopCategoryController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.TrophyRoad;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Manager;
using Assets.Core.Models.Users;
using Extensions;
using LdoeClient.Utils;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Store.EndGame
{
    public class EndGameShopCategoryController : ShowHideBaseCoreController
    {
        private readonly GameManager _manager;
        private readonly EndGameShop _model;
        private readonly List<PlayerShopCategoryBlockController> _blocks;
        private readonly List<ValueTuple<string, PlayerShopCategoryBlockContainer>> _blockContainers;
        private readonly EndGameShopBlockContainerPool _pool;
        private readonly EndGameShopDialogContainer _container;
        private readonly EndGameShopCategoryButtonContainer _buttonContainer;
        private readonly Selection<EndGameShopCategoryController> _selection;
        private float _categoryContainerWidth;
        private bool _contentInitialized;
        private bool _contentInitializing;
        private int _contentGeneration;
        private CancellationToken _showCancellationToken;
        private CancellationTokenSource _contentCancellationSource;
        private EndGameShopNewItemsTracker _newTracker;

        // PORTED_RVA: 0x4e15e1c
        public EndGameShopCategoryDescription Description { get; }

        // PORTED_RVA: 0x4e15e24
        public EndGameShopCategoryController(
            GameManager manager,
            EndGameShop model,
            Selection<EndGameShopCategoryController> selection,
            EndGameShopCategoryDescription description,
            EndGameShopDialogContainer container,
            EndGameShopCategoryButtonContainer buttonContainer,
            EndGameShopBlockContainerPool pool)
        {
            _blocks = new List<PlayerShopCategoryBlockController>();
            _blockContainers = new List<ValueTuple<string, PlayerShopCategoryBlockContainer>>();
            _manager = manager;
            _model = model;
            _selection = selection;
            Description = description;
            _container = container;
            _buttonContainer = buttonContainer;
            _pool = pool;
        }

        // PORTED_RVA: 0x4e15f9c
        public void SetNewTracker(EndGameShopNewItemsTracker newTracker)
        {
            _newTracker = newTracker;
        }

        // PORTED_RVA: 0x4e15fa4
        public void UpdateNewNotify(EndGameShopNewItemsTracker tracker)
        {
            _buttonContainer.NewNotifyGo.SetSafeActive(tracker.GetNewCount(Description.Id) > 0);
        }

        // PORTED_RVA: 0x4e16008
        public void Show(CancellationToken cancellationToken)
        {
            _showCancellationToken = cancellationToken;
            Show();
        }

        // PORTED_RVA: 0x4e1602c
        public IEnumerable<ValueTuple<string, string>> EnumerateItemDescriptions()
        {
            foreach (EndGameShopBlockDescription block in Description.Blocks)
            {
                foreach (string slotKey in block.Slots.Keys)
                {
                    yield return (slotKey, Description.Id);
                }
            }
        }

        // PORTED_RVA: 0x4e160e0
        protected override void OnActivate()
        {
            UpdateButtonView();
            _buttonContainer.Button.onClick.AddListener(OnCategoryClick);
            _selection.Selected += OnCategorySelected;
        }

        // PORTED_RVA: 0x4e16390
        private void InitContent(CancellationToken cancellationToken)
        {
            if (_contentInitialized)
            {
                return;
            }

            _contentInitialized = true;
            _contentInitializing = true;
            _contentGeneration++;
            CancellationTokenSource cancellationSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            _contentCancellationSource = cancellationSource;
            InitBlocksAsync(cancellationSource, _contentGeneration);
        }

        // PORTED_RVA: 0x4e16590
        private void DisposeContent()
        {
            if (!_contentInitialized)
            {
                return;
            }

            CancelContentInitialization();
            _contentInitialized = false;
            DisposeBlocks();
        }

        // PORTED_RVA: 0x4e165b8
        private void CancelContentInitialization()
        {
            if (_contentCancellationSource != null)
            {
                _contentGeneration++;
                _contentCancellationSource.Cancel();
                _contentCancellationSource = null;
                _contentInitializing = false;
            }
        }

        // PORTED_RVA: 0x4e161f8
        private void UpdateButtonView()
        {
            _buttonContainer.Root.SetSafeActive(true);
            _buttonContainer.Image.sprite = _manager.LoadManager.GetSprite(Description.ButtonIcon);
            _buttonContainer.Text.Term = Description.ButtonText;
            _buttonContainer.ActiveState.State = Description.UnlockRequirement.Check(_manager.Player, _manager.EntityContext.Arguments) ? 0 : 1;
        }

        // PORTED_RVA: 0x4e168b4
        private void OnCategorySelected(
            Selection<EndGameShopCategoryController> self,
            EndGameShopCategoryController olditem,
            EndGameShopCategoryController newitem)
        {
            _buttonContainer.SelectedState.State = newitem != this ? 1 : 0;
        }

        // PORTED_RVA: 0x4e168e8
        private void OnCategoryClick()
        {
            if (_selection.Item != this)
            {
                _selection.Item = this;
            }
        }

        // PORTED_RVA: 0x4e1648c
        private async Task InitBlocksAsync(CancellationTokenSource cancellationSource, int contentGeneration)
        {
            CancellationToken token = cancellationSource.Token;
            try
            {
                float width = 0f;
                int counter = 0;
                foreach (EndGameShopBlockDescription blockDescription in Description.Blocks)
                {
                    if (token.IsCancellationRequested || contentGeneration != _contentGeneration)
                    {
                        return;
                    }

                    PlayerShopCategoryBlockContainer blockContainer = _pool.TryTake(blockDescription.Prefab, _container.BlocksRoot);
                    if (blockContainer == null)
                    {
                        GameObject prefabObj = await _manager.LoadManager.GetLoader(LoaderType.Other).GetAsync<GameObject>(blockDescription.Prefab);
                        if (token.IsCancellationRequested || contentGeneration != _contentGeneration)
                        {
                            return;
                        }

                        PlayerShopCategoryBlockContainer prefab = prefabObj.GetComponent<PlayerShopCategoryBlockContainer>();
                        blockContainer = UnityEngine.Object.Instantiate(prefab, _container.BlocksRoot);
                    }

                    PlayerShopCategoryBlockController controller = new PlayerShopCategoryBlockController(
                        _manager,
                        _model,
                        blockDescription,
                        blockContainer,
                        width,
                        counter,
                        _container.CategoryItemsScroll,
                        _container.AppearDialogAnimationDelay);
                    controller.SetNewTracker(_newTracker);
                    controller.Activate();
                    _blocks.Add(controller);
                    _blockContainers.Add((blockDescription.Prefab, blockContainer));

                    width += blockContainer.BlockWidth + _container.BlocksPadding;
                    _categoryContainerWidth = Mathf.Max(0f, width - _container.BlocksPadding);
                    _container.BlocksRoot.SetWidth(_categoryContainerWidth);
                    if (_isShown)
                    {
                        controller.Show();
                    }

                    await Task.Yield();
                    counter++;
                }

                _categoryContainerWidth = Mathf.Max(0f, width - _container.BlocksPadding);
                _container.BlocksRoot.SetWidth(_categoryContainerWidth);
            }
            finally
            {
                if (contentGeneration == _contentGeneration)
                {
                    _contentCancellationSource = null;
                    _contentInitializing = false;
                }
                cancellationSource.Dispose();
            }
        }

        // PORTED_RVA: 0x4e16604
        private void DisposeBlocks()
        {
            foreach (PlayerShopCategoryBlockController block in _blocks)
            {
                block.Deactivate();
            }
            foreach ((string prefabKey, PlayerShopCategoryBlockContainer container) in _blockContainers)
            {
                _pool.Release(prefabKey, container);
            }
            _blocks.Clear();
            _blockContainers.Clear();
            _categoryContainerWidth = 0f;
        }

        // PORTED_RVA: 0x4e16960
        protected override void OnShow()
        {
            if (!_contentInitialized)
            {
                InitContent(_showCancellationToken);
            }
            else if (!_contentInitializing)
            {
                foreach (PlayerShopCategoryBlockController block in _blocks)
                {
                    block.Show();
                }
            }
            _container.BlocksRoot.SetWidth(_categoryContainerWidth);
        }

        // PORTED_RVA: 0x4e16ad0
        protected override void OnHide()
        {
            foreach (PlayerShopCategoryBlockController block in _blocks)
            {
                block.Hide();
            }
            DisposeContent();
        }

        // PORTED_RVA: 0x4e16c10
        protected override void OnDeactivate()
        {
            _selection.Selected -= OnCategorySelected;
            _buttonContainer.Button.onClick.RemoveListener(OnCategoryClick);
            DisposeContent();
        }
    }
}
