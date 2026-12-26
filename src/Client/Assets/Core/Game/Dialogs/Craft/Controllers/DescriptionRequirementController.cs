// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Controllers.DescriptionRequirementController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;
using TMPro;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Game.UI.State;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Recipe;
using Assets.Core.Models.Research;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;

namespace Assets.Core.Game.Dialogs.Craft.Controllers
{
    public class DescriptionRequirementController : ControllerBase
    {
        [Space]
        [SerializeField]
        private CustomText _requirementLabel;
        [SerializeField]
        private StateGroup _reasonState;
        private GameManager _manager;
        private CraftViewModel _craftViewModel;
        private RecipeDescription _recipe;
        private IResearch _research;
        private IRequirementObserver _requirementObserver;
        private IRequirement _researchRequirement;

        // PORTED_RVA: 0x521c19c
        public void Init(GameManager manager, CraftViewModel craftViewModel)
        {
            _manager = manager;
            _craftViewModel = craftViewModel;
            _craftViewModel.RecipeSelection.Selected += OnRecipeSelectionChanged;
        }

        // PORTED_RVA: 0x521c6ec
        public void OnShow()
        {
            UpdateState();
        }

        // PORTED_RVA: 0x521cf30
        private void OnRecipeSelectionChanged(Selection<RecipeDescription> self, RecipeDescription oldItem, RecipeDescription newItem)
        {
            Detach();
            _recipe = newItem;
            _research = _manager.Player.Researches[_recipe.Research];
            _researchRequirement = _research.Description.Requirement;
            _requirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(_researchRequirement.Type, new object[] { _manager.Player, _researchRequirement });
            _requirementObserver.Changed += OnRequirementChanged;
            _research.OnDiscover += OnResearched;
            _requirementObserver.Attach();
            UpdateState();
        }

        // PORTED_RVA: 0x521d67c
        private void OnResearched(IResearch research)
        {
            UpdateState();
        }

        // PORTED_RVA: 0x521d680
        private void OnRequirementChanged(IRequirementObserver observer)
        {
            UpdateState();
        }

        // PORTED_RVA: 0x521cb18
        private void UpdateState()
        {
            if (!_research.Discovered || !_requirementObserver.Check())
            {
                _reasonState.State = 0;
                _requirementLabel.text = _research.Description.GetReasonDescriptionLocalized(_manager.Player);
            }
            else if (_recipe.LimitRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                _reasonState.State = 2;
            }
            else
            {
                _reasonState.State = 1;
                _requirementLabel.text = _research.Description.GetReasonDescriptionLocalized(_manager.Player);
            }
        }

        // PORTED_RVA: 0x521d454
        private void Detach()
        {
            if (_research != null)
            {
                _research.OnDiscover -= OnResearched;
            }
            if (_requirementObserver != null)
            {
                _requirementObserver.Changed -= OnRequirementChanged;
                _requirementObserver.Detach();
            }
        }

        // PORTED_RVA: 0x521d684
        public override void Dispose()
        {
            _craftViewModel.RecipeSelection.Selected -= OnRecipeSelectionChanged;
            Detach();
        }

        // PORTED_RVA: 0x521d730
        public DescriptionRequirementController()
        {
        }
    }
}
