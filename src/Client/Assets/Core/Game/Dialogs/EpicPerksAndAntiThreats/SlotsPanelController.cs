// PORTED_CLASS: Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats.SlotsPanelController
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats
{
    public class SlotsPanelController : ControllerBase
    {
        [SerializeField]
        private SlotsPanelContainer _container;
        private GameManager _manager;
        private Arguments _arguments;
        private PerksDialogViewDescription _description;
        private PlayerStorageModel _storageModel;
        private Dictionary<SlotDescription, SlotController> _descriptionControllerSlotPairs;
        private Dictionary<SlotDescription, PerkDescription> _slotPerksPairs;
        private SlotDescription _selectedSlot;
        private PerkDescription _selectedPerk;
        private Dictionary<string, object> _slotPerksPairsRaw;
        private const float _updateDelay = 1f;
        private const string _storageModelPath = "slot_perks_pairs";
        private float _timeCounter;

        // PORTED_RVA: 0x51ecce8
        // PORTED_RVA: 0x51ed29c
        public event Action<SlotDescription, PerkDescription> SlotSelected;

        // PORTED_RVA: 0x51ecc38
        // PORTED_RVA: 0x51ed1ec
        public event Action<SlotDescription, PerkDescription> ResetButtonClicked;

        // PORTED_RVA: 0x51ec2c4
        public void Init(GameManager manager, Arguments arguments, PerksDialogViewDescription description, PlayerStorageModel storageModel)
        {
            _manager = manager;
            _arguments = arguments;
            _description = description;
            _storageModel = storageModel;
            LoadPerksSlots();
            InitSlots();
            AddListeners();
            _slotPerksPairsRaw = new Dictionary<string, object>(_slotPerksPairs.Count);
        }

        // PORTED_RVA: 0x51f0888
        private void LoadPerksSlots()
        {
            _slotPerksPairs = new Dictionary<SlotDescription, PerkDescription>(_description.SlotDescriptions.Count);
            IDictionary<string, object> rawNode = _storageModel.PropertiesNode.TryGetNode(_storageModelPath);
            foreach (SlotDescription slot in _description.SlotDescriptions)
            {
                string perkId = rawNode.TryGetValue(slot.Id, out object value) ? Convert.ToString(value) : "";
                if (!string.IsNullOrEmpty(perkId))
                {
                    PerkDescription perk = _description.PerksDescriptions.FirstOrDefault(perkDescription => perkDescription.Id == perkId);
                    _slotPerksPairs[slot] = perk;
                }
                else
                {
                    _slotPerksPairs[slot] = null;
                }
            }
        }

        // PORTED_RVA: 0x51f0cc4
        private void InitSlots()
        {
            _descriptionControllerSlotPairs = new Dictionary<SlotDescription, SlotController>(_description.SlotDescriptions.Count);
            for (int i = 0; i < _container.SlotControllers.Count; i++)
            {
                SlotController slotController = _container.SlotControllers[i];
                SlotDescription slotDescription = _description.SlotDescriptions[i];
                slotController.Init(_manager, slotDescription, _arguments);
                _descriptionControllerSlotPairs.Add(_description.SlotDescriptions[i], _container.SlotControllers[i]);
            }
        }

        // PORTED_RVA: 0x51f0e8c
        private void AddListeners()
        {
            foreach (SlotController slotController in _container.SlotControllers)
            {
                slotController.Selected += OnSlotSelected;
            }
            _container.ResetButton.onClick.AddListener(OnResetButtonClicked);
        }

        // PORTED_RVA: 0x51ec838
        public bool HasFreeSlot()
        {
            return _slotPerksPairs.Any(slotPerkPar => slotPerkPar.Value == null && slotPerkPar.Key.AccessRequirement.Check(_manager.Player, _arguments));
        }

        // PORTED_RVA: 0x51edb58
        public SlotDescription GetFirstFreeSlot()
        {
            return _slotPerksPairs
                .Where(perksSlot => perksSlot.Value == null && perksSlot.Key.AccessRequirement.Check(_manager.Player, _arguments))
                .Select(perksSlot => perksSlot.Key)
                .FirstOrDefault();
        }

        // PORTED_RVA: 0x51ed4f0
        public SlotDescription GetSlotWithPerk(PerkDescription perk)
        {
            return _slotPerksPairs
                .Where(slotPerk => slotPerk.Value == perk)
                .Select(slotPerk => slotPerk.Key)
                .FirstOrDefault();
        }

        // PORTED_RVA: 0x51edcec
        public void AddPerk(PerkDescription perkDescription, SlotDescription slot)
        {
            if (slot == null || perkDescription == null)
            {
                return;
            }
            if (perkDescription.IsApplied(_manager.Player))
            {
                return;
            }
            _slotPerksPairs[slot] = perkDescription;
            perkDescription.AcceptReward.Award(_manager.Player, _arguments);
            _description.PerkAppliedReward?.Award(_manager.Player, _arguments);
            SavePerksSlots();
        }

        // PORTED_RVA: 0x51ed988
        public void RemovePerk(PerkDescription perkDescription, SlotDescription slot)
        {
            if (slot == null || perkDescription == null)
            {
                return;
            }
            if (!perkDescription.IsApplied(_manager.Player))
            {
                return;
            }
            _slotPerksPairs[slot] = null;
            perkDescription.ResetReward.Award(_manager.Player, _arguments);
            _description.PerkRemovedReward?.Award(_manager.Player, _arguments);
            SavePerksSlots();
        }

        // PORTED_RVA: 0x51ec904
        public void UpdateData(SlotDescription selectedSlot, PerkDescription selectedPerk)
        {
            _selectedSlot = selectedSlot;
            _selectedPerk = selectedPerk;
        }

        // PORTED_RVA: 0x51ec94c
        public void Show()
        {
            if (_description.AccessRequirement.Check(_manager.Player, _arguments))
            {
                ShowOpenPanel();
            }
            else
            {
                ShowBlockedPanel();
            }
        }

        // PORTED_RVA: 0x51f1288
        private void ShowOpenPanel()
        {
            _container.PanelWithSlotsStateGroup.State = _container.PanelWithSlotsStateOpen;
            ShowSlots();
            ShowConnections();
            ShowDescription();
            ShowButton();
        }

        // PORTED_RVA: 0x51f12d8
        private void ShowBlockedPanel()
        {
            _container.PanelWithSlotsStateGroup.State = _container.PanelWithSlotsStateBlocked;
            ShowButton();
            UpdateTimer();
        }

        // PORTED_RVA: 0x51f1318
        private void ShowSlots()
        {
            bool isReadyToApply = _selectedPerk != null && !_selectedPerk.IsApplied(_manager.Player);
            foreach (SlotDescription slot in _description.SlotDescriptions)
            {
                SlotController controller = _descriptionControllerSlotPairs[slot];
                controller.UpdateData(_slotPerksPairs[slot], slot == _selectedSlot, isReadyToApply);
                controller.Show();
            }
        }

        // PORTED_RVA: 0x51f1534
        private void ShowConnections()
        {
            for (int i = 0; i < _description.SlotDescriptions.Count; i++)
            {
                SlotDescription slot = _description.SlotDescriptions[i];
                StateGroup connection = _container.SlotConnectionsStatus[i];
                if (!slot.AccessRequirement.Check(_manager.Player, _arguments))
                {
                    connection.State = _container.ConnectionBloked;
                }
                else if (_slotPerksPairs[slot] == null)
                {
                    connection.State = _container.ConnectionFree;
                }
                else
                {
                    connection.State = _container.ConnectionActive;
                }
            }
        }

        // PORTED_RVA: 0x51f1724
        private void ShowDescription()
        {
            if (_selectedPerk == null)
            {
                _container.DescriptionStateGroup.State = _container.DefaultDescriptionState;
            }
            else
            {
                _container.DescriptionStateGroup.State = _container.PerkDescriptionState;
                _container.Description.text = _selectedPerk.GetDescriptionTextWithParameters();
            }
        }

        // PORTED_RVA: 0x51f17a8
        private void ShowButton()
        {
            _container.ResetButton.interactable = _description.AccessRequirement.Check(_manager.Player, _arguments) && _selectedSlot != null;
        }

        // PORTED_RVA: 0x51f196c
        private void Update()
        {
            if (!isActiveAndEnabled)
            {
                return;
            }
            if (_container.PanelWithSlotsStateGroup.State == _container.PanelWithSlotsStateOpen)
            {
                return;
            }
            _timeCounter += Time.deltaTime;
            if (_timeCounter <= _updateDelay)
            {
                return;
            }
            _timeCounter = 0f;
            UpdateTimer();
        }

        // PORTED_RVA: 0x51f18a4
        private void UpdateTimer()
        {
            _container.TimeLabel.text = TextHelper.ParsTime(Math.Max(0f, GetRestTime()));
        }

        // PORTED_RVA: 0x51f19f8
        private float GetRestTime()
        {
            if (string.IsNullOrEmpty(_description.TimerId))
            {
                return 0f;
            }
            if (!_manager.Player.Resources.ContainsKey(_description.TimerId))
            {
                return 0f;
            }
            float restTime = (float)(_manager.Player.Resources[_description.TimerId].GetAmount() - GameManager.Instance.TsNow.Now);
            return restTime < 0f ? 0f : restTime;
        }

        // PORTED_RVA: 0x51f1c7c
        private void OnSlotSelected(SlotDescription slot, PerkDescription perk)
        {
            SlotSelected?.Invoke(slot, perk);
        }

        // PORTED_RVA: 0x51f1c98
        private void OnResetButtonClicked()
        {
            if (_selectedSlot != null)
            {
                ResetButtonClicked?.Invoke(_selectedSlot, _slotPerksPairs[_selectedSlot]);
            }
        }

        // PORTED_RVA: 0x51f1098
        private void SavePerksSlots()
        {
            foreach (KeyValuePair<SlotDescription, PerkDescription> pair in _slotPerksPairs)
            {
                string perkId = pair.Value != null ? pair.Value.Id : "";
                _slotPerksPairsRaw[pair.Key.Id] = perkId;
            }
            _storageModel.SetProperty(_storageModelPath, _slotPerksPairsRaw);
        }

        // PORTED_RVA: 0x51f1d1c
        private void RemoveListeners()
        {
            foreach (SlotController slotController in _container.SlotControllers)
            {
                slotController.Selected -= OnSlotSelected;
            }
            _container.ResetButton.onClick.RemoveListener(OnResetButtonClicked);
        }

        // PORTED_RVA: 0x51f1f18
        private void DisposeSlots()
        {
            foreach (SlotController slotController in _container.SlotControllers)
            {
                slotController.Dispose();
            }
        }

        // PORTED_RVA: 0x51f2054
        public override void Dispose()
        {
            RemoveListeners();
            DisposeSlots();
        }

        // PORTED_RVA: 0x51f206c
        public SlotsPanelController()
        {
        }
    }
}
