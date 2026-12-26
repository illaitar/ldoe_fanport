// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Controllers.ResearchItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager;
using Assets.Core.Game.Dialogs.Craft.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Models.Recipe;
using Assets.Core.Models.Research;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Game.Dialogs.Craft.Controllers
{
    public class ResearchItemController : ControllerBase
    {
        public ResearchItemContainer ResearchItemContainer;
        private GameManager _manager;
        private CraftViewModel _craftViewModel;
        private RecipeDescription _recipeDescription;
        private RecipeViewDescription _recipeViewDescription;
        private ResearchDescription _researchDescription;
        private IResearch _research;

        public string RecipeId
        {
            // PORTED_RVA: 0x5220380
            get => InitedController ? _recipeDescription.Id : string.Empty;
        }

        // PORTED_RVA: 0x5218660
        public void Init(GameManager manager, RecipeDescription recipeDescription, CraftViewModel craftViewModel)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _manager = manager;
            _craftViewModel = craftViewModel;
            _recipeDescription = recipeDescription;
            _recipeViewDescription = manager.References.RecipesView[_recipeDescription.Id];
            _researchDescription = manager.References.Researches[_recipeDescription.Research];
            _research = manager.Player.Researches[_researchDescription.Id];
            ResearchItemContainer.NameLocalize.Term = _recipeViewDescription.StackViewDescription.Name;
            ResearchItemContainer.Icon.sprite = manager.LoadManager.GetSprite(_recipeViewDescription.StackViewDescription.Sprite);
            ResearchItemContainer.Icon.SetNativeSize();
            WeaponStackSlotsHelper.GetElementalAttackViewDescription(manager.References, _recipeViewDescription.StackViewDescription.Id)
                .Draw(ResearchItemContainer, _manager.LoadManager.GetSprite);
            ResearchItemContainer.UIElementObject.ChangeUIId("craft_cell_" + _recipeDescription.Id);
            if (!_researchDescription.CheckShow(_manager.Player))
            {
                CachedGo.SetActive(false);
            }
            UpdateView();
            AttachListeners();
            CallInited();
        }

        // PORTED_RVA: 0x52203b8
        private void UpdateView()
        {
            switch (_research.GetRecipeState(_manager.Player))
            {
                case RecipeState.NotAvailable:
                    SetNotAvailable();
                    break;
                case RecipeState.NewNotViewed:
                    SetNotViewed();
                    break;
                case RecipeState.Viewed:
                    SetViewed();
                    break;
            }
            if (_craftViewModel.RecipeSelection.Item == _recipeDescription)
            {
                AddForRecipeSelectedStatus();
            }
        }

        // PORTED_RVA: 0x52204e8
        private void AttachListeners()
        {
            ResearchItemContainer.Button.onClick.AddListener(OnClick);
            _craftViewModel.RecipeSelection.Selected += OnSelectionChanged;
        }

        // PORTED_RVA: 0x52208b8
        private void DetachListeners()
        {
            ResearchItemContainer.Button.onClick.RemoveListener(OnClick);
            _craftViewModel.RecipeSelection.Selected -= OnSelectionChanged;
        }

        // PORTED_RVA: 0x52209c8
        private void Select()
        {
            SetIsNotNew();
            UpdateView();
        }

        // PORTED_RVA: 0x5220b50
        private void SelectionClear()
        {
            if (_research.Discovered && _researchDescription.Requirement.Check(_manager.Player))
            {
                if (_research.CheckIsNew(_manager.Player))
                {
                    SetNotViewed();
                }
                else
                {
                    SetViewed();
                }
            }
            else
            {
                SetNotAvailable();
            }
            UpdateNewState();
        }

        // PORTED_RVA: 0x5220d44
        private void UpdateNewState()
        {
            if (_research.CheckIsNew(_manager.Player))
            {
                SetNotViewed();
            }
        }

        // PORTED_RVA: 0x52209e0
        private void SetIsNotNew()
        {
            if (_research.CheckIsNew(_manager.Player))
            {
                _research.SetViewed();
                ResearchItemContainer.NewRecipeGo.SetSafeActive(false);
                ResearchItemContainer.NameLabel.enabled = true;
            }
        }

        // PORTED_RVA: 0x52205f8
        private void SetNotAvailable()
        {
            ResearchItemContainer.Background.sprite = ResearchItemContainer.Inactive;
            ResearchItemContainer.Background.SetAlpha(0.5f);
            ResearchItemContainer.Icon.SetAlpha(0.5f);
            ResearchItemContainer.SetElementalModifierAlpha(0.5f);
            ResearchItemContainer.NameLabel.color = ResearchItemContainer.LockedTextColor;
            ResearchItemContainer.NameLabel.enabled = true;
            if (ResearchItemContainer.NewRecipeGo.activeSelf)
            {
                ResearchItemContainer.NewRecipeGo.SetActive(false);
            }
        }

        // PORTED_RVA: 0x52206b8
        private void SetNotViewed()
        {
            ResearchItemContainer.Background.sprite = ResearchItemContainer.Inactive;
            ResearchItemContainer.Background.SetAlpha(1f);
            ResearchItemContainer.Icon.SetAlpha(1f);
            ResearchItemContainer.SetElementalModifierAlpha(0.7f);
            ResearchItemContainer.NameLabel.enabled = false;
            if (!ResearchItemContainer.NewRecipeGo.activeSelf)
            {
                ResearchItemContainer.NewRecipeGo.SetActive(true);
            }
        }

        // PORTED_RVA: 0x5220ea8
        private void SetNotBought()
        {
            ResearchItemContainer.Background.sprite = ResearchItemContainer.Inactive;
            ResearchItemContainer.Background.SetAlpha(1f);
            ResearchItemContainer.Icon.SetAlpha(1f);
            ResearchItemContainer.SetElementalModifierAlpha(0.7f);
            ResearchItemContainer.NameLabel.color = ResearchItemContainer.DefaultTextColor;
            ResearchItemContainer.NameLabel.enabled = true;
            if (ResearchItemContainer.NewRecipeGo.activeSelf)
            {
                ResearchItemContainer.NewRecipeGo.SetActive(false);
            }
        }

        // PORTED_RVA: 0x522075c
        private void SetViewed()
        {
            ResearchItemContainer.Background.sprite = ResearchItemContainer.ActiveSpecial;
            ResearchItemContainer.Background.SetAlpha(1f);
            ResearchItemContainer.Icon.SetAlpha(1f);
            ResearchItemContainer.SetElementalModifierAlpha(0.7f);
            ResearchItemContainer.NameLabel.color = ResearchItemContainer.DefaultTextColor;
            ResearchItemContainer.NameLabel.enabled = true;
            if (ResearchItemContainer.NewRecipeGo.activeSelf)
            {
                ResearchItemContainer.NewRecipeGo.SetActive(false);
            }
        }

        // PORTED_RVA: 0x5220820
        private void AddForRecipeSelectedStatus()
        {
            ResearchItemContainer.Background.sprite = ResearchItemContainer.Active;
            ResearchItemContainer.Background.SetAlpha(1f);
            ResearchItemContainer.NameLabel.color = ResearchItemContainer.DefaultTextColor;
            ResearchItemContainer.NewRecipeGo.SetSafeActive(false);
            ResearchItemContainer.NameLabel.enabled = true;
        }

        // PORTED_RVA: 0x5220f6c
        private void OnClick()
        {
            _manager.SoundManager.PlaySound("sounds/interface/main_click");
            _craftViewModel.RecipeSelection.Item = _recipeDescription;
        }

        // PORTED_RVA: 0x5220ff8
        private void OnSelectionChanged(Selection<RecipeDescription> self, RecipeDescription oldItem, RecipeDescription newItem)
        {
            if (oldItem == _recipeDescription)
            {
                SelectionClear();
            }
            if (newItem == _recipeDescription)
            {
                Select();
            }
        }

        // PORTED_RVA: 0x522104c
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            DetachListeners();
        }

        // PORTED_RVA: 0x5221074
        public ResearchItemController()
        {
        }
    }
}
