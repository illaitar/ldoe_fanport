// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Controllers.CraftScrollItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using OneP.InfinityScrollView;
using Assets.Core.Manager;
using Assets.Core.Game.UI.InfinityScrollView.Script;
using Assets.Core.Game.Dialogs.Craft.InfinityScroll;
using Assets.Core.Models.Recipe;
using Extensions;

namespace Assets.Core.Game.Dialogs.Craft.Controllers
{
    public class CraftScrollItemController : InfinityBaseItem
    {
        [SerializeField]
        private List<ResearchItemController> _craftItems;
        private CraftViewModel _viewModel;

        private List<List<RecipeDescription>> Collection
        {
            // PORTED_RVA: 0x5218158
            get => (List<List<RecipeDescription>>)InfinityScrollView.GetCollection();
        }

        // PORTED_RVA: 0x5218248
        public override void Init(IInfinityScrollView infinity, GameManager manager, ICollection collection)
        {
            InfinityScrollView = infinity;
            _viewModel = (CraftViewModel)((InfinityCraftScrollView)infinity).ViewModel;
            Manager = manager;
        }

        // PORTED_RVA: 0x5218388
        public override void Reload(int index)
        {
            base.Reload(index);
            DisposePrevItems();
            RedrawView(Collection[index]);
        }

        // PORTED_RVA: 0x5218408
        private void DisposePrevItems()
        {
            foreach (var item in _craftItems)
            {
                item.Dispose();
            }
        }

        // PORTED_RVA: 0x521853c
        private void RedrawView(List<RecipeDescription> recipeDescriptions)
        {
            for (int i = 0; i < _craftItems.Count; i++)
            {
                var item = _craftItems[i];
                if (i < recipeDescriptions.Count)
                {
                    item.Init(Manager, recipeDescriptions[i], _viewModel);
                }
                item.gameObject.SetSafeActive(i < recipeDescriptions.Count);
            }
        }

        // PORTED_RVA: 0x5218a3c
        public override void Dispose()
        {
            base.Dispose();
            DisposePrevItems();
            CallDisposed();
        }

        // PORTED_RVA: 0x5218a64
        public CraftScrollItemController()
        {
        }
    }
}
