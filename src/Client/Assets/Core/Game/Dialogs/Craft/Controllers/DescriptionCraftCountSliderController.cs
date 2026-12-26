// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Controllers.DescriptionCraftCountSliderController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Dialogs.Craft.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Recipe;

namespace Assets.Core.Game.Dialogs.Craft.Controllers
{
    public class DescriptionCraftCountSliderController : ControllerBase
    {
        public DescriptionCraftCountSliderContainer Container;
        private const int MaxCraftCountAtOnce = 20;
        private const int MinCraftCountAvailable = 1;
        private Selection<RecipeDescription> _selection;
        private CraftViewModel _craftViewModel;

        // PORTED_RVA: 0x521bc90
        public void Init(GameManager manager, IMainSceneController sceneController, CraftViewModel craftViewModel)
        {
            Container.OnSliderValueChanged += ContainerOnSliderValueChanged;
            _craftViewModel = craftViewModel;
            _craftViewModel.SetAmount(MinCraftCountAvailable);
            _selection = _craftViewModel.RecipeSelection;
            _selection.Selected += OnSelectionChanged;
        }

        // PORTED_RVA: 0x521be9c
        public void SetMaxCraftCount(int maxCraftCount)
        {
            Container.SetMaxSliderValue(maxCraftCount);
        }

        // PORTED_RVA: 0x521bf10
        public void ShowSlider(bool value)
        {
            Container.ShowSlider(value);
        }

        // PORTED_RVA: 0x5215d18
        public void ResetSliderCount()
        {
            _craftViewModel.SetAmount(MinCraftCountAvailable);
            ContainerOnSliderValueChanged(this, MinCraftCountAvailable);
            Container.SetSliderValue(MinCraftCountAvailable);
        }

        // PORTED_RVA: 0x521bfd0
        private void OnSelectionChanged(Selection<RecipeDescription> self, RecipeDescription oldItem, RecipeDescription newItem)
        {
            ResetSliderCount();
        }

        // PORTED_RVA: 0x521bf5c
        private void ContainerOnSliderValueChanged(object sender, int sliderValue)
        {
            _craftViewModel.SetAmount(sliderValue);
        }

        // PORTED_RVA: 0x521bfd4
        public override void Dispose()
        {
            Container.OnSliderValueChanged -= ContainerOnSliderValueChanged;
            _selection.Selected -= OnSelectionChanged;
        }

        // PORTED_RVA: 0x521c180
        public DescriptionCraftCountSliderController()
        {
        }
    }
}
