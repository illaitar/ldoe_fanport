// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.TutorialDialogPageController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.OverlayDialogs.TutorialDialog;
using Assets.Core.Game.Shop.Containers.Packs;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class TutorialDialogPageController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly TutorialDialogContainer _tutorialDialogContainer;
        private readonly TutorialSubDialogDescription _description;
        private readonly Selection<ITutorialSubDialogPageDescription> _pageSelection;
        private readonly List<ShopPackBannerPointContainer> _pointContainers;
        private readonly ShopPackBannerPointContainer _pointerPrefab;
        private readonly Button _backgroundButton;
        private readonly string _contentView;
        private int _currentPage;

        // PORTED_RVA: 0x4f1d10c
        public TutorialDialogPageController(
            GameManager manager,
            TutorialDialogContainer tutorialDialogContainer,
            Selection<ITutorialSubDialogPageDescription> pageSelection,
            TutorialSubDialogDescription description,
            Button backgroundButton,
            string contentView)
        {
            _pointContainers = new List<ShopPackBannerPointContainer>();
            _manager = manager;
            _tutorialDialogContainer = tutorialDialogContainer;
            _pageSelection = pageSelection;
            _description = description;
            _backgroundButton = backgroundButton;
            _contentView = contentView;
            _pointerPrefab = _manager.LoadManager.GetLoader(LoaderType.Shop).GetComponent<ShopPackBannerPointContainer>("prefab_OfferPoint");
            _pointContainers = GetOrCreatePointers(_tutorialDialogContainer.PointContainers);
        }

        // PORTED_RVA: 0x4f1e260
        protected override void OnActivate()
        {
            UpdateView();
            UpdatePage(_currentPage);
            UpdateCurrentPoint(_currentPage);
            UpdateButtons(_currentPage);
            Attach();
        }

        // PORTED_RVA: 0x4f1e6d8
        protected override void OnDeactivate()
        {
            Detach();
        }

        // PORTED_RVA: 0x4f1e5e0
        private void Attach()
        {
            _tutorialDialogContainer.LeftButton.onClick.AddListener(OnLeftButtonClick);
            _tutorialDialogContainer.RightButton.onClick.AddListener(OnRightButtonClick);
        }

        // PORTED_RVA: 0x4f1e6dc
        private void Detach()
        {
            _tutorialDialogContainer.LeftButton.onClick.RemoveListener(OnLeftButtonClick);
            _tutorialDialogContainer.RightButton.onClick.RemoveListener(OnRightButtonClick);
        }

        // PORTED_RVA: 0x4f1e3b8
        private void UpdatePage(int currentPage)
        {
            _pageSelection.Item = _description.Pages[currentPage];
        }

        // PORTED_RVA: 0x4f1e7d4
        private void OnLeftButtonClick()
        {
            _currentPage = Mathf.Clamp(_currentPage - 1, 0, _description.Pages.Count - 1);
            UpdatePage(_currentPage);
            UpdateCurrentPoint(_currentPage);
            UpdateButtons(_currentPage);
        }

        // PORTED_RVA: 0x4f1e8ec
        private void OnRightButtonClick()
        {
            _currentPage = Mathf.Clamp(_currentPage + 1, 0, _description.Pages.Count - 1);
            UpdatePage(_currentPage);
            UpdateCurrentPoint(_currentPage);
            UpdateButtons(_currentPage);
            if (_currentPage == _description.Pages.Count - 1)
            {
                _backgroundButton.interactable = true;
            }
        }

        // PORTED_RVA: 0x4f1e514
        private void UpdateButtons(int currentPage)
        {
            int count = _description.Pages.Count;
            _tutorialDialogContainer.LeftButton.gameObject.SetSafeActive(currentPage > 0 && count > 1);
            _tutorialDialogContainer.RightButton.gameObject.SetActive(count >= 2 && currentPage < count - 1);
        }

        // PORTED_RVA: 0x4f1dec4
        private List<ShopPackBannerPointContainer> GetOrCreatePointers(List<ShopPackBannerPointContainer> pointContainers)
        {
            List<ShopPackBannerPointContainer> result = new List<ShopPackBannerPointContainer>(pointContainers.Count);
            for (int i = 0; i < pointContainers.Count; i++)
            {
                ShopPackBannerPointContainer item = pointContainers[i];
                item.gameObject.SetSafeActive(true);
                result.Add(item);
            }

            int pagesCount = _description.Pages.Count;
            if (result.Count < pagesCount)
            {
                for (int i = result.Count; i < pagesCount; i++)
                {
                    ShopPackBannerPointContainer point = Object.Instantiate(_pointerPrefab, _tutorialDialogContainer.PointRoot);
                    point.gameObject.SetSafeActive(true);
                    result.Add(point);
                }
            }
            else
            {
                for (int i = result.Count - 1; i >= pagesCount; i--)
                {
                    result[i].gameObject.SetSafeActive(false);
                }
            }

            return result;
        }

        // PORTED_RVA: 0x4f1e444
        private void UpdateCurrentPoint(int currentPage)
        {
            for (int i = 0; i < _pointContainers.Count && i < _description.Pages.Count; i++)
            {
                _pointContainers[i].StateControl.SetState(currentPage != i ? 1 : 0);
            }
        }

        // PORTED_RVA: 0x4f1e29c
        private void UpdateView()
        {
            int count = _description.Pages.Count;
            _tutorialDialogContainer.PointRoot.gameObject.SetSafeActive(count > 1);
            if (count > 1 && LdoePlayerPrefs.GetInt("tutorial_dialog_" + _contentView + "_showed") == 0)
            {
                _backgroundButton.interactable = false;
            }
        }
    }
}
