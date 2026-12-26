// PORTED_CLASS: Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats.SlotController
using System;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats
{
    public class SlotController : ControllerBase
    {
        [UnityEngine.SerializeField]
        private SlotContainer _container;
        private GameManager _manager;
        private Arguments _arguments;
        private SlotDescription _description;
        private PerkDescription _currentPerkDescription;
        private bool _isSelected;
        private bool _isReadyToApply;

        // PORTED_RVA: 0x51f01b4
        // PORTED_RVA: 0x51f0264
        public event Action<SlotDescription, PerkDescription> Selected;

        // PORTED_RVA: 0x51f0314
        public void Init(GameManager manager, SlotDescription description, Arguments arguments)
        {
            _manager = manager;
            _description = description;
            _arguments = arguments;
            AddListeners();
        }

        // PORTED_RVA: 0x51f03f8
        public void UpdateData(PerkDescription perkDescription, bool isSelected, bool isReadyToApply)
        {
            _currentPerkDescription = perkDescription;
            _isSelected = isSelected;
            _isReadyToApply = isReadyToApply;
        }

        // PORTED_RVA: 0x51f042c
        public void Show()
        {
            int state = CalcSlotState();
            _container.SlotState.State = state;
            ShowButton(state);
            if (_currentPerkDescription != null)
            {
                _container.TypeItem.State = ConvertTypeToState();
                _container.Image.sprite = _manager.LoadManager.GetSprite(_currentPerkDescription.IconPath);
                _container.Title.text = LocalizationManager.GetTermTranslation(_currentPerkDescription.TitleTerm);
            }
        }

        // PORTED_RVA: 0x51f0598
        private int CalcSlotState()
        {
            if (!_description.AccessRequirement.Check(_manager.Player, _arguments))
            {
                return _container.BlockedState;
            }
            if (_currentPerkDescription != null)
            {
                return _isSelected ? _container.AppliedAndSelectedState : _container.AppliedState;
            }
            return _isReadyToApply ? _container.ReadyToApplyState : _container.FreeState;
        }

        // PORTED_RVA: 0x51f06cc
        private void ShowButton(int state)
        {
            _container.Button.interactable = _container.BlockedState != state;
        }

        // PORTED_RVA: 0x51f06fc
        private int ConvertTypeToState()
        {
            if (_currentPerkDescription.Type == "perk")
            {
                return _container.PerkState;
            }
            if (_currentPerkDescription.Type == "anti_threat")
            {
                return _container.AntiThreadState;
            }
            return _container.PerkState;
        }

        // PORTED_RVA: 0x51f0360
        private void AddListeners()
        {
            _container.Button.onClick.AddListener(OnSlotSelected);
        }

        // PORTED_RVA: 0x51f07b0
        private void RemoveListeners()
        {
            _container.Button.onClick.RemoveListener(OnSlotSelected);
        }

        // PORTED_RVA: 0x51f0848
        private void OnSlotSelected()
        {
            Selected?.Invoke(_description, _currentPerkDescription);
        }

        // PORTED_RVA: 0x51f086c
        public override void Dispose()
        {
            RemoveListeners();
        }

        // PORTED_RVA: 0x51f0870
        public SlotController()
        {
        }
    }
}
