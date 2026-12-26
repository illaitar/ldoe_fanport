// PORTED_CLASS: Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats.PerkController
using System;
using Assets.Core.Manager;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats
{
    public class PerkController : ControllerBase
    {
        [SerializeField]
        private PerkContainer _container;
        private GameManager _manager;
        private PerkDescription _currentPerk;
        private bool _isSelected;
        private bool _isNew;

        // PORTED_RVA: 0x51edfa4
        // PORTED_RVA: 0x51ee054
        public event Action<PerkDescription> Selected;

        // PORTED_RVA: 0x51ee104
        public void Init(GameManager manager)
        {
            _manager = manager;
            AddListeners();
        }

        // PORTED_RVA: 0x51ee1b8
        public void UpdateData(bool isSelected, bool isNew, PerkDescription description)
        {
            _currentPerk = description;
            _isSelected = isSelected;
            _isNew = isNew;
        }

        // PORTED_RVA: 0x51ee1d0
        public void Show()
        {
            _container.Root.SetSafeActive(true);
            _container.Title.text = LocalizationManager.GetTermTranslation(_currentPerk.TitleTerm);
            _container.Description.text = _currentPerk.GetDescriptionTextWithParameters();
            _container.TypeItemState.State = ConvertTypeToState(_currentPerk.Type);
            _container.ItemState.State = CalcPerkStatus();
            _container.Image.sprite = _manager.LoadManager.GetSprite(_currentPerk.IconPath);
        }

        // PORTED_RVA: 0x51ee410
        private int ConvertTypeToState(string type)
        {
            if (type == "perk")
            {
                return _container.TypePerkState;
            }
            if (type == "anti_threat")
            {
                return _container.TypedAntiThreat;
            }
            return _container.TypePerkState;
        }

        // PORTED_RVA: 0x51ee4c4
        private int CalcPerkStatus()
        {
            if (_currentPerk.IsApplied(_manager.Player))
            {
                return _container.AppliedItemState;
            }
            if (_isSelected)
            {
                return _container.SelectedItemState;
            }
            if (_isNew)
            {
                return _container.NewItemState;
            }
            return _container.DefaultItemState;
        }

        // PORTED_RVA: 0x51ee120
        private void AddListeners()
        {
            _container.Button.onClick.AddListener(OnItemSelected);
        }

        // PORTED_RVA: 0x51ee554
        private void RemoveListeners()
        {
            _container.Button.onClick.RemoveListener(OnItemSelected);
        }

        // PORTED_RVA: 0x51ee5ec
        private void OnItemSelected()
        {
            Selected?.Invoke(_currentPerk);
        }

        // PORTED_RVA: 0x51ee60c
        public void Hide()
        {
            _container.Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x51ee62c
        public override void Dispose()
        {
            RemoveListeners();
        }

        // PORTED_RVA: 0x51ee630
        public PerkController()
        {
        }
    }
}
