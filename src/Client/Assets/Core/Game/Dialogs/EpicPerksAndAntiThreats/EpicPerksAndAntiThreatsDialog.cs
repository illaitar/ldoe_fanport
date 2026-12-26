// PORTED_CLASS: Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats.EpicPerksAndAntiThreatsDialog
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats
{
    public class EpicPerksAndAntiThreatsDialog : DialogController
    {
        [SerializeField]
        private EpicPerksAndAntiThreatsDialogContainer _container;
        private PerksDialogViewDescription _viewDescription;
        private PlayerStorageModel _storageModel;
        private Player _player;
        private Arguments _arguments;
        private PerkDescription _selectedPerk;
        private SlotDescription _selectedSlot;
        private const float _doubleClickTimeInSeconds = 0.25f;
        private float _timeLastClickOnPerk;
        private PerkDescription _lastClickedPerk;
        private float _timeLastClickOnSlot;
        private SlotDescription _lastClickedSlot;

        // PORTED_RVA: 0x51eba04
        public override string DialogId => "epic_perks_and_anti_threats_dialog";

        // PORTED_RVA: 0x51eba44
        protected override void OnInit()
        {
            _viewDescription = new PerksDialogViewDescription(DialogDescription.Params);
            _storageModel = Manager.Player.PlayerStorages.GetModel("epic_perks_and_anti_threats_dialog_model");
            _player = Manager.Player;
            _arguments = new Arguments();
            _arguments.AddEntity("player", _player);
            _arguments.AddEntity("location", Manager.LocationsManager.Current);
            _container.PerksListingController.Init(Manager, _arguments, _viewDescription);
            _container.SlotsPanelController.Init(Manager, _arguments, _viewDescription, _storageModel);
            AddListeners();
        }

        // PORTED_RVA: 0x51ec63c
        protected override void OnShow()
        {
            _container.Root.SetActive(true);
            UpdateData(_selectedPerk, _selectedSlot);
            DrawWindow();
        }

        // PORTED_RVA: 0x51ec67c
        private void UpdateData(PerkDescription selectedPerk, SlotDescription selectedSlot)
        {
            _selectedPerk = selectedPerk;
            _selectedSlot = selectedSlot;
            bool isApplyUnlocked = _container.SlotsPanelController.HasFreeSlot() && _viewDescription.AccessRequirement.Check(_player, _arguments);
            _container.PerksListingController.UpdateData(isApplyUnlocked, _selectedPerk);
            _container.SlotsPanelController.UpdateData(_selectedSlot, _selectedPerk);
        }

        // PORTED_RVA: 0x51ec7ec
        private void DrawWindow()
        {
            _container.PerksListingController.Show();
            _container.SlotsPanelController.Show();
        }

        // PORTED_RVA: 0x51ec3e4
        private void AddListeners()
        {
            _container.CloseButton.onClick.AddListener(OnCloseButtonClicked);
            _container.PerksListingController.ApplyButtonClicked += OnApplyButtonClicked;
            _container.PerksListingController.DropdownValueChanged += OnDropdownValueChanged;
            _container.PerksListingController.PerkSelected += OnPerkSelected;
            _container.SlotsPanelController.ResetButtonClicked += OnResetButtonClicked;
            _container.SlotsPanelController.SlotSelected += OnSlotSelected;
        }

        // PORTED_RVA: 0x51ecd98
        private void RemoveListeners()
        {
            _container.CloseButton.onClick.RemoveListener(OnCloseButtonClicked);
            _container.PerksListingController.ApplyButtonClicked -= OnApplyButtonClicked;
            _container.PerksListingController.DropdownValueChanged -= OnDropdownValueChanged;
            _container.PerksListingController.PerkSelected -= OnPerkSelected;
            _container.SlotsPanelController.ResetButtonClicked -= OnResetButtonClicked;
            _container.SlotsPanelController.SlotSelected -= OnSlotSelected;
        }

        // PORTED_RVA: 0x51ed34c
        private void OnDropdownValueChanged()
        {
            ResetSelection();
        }

        // PORTED_RVA: 0x51ed38c
        private void OnPerkSelected(PerkDescription perk)
        {
            float time = Time.time;
            if (_lastClickedPerk == perk)
            {
                float prevTime = _timeLastClickOnPerk;
                _timeLastClickOnPerk = time;
                _lastClickedPerk = perk;
                if (time - prevTime <= _doubleClickTimeInSeconds && _container.SlotsPanelController.HasFreeSlot())
                {
                    SetPerkInFreeSlot(perk);
                    return;
                }
            }
            else
            {
                _timeLastClickOnPerk = time;
                _lastClickedPerk = perk;
            }

            PerkDescription selectedPerk = _selectedPerk == perk ? null : perk;
            SlotDescription selectedSlot = selectedPerk == null ? null : _container.SlotsPanelController.GetSlotWithPerk(selectedPerk);
            UpdateData(selectedPerk, selectedSlot);
            DrawWindow();
        }

        // PORTED_RVA: 0x51ed6c8
        private void OnSlotSelected(SlotDescription slot, PerkDescription perkInSlot)
        {
            float time = Time.time;
            bool isDoubleClick = _lastClickedSlot == slot && time - _timeLastClickOnSlot <= _doubleClickTimeInSeconds;
            _timeLastClickOnSlot = time;
            _lastClickedSlot = slot;
            if (perkInSlot != null && isDoubleClick)
            {
                DeletePerkFromSlot(slot, perkInSlot);
                return;
            }
            if (perkInSlot == null)
            {
                if (_selectedPerk == null || _selectedPerk.IsApplied(_player))
                {
                    return;
                }
                SetPerkInSlot(_selectedPerk, slot);
                return;
            }
            if (_selectedPerk == perkInSlot)
            {
                perkInSlot = null;
                slot = null;
            }
            UpdateData(perkInSlot, slot);
            DrawWindow();
        }

        // PORTED_RVA: 0x51ed984
        private void OnResetButtonClicked(SlotDescription slot, PerkDescription perk)
        {
            DeletePerkFromSlot(slot, perk);
        }

        // PORTED_RVA: 0x51ed7c8
        private void DeletePerkFromSlot(SlotDescription slot, PerkDescription perk)
        {
            _container.SlotsPanelController.RemovePerk(perk, slot);
            UpdateData(null, null);
            DrawWindow();
        }

        // PORTED_RVA: 0x51edb54
        private void OnApplyButtonClicked(PerkDescription perk)
        {
            SetPerkInFreeSlot(perk);
        }

        // PORTED_RVA: 0x51ed47c
        private void SetPerkInFreeSlot(PerkDescription perk)
        {
            SlotDescription firstFreeSlot = _container.SlotsPanelController.GetFirstFreeSlot();
            if (firstFreeSlot == null)
            {
                return;
            }
            _container.SlotsPanelController.AddPerk(perk, firstFreeSlot);
            UpdateData(null, null);
            DrawWindow();
        }

        // PORTED_RVA: 0x51ed93c
        private void SetPerkInSlot(PerkDescription perk, SlotDescription slot)
        {
            if (slot == null)
            {
                return;
            }
            _container.SlotsPanelController.AddPerk(perk, slot);
            UpdateData(null, null);
            DrawWindow();
        }

        // PORTED_RVA: 0x51ed36c
        private void ResetSelection()
        {
            UpdateData(null, null);
            DrawWindow();
        }

        // PORTED_RVA: 0x51edeb8
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x51eded0
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x51edef8
        private void OnCloseButtonClicked()
        {
            CloseWindow();
        }

        // PORTED_RVA: 0x51edf3c
        protected override void OnNativeReturn()
        {
            CloseWindow();
        }

        // PORTED_RVA: 0x51edefc
        private void CloseWindow()
        {
            Hide();
            Manager.ModelView.DialogsModel.HideDialog();
        }

        // PORTED_RVA: 0x51edf40
        protected override void OnDispose()
        {
            RemoveListeners();
            _container.PerksListingController.Dispose();
            _container.SlotsPanelController.Dispose();
        }

        // PORTED_RVA: 0x51edf8c
        public EpicPerksAndAntiThreatsDialog()
        {
        }
    }
}
