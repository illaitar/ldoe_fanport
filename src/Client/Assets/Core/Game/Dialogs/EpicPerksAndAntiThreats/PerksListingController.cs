// PORTED_CLASS: Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats.PerksListingController
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using I2.Loc;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats
{
    public class PerksListingController : ControllerBase
    {
        [SerializeField]
        private PerksListingContainer _container;
        private GameManager _manager;
        private Arguments _arguments;
        private PerksDialogViewDescription _description;
        private PerkDescription _selectedPerk;
        private List<PerkDescription> _newPerks;
        private List<PerkDescription> _unlockedPerks;
        private bool _isApplyButtonUnlocked;

        // PORTED_RVA: 0x51ecaec
        // PORTED_RVA: 0x51ed0a0
        public event Action DropdownValueChanged;

        // PORTED_RVA: 0x51eca3c
        // PORTED_RVA: 0x51ecff0
        public event Action<PerkDescription> ApplyButtonClicked;

        // PORTED_RVA: 0x51ecb88
        // PORTED_RVA: 0x51ed13c
        public event Action<PerkDescription> PerkSelected;

        // PORTED_RVA: 0x51ec0f0
        public void Init(GameManager manager, Arguments arguments, PerksDialogViewDescription description)
        {
            _manager = manager;
            _arguments = arguments;
            _description = description;
            _newPerks = LoadNewPerks();
            _unlockedPerks = GetUnlockedPerks();
            foreach (PerkController perk in _container.Perks)
            {
                perk.Init(_manager);
            }
            UpdateDropdown();
            AddListeners();
        }

        // PORTED_RVA: 0x51ec8d4
        public void UpdateData(bool isApplyButtonUnlocked, PerkDescription description)
        {
            _isApplyButtonUnlocked = isApplyButtonUnlocked;
            _selectedPerk = description;
        }

        // PORTED_RVA: 0x51ec934
        public void Show()
        {
            ShowPerksListing();
            ShowApplyButton();
        }

        // PORTED_RVA: 0x51ef19c
        private void UpdateDropdown()
        {
            List<string> options = new List<string>
            {
                LocalizationManager.GetTermTranslation(_container.PerksAndAntiThreatsDropdownTerm),
                LocalizationManager.GetTermTranslation(_container.PerksDropdownTerm),
                LocalizationManager.GetTermTranslation(_container.AntiThreatsDropdownTerm)
            };
            _container.Dropdown.ClearOptions();
            _container.Dropdown.AddOptions(options);
        }

        // PORTED_RVA: 0x51ef69c
        private void ShowPerksListing()
        {
            List<PerkDescription> visiblePerks = GetVisiblePerks();
            _container.PerkListingState.State = visiblePerks.Count == 0
                ? _container.HaveNotAnyPerksState
                : _container.HavePerksState;
            for (int i = 0; i < _container.Perks.Count; i++)
            {
                PerkController controller = _container.Perks[i];
                if (i < visiblePerks.Count)
                {
                    PerkDescription perk = visiblePerks[i];
                    controller.UpdateData(_selectedPerk == perk, _newPerks.Contains(perk), perk);
                    controller.Show();
                }
                else
                {
                    controller.Hide();
                }
            }
        }

        // PORTED_RVA: 0x51ef8cc
        private void ShowApplyButton()
        {
            _container.ApplyButton.interactable = _selectedPerk != null && _isApplyButtonUnlocked && !_selectedPerk.IsApplied(_manager.Player);
        }

        // PORTED_RVA: 0x51eeb84
        private List<PerkDescription> LoadNewPerks()
        {
            List<PerkDescription> result = new List<PerkDescription>();
            foreach (PerkDescription perk in _description.PerksDescriptions)
            {
                if (!LdoePlayerPrefs.HasKey(perk.Id) && perk.AccessRequirement.Check(_manager.Player, _arguments))
                {
                    result.Add(perk);
                    LdoePlayerPrefs.SetInt(perk.Id, 0);
                }
            }
            LdoePlayerPrefs.Save();
            return result;
        }

        // PORTED_RVA: 0x51eeed0
        private List<PerkDescription> GetUnlockedPerks()
        {
            List<PerkDescription> result = new List<PerkDescription>();
            foreach (PerkDescription perk in _description.PerksDescriptions)
            {
                if (perk.AccessRequirement.Check(_manager.Player, _arguments))
                {
                    result.Add(perk);
                }
            }
            return result;
        }

        // PORTED_RVA: 0x51ef420
        private void AddListeners()
        {
            _container.ApplyButton.onClick.AddListener(OnApplyButtonClicked);
            _container.Dropdown.onValueChanged.AddListener(OnDropdownValueChanged);
            foreach (PerkController perk in _container.Perks)
            {
                perk.Selected += OnPerkSelected;
            }
        }

        // PORTED_RVA: 0x51efb84
        private void OnPerkSelected(PerkDescription description)
        {
            PerkDescription selected = _selectedPerk == description ? null : description;
            PerkSelected?.Invoke(selected);
        }

        // PORTED_RVA: 0x51efc30
        private void OnApplyButtonClicked()
        {
            ApplyButtonClicked?.Invoke(_selectedPerk);
        }

        // PORTED_RVA: 0x51efc54
        private void OnDropdownValueChanged(int index)
        {
            DropdownValueChanged?.Invoke();
        }

        // PORTED_RVA: 0x51ef948
        private List<PerkDescription> GetVisiblePerks()
        {
            List<PerkDescription> result = new List<PerkDescription>();
            foreach (PerkDescription perk in _unlockedPerks)
            {
                if (IsPerkVisible(perk))
                {
                    result.Add(perk);
                }
            }
            return result;
        }

        // PORTED_RVA: 0x51efc70
        private bool IsPerkVisible(PerkDescription perk)
        {
            if (!perk.AccessRequirement.Check(_manager.Player, _arguments))
            {
                return false;
            }
            int value = _container.Dropdown.value;
            if (value == _container.PerksAndAntiThreatsDropdownValue)
            {
                return true;
            }
            if (value == _container.PerksDropdownValue && perk.Type == "perk")
            {
                return true;
            }
            return value == _container.AntiThreatsDropdownValue && perk.Type == "anti_threat";
        }

        // PORTED_RVA: 0x51efde4
        private void RemoveListeners()
        {
            _container.ApplyButton.onClick.RemoveListener(OnApplyButtonClicked);
            _container.Dropdown.onValueChanged.RemoveListener(OnDropdownValueChanged);
            foreach (PerkController perk in _container.Perks)
            {
                perk.Selected -= OnPerkSelected;
            }
        }

        // PORTED_RVA: 0x51f0060
        public override void Dispose()
        {
            RemoveListeners();
            foreach (PerkController perk in _container.Perks)
            {
                perk.Dispose();
            }
        }

        // PORTED_RVA: 0x51f01a4
        public PerksListingController()
        {
        }
    }
}
