// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Controllers.DescriptionBuyButtonController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Game.Dialogs.Craft.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Recipe;
using Assets.Core.Models.Research;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;

namespace Assets.Core.Game.Dialogs.Craft.Controllers
{
    public class DescriptionBuyButtonController : ControllerBase
    {
        public DescriptionBuyButtonContainer Container;
        private GameManager _manager;
        private SecondsRateModelView _secondRate;
        private Selection<RecipeDescription> _selection;
        private RecipeDescription _recipe;
        private IResearch _research;
        private IRequirementObserver _requirementObserver;
        private double _timeoutTs;
        private bool _needTick;

        // PORTED_RVA: 0x5218a6c
        public void Init(GameManager manager, CraftViewModel craftViewModel)
        {
            _manager = manager;
            _secondRate = _manager.ModelView.SecondsRate;
            _selection = craftViewModel.RecipeSelection;
            _selection.Selected += OnSelectionChanged;
            Container.Button.onClick.AddListener(OnButtonClick);
            Container.ShortcutTip.Init(_manager.InputController.InputSource, string.Empty);
            _needTick = false;
        }

        // PORTED_RVA: 0x5218c18
        public void Show()
        {
            UpdateButton();
            _secondRate.OnTick += OnSecondRateTick;
        }

        // PORTED_RVA: 0x5218ddc
        public void Hide()
        {
            _secondRate.OnTick -= OnSecondRateTick;
        }

        // PORTED_RVA: 0x5218e6c
        private void OnButtonClick()
        {
            _manager.SoundManager.PlaySound("sounds/interface/main_click");
            if (_recipe != null)
            {
                _recipe.BuyRecipe.BuyReward.Award(_manager.Player);
            }
        }

        // PORTED_RVA: 0x5218f78
        private void OnSelectionChanged(Selection<RecipeDescription> self, RecipeDescription oldItem, RecipeDescription newItem)
        {
            if (oldItem == newItem)
            {
                return;
            }
            RecipeDetach();
            _recipe = newItem;
            _research = _manager.Player.Researches[_recipe.Research];
            _timeoutTs = _recipe.BuyRecipe.ButtonTimeoutTsAmount.Generate(_manager.Player);
            _requirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(_recipe.BuyRecipe.BuyRequirement.Type, new object[] { _manager.Player, _recipe.BuyRecipe.BuyRequirement });
            UpdateButton();
            RecipeAttach(_research, _requirementObserver);
        }

        // PORTED_RVA: 0x5219588
        private void RecipeAttach(IResearch research, IRequirementObserver requirementObserver)
        {
            research.OnDiscover += OnResearched;
            requirementObserver.Completed += OnRequirementCompleted;
            requirementObserver.Incompleted += OnRequirementIncompleted;
            requirementObserver.Attach();
        }

        // PORTED_RVA: 0x5219828
        private void OnSecondRateTick()
        {
            if (_recipe != null && _recipe.BuyRecipe.CanBuy && _needTick && _manager.TsNow.Now > _timeoutTs)
            {
                UpdateButton();
            }
        }

        // PORTED_RVA: 0x5218cb0
        private void UpdateButton()
        {
            if (_recipe == null)
            {
                _needTick = false;
                return;
            }
            bool show = _recipe.BuyRecipe.CanBuy && _recipe.BuyRecipe.BuyRequirement.Check(_manager.Player);
            Container.RootGo.SetActive(show);
            _needTick = show && _recipe.BuyRecipe.NeedUpdate;
        }

        // PORTED_RVA: 0x52192bc
        private void RecipeDetach()
        {
            if (_research != null)
            {
                _research.OnDiscover -= OnResearched;
            }
            if (_requirementObserver != null)
            {
                _requirementObserver.Completed -= OnRequirementCompleted;
                _requirementObserver.Incompleted -= OnRequirementIncompleted;
                _requirementObserver.Detach();
            }
        }

        // PORTED_RVA: 0x5219918
        private void OnResearched(IResearch research)
        {
            UpdateButton();
        }

        // PORTED_RVA: 0x521991c
        private void OnRequirementIncompleted(IRequirementObserver observer)
        {
            UpdateButton();
        }

        // PORTED_RVA: 0x5219920
        private void OnRequirementCompleted(IRequirementObserver observer)
        {
            UpdateButton();
        }

        // PORTED_RVA: 0x5219924
        public override void Dispose()
        {
            RecipeDetach();
            Container.Button.onClick.RemoveListener(OnButtonClick);
            Container.ShortcutTip.Dispose();
            _selection.Selected -= OnSelectionChanged;
            _secondRate.OnTick -= OnSecondRateTick;
        }

        // PORTED_RVA: 0x5219ab0
        public DescriptionBuyButtonController()
        {
        }
    }
}
