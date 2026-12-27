// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryGradeUpController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Barracks.LevelUpDialog
{
    public class MercenaryGradeUpController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Barracks.LevelUpDialog.MercenaryGradeUpContainer _container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Models.Model.Mercenaries.Mercenary.IMercenary _currentMercenary;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.ControllerBase> _dialogStateSelection;
        private global::Assets.Core.Game.Dialogs.Barracks.MercenaryContractItemController _resourceViewPrefab;
        private global::Assets.Core.Game.Dialogs.Barracks.MercenaryContractItemController _currentContractPrefab;
        private global::Models.Model.Mercenaries.MercenaryContract.MercenaryContractDescription _currentSyncContractDescription;
        private global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription _currentMercenaryDescription;
        private global::Assets.Core.Game.Dialogs.Barracks.BarracksMercenaryViewDescription _barracksViewDescription;

        // PORTED_RVA: 0x52c41b0
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Models.Model.Mercenaries.Mercenary.IMercenary currentMercenary, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.ControllerBase> dialogStateSelection, global::Assets.Core.Game.Dialogs.Barracks.BarracksMercenaryViewDescription barracksViewDescription)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _manager = manager;
            _currentMercenary = currentMercenary;
            _barracksViewDescription = barracksViewDescription;
            _currentMercenaryDescription = _manager.References.NewMercenariesDescription.Mercenaries[_currentMercenary.Id];
            _dialogStateSelection = dialogStateSelection;
            _resourceViewPrefab = _manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other).GetComponent<global::Assets.Core.Game.Dialogs.Barracks.MercenaryContractItemController>("prefab_MercenaryContractItemView");
            UpdateContracts();
            _container.ApplyButton.interactable = GetApplyButtonInteractableByExistContracts();
            _dialogStateSelection.Selected += OnStateSelected;
            _container.ApplyButton.onClick.AddListener(OnApplyContract);
            _manager.Player.NewMercenaries.ContractsUpdated += OnContractsUpdated;
        }

        // PORTED_RVA: 0x52c4c44
        private void OnContractsUpdated()
        {
            _container.ApplyButton.interactable = GetApplyButtonInteractableByExistContracts();
        }

        // PORTED_RVA: 0x52c4958
        private bool GetApplyButtonInteractableByExistContracts()
        {
            if (_currentSyncContractDescription == null)
            {
                return false;
            }
            int contractsAmount = _currentMercenary.Description.Grades[_currentMercenary.Grade.Value].ContractsAmount;
            var contract = _manager.Player.NewMercenaries.GetMercenaryContractById(_currentSyncContractDescription.Id);
            if (contract.IsLeft)
            {
                return false;
            }
            return contract.AsRight.Amount >= contractsAmount;
        }

        // PORTED_RVA: 0x52c4c74
        private void OnStateSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.ControllerBase> self, global::Assets.Core.Game.ControllerBase olditem, global::Assets.Core.Game.ControllerBase newitem)
        {
            if (_currentContractPrefab == null || olditem == newitem)
            {
                return;
            }
            bool isSelected = _dialogStateSelection.Item == this;
            if (isSelected)
            {
                _container.BuyButton.interactable = false;
            }
            _container.ApplyButton.interactable = false;
            _currentContractPrefab.SetVisible(isSelected);
            if (isSelected)
            {
                UpdateView();
            }
        }

        // PORTED_RVA: 0x52c4db8
        private void UpdateView()
        {
            int grade = _currentMercenary.Grade.Value;
            if (grade < 0 || grade >= _currentMercenaryDescription.GradesDescription.Count)
            {
                return;
            }
            var gradeDescription = _currentMercenaryDescription.GradesDescription[grade];
            bool unlocked = gradeDescription.UnlockRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            string maxLevelTerm = global::I2.Loc.LocalizationManager.GetTermTranslation(_barracksViewDescription.LevelUpDialogMaxLevelTerm);
            _container._currentMaxLevel.text = string.Format(maxLevelTerm, gradeDescription.CurrentMaxLevel.ToString());
            _container._newMaxLevel.text = string.Format(maxLevelTerm, gradeDescription.NewMaxLevel.ToString());
            _container.LockedPanel.SetSafeActive(!unlocked);
            _container.LockText.Term = gradeDescription.LockLabel;
            _container.BottomTip.Term = gradeDescription.BottomTip;
            _container.ApplyButton.interactable = unlocked && GetApplyButtonInteractableByExistContracts();
            _container.BuyButton.interactable = unlocked;
            _container.ApplyButton.gameObject.SetSafeActive(unlocked);
            _container.BuyButton.gameObject.SetSafeActive(unlocked);
        }

        // PORTED_RVA: 0x52c451c
        private void UpdateContracts()
        {
            if (_currentMercenary == null)
            {
                return;
            }
            foreach (var contractDescription in global::Models.Model.Mercenaries.MercenaryContract.MercenaryContractDescription.Enum)
            {
                if (contractDescription.Mercenary.Id == _currentMercenary.Id)
                {
                    var contractItem = global::UnityEngine.Object.Instantiate(_resourceViewPrefab, _container.ContractsContainer);
                    contractItem.Init(_manager, contractDescription, _currentMercenary);
                    _currentSyncContractDescription = contractDescription;
                    _currentContractPrefab = contractItem;
                    break;
                }
            }
        }

        // PORTED_RVA: 0x52c5244
        private async void OnApplyContract()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            _container.ApplyButton.interactable = false;
            await global::Assets.Core.Models.NewMercenaries.MercenariesSender.UseContract(_manager.Player, _currentMercenary.Id);
        }

        // PORTED_RVA: 0x52c52ec
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            _dialogStateSelection.Selected -= OnStateSelected;
            _container.ApplyButton.onClick.RemoveListener(OnApplyContract);
            _manager.Player.NewMercenaries.ContractsUpdated -= OnContractsUpdated;
        }

        public MercenaryGradeUpController() { }
    }
}
