// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Controllers.ResearchItemsPanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Assets.Core.Manager;
using Assets.Core.Game.Dialogs.Craft.Containers;
using Assets.Core.Models.Recipe;
using Extensions;

namespace Assets.Core.Game.Dialogs.Craft.Controllers
{
    public class ResearchItemsPanelController : ControllerBase
    {
        public ResearchItemsPanelContainer Container;
        private const int _recipesInRowCount = 5;
        private GameManager _manager;
        private CraftViewModel _craftViewModel;
        private List<List<RecipeDescription>> _recipePanelRowsCollection;

        // PORTED_RVA: 0x5215350
        public void Init(GameManager manager, CraftViewModel craftViewModel, IEnumerable<RecipeDescription> recipes)
        {
            _manager = manager;
            _craftViewModel = craftViewModel;
            _recipePanelRowsCollection = CalculateRecipePanelRows(recipes.ToList(), _recipesInRowCount);
            if (_craftViewModel.RecipeSelection.Item == null)
            {
                _craftViewModel.RecipeSelection.Item = _recipePanelRowsCollection[0][0];
            }
            InitScroll(_manager, _recipePanelRowsCollection);
            Container.Root.SetSafeActive(true);
            CallInited();
        }

        // PORTED_RVA: 0x52161ec
        public void UpdateScrollItems()
        {
            Container.ScrollView.ReloadAllCurrentItems();
        }

        // PORTED_RVA: 0x522107c
        private List<List<RecipeDescription>> CalculateRecipePanelRows(List<RecipeDescription> recipes, int recipesInRowCount)
        {
            int count = recipes.Count;
            int rowsCount = Mathf.CeilToInt((float)count / recipesInRowCount);
            var rows = new List<List<RecipeDescription>>(rowsCount);
            for (int i = 0; i < rowsCount; i++)
            {
                int startIndex = i * recipesInRowCount;
                int endIndex = Mathf.Min(startIndex + recipesInRowCount - 1, count - 1);
                rows.Add(recipes.GetRange(startIndex, endIndex - startIndex + 1));
            }
            return rows;
        }

        // PORTED_RVA: 0x5221240
        private void InitScroll(GameManager manager, ICollection collection)
        {
            var scrollView = Container.ScrollView;
            scrollView.ViewModel = _craftViewModel;
            scrollView.SetCollection(manager, collection);
            scrollView.SetScroll(Container.ContentScrollRect);
            scrollView.Content = Container.SectionsContent;
            scrollView.Setup(collection.Count);
            scrollView.DetachCurrentScroll();
            scrollView.AttachCurrentScroll();
        }

        // PORTED_RVA: 0x52157e8
        public void SetScrollPosition(RecipeDescription receipt)
        {
            int rowIndex = FindPanelWithItem(receipt);
            var scrollView = Container.ScrollView;
            var content = scrollView.ScrollRect.content;
            content.anchoredPosition = new Vector2(content.anchoredPosition.x, scrollView.itemSize * rowIndex);
            scrollView.UpdateByScrollPosition();
        }

        // PORTED_RVA: 0x52213cc
        private int FindPanelWithItem(RecipeDescription receipt)
        {
            for (int i = 0; i < _recipePanelRowsCollection.Count; i++)
            {
                if (!_recipePanelRowsCollection[i].All(tempRecipe => tempRecipe != receipt))
                {
                    return i;
                }
            }
            return 0;
        }

        // PORTED_RVA: 0x52215c0
        public override void Dispose()
        {
            foreach (var item in Container.ScrollView.ItemsList)
            {
                item.Dispose();
            }
            CallDisposed();
        }

        // PORTED_RVA: 0x5221724
        public ResearchItemsPanelController()
        {
        }
    }
}
