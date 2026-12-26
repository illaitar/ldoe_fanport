// PORTED_CLASS: Assets.Core.Game.Dialogs.Extractor.ExtractorDifficultyTabController
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;

namespace Assets.Core.Game.Dialogs.Extractor
{
    public class ExtractorDifficultyTabController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly ExtractorDifficultyDescription _description;
        private readonly StaticResource _upgradeLevelPlayerResource;
        private readonly Selection<ExtractorDifficultyDescription> _previewSelection;
        private readonly Selection<ExtractorDifficultyDescription> _currentSelection;
        private readonly ExtractorDifficultyContainer _container;

        // PORTED_RVA: 0x517e5c0
        public ExtractorDifficultyTabController(
            GameManager manager,
            ExtractorDifficultyDescription description,
            StaticResource upgradeLevelPlayerResource,
            Selection<ExtractorDifficultyDescription> previewSelection,
            Selection<ExtractorDifficultyDescription> currentSelection,
            ExtractorDifficultyContainer container)
        {
            _manager = manager;
            _description = description;
            _upgradeLevelPlayerResource = upgradeLevelPlayerResource;
            _previewSelection = previewSelection;
            _currentSelection = currentSelection;
            _container = container;
        }

        // PORTED_RVA: 0x517f668
        protected override void OnActivate()
        {
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x517f8c0
        protected override void OnDeactivate()
        {
            Detach();
        }

        // PORTED_RVA: 0x517f6f0
        private void Attach()
        {
            _container.SelectButton.onClick.AddListener(OnSelectClicked);
            _previewSelection.Selected += OnPreviewSelectedChanged;
            _currentSelection.Selected += OnCurrentSelectedChanged;
            _upgradeLevelPlayerResource.AmountChanged += OnResourceChanged;
        }

        // PORTED_RVA: 0x517f8c4
        private void Detach()
        {
            _container.SelectButton.onClick.RemoveListener(OnSelectClicked);
            _previewSelection.Selected -= OnPreviewSelectedChanged;
            _currentSelection.Selected -= OnCurrentSelectedChanged;
            _upgradeLevelPlayerResource.AmountChanged -= OnResourceChanged;
        }

        // PORTED_RVA: 0x517fa94
        private void OnResourceChanged(IResource resource, double oldValue, double newValue)
        {
            if (CheckAvailable())
            {
                UpdateSelectedLockedState();
                UpdateDifficultyState();
                if (_previewSelection.Item == _description && _currentSelection.Item != _description)
                {
                    _currentSelection.Item = _description;
                }
            }
        }

        // PORTED_RVA: 0x517fc60
        private void OnCurrentSelectedChanged(
            Selection<ExtractorDifficultyDescription> self,
            ExtractorDifficultyDescription oldItem,
            ExtractorDifficultyDescription newItem)
        {
            UpdateSelectedLockedState();
        }

        // PORTED_RVA: 0x517fc64
        private void OnPreviewSelectedChanged(
            Selection<ExtractorDifficultyDescription> self,
            ExtractorDifficultyDescription oldItem,
            ExtractorDifficultyDescription newItem)
        {
            UpdatePreviewSelectedState();
        }

        // PORTED_RVA: 0x517fc68
        private void UpdatePreviewSelectedState()
        {
            _container.PreviewSelectedState.State = _previewSelection.Item == _description ? 1 : 0;
        }

        // PORTED_RVA: 0x517fb84
        private void UpdateSelectedLockedState()
        {
            int state = !CheckAvailable() ? 0 : (_currentSelection.Item == _description ? 1 : 2);
            _container.SelectedLockedState.State = state;
        }

        // PORTED_RVA: 0x517fcd4
        private void OnSelectClicked()
        {
            _previewSelection.Item = _description;
        }

        // PORTED_RVA: 0x517fb40
        private bool CheckAvailable()
        {
            return _upgradeLevelPlayerResource.GetAmount() >= _description.DifficultyLevel;
        }

        // PORTED_RVA: 0x517f680
        private void UpdateView()
        {
            _container.DescriptionTerm.Term = _description.Description;
            _container.NameTerm.Term = _description.Name;
            UpdateDifficultyState();
            UpdateSelectedLockedState();
            UpdatePreviewSelectedState();
        }

        // PORTED_RVA: 0x517fc08
        private void UpdateDifficultyState()
        {
            _container.DifficultyState.State = CheckAvailable() ? _description.DifficultyLevel + 1 : 0;
        }
    }
}
