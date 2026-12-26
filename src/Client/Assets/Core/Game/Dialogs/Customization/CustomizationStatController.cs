// PORTED_CLASS: Assets.Core.Game.Dialogs.Customization.CustomizationStatController
using System;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Customization
{
    public class CustomizationStatController : ControllerBase
    {
        [Space]
        public GameObject Root;

        [Space]
        public Image Icon;

        [Space]
        public Button ButtonLast;
        public Button ButtonNext;

        private GameManager _manager;
        private CustomizationStatViewDescription _statView;
        private IResource _stat;
        private int _lastId;
        private int _currentValue;
        private int _currentStatId;

        // PORTED_RVA: 0x520f8dc
        // PORTED_RVA: 0x520f978
        public event Action OnChanged;

        // PORTED_RVA: 0x520fa14
        public bool IsChanged => StartStatValue != CurrentValue;

        // PORTED_RVA: 0x520fa8c
        // PORTED_RVA: 0x520fa94
        public int StartStatValue { get; private set; }

        // PORTED_RVA: 0x520fa30
        public int CurrentValue => _statView.Keys[_currentStatId];

        // PORTED_RVA: 0x520fa9c
        public void Init(GameManager manager, CustomizationStatViewDescription statView)
        {
            _manager = manager;
            _statView = statView;
            _stat = _manager.Player.Character.Stats[statView.Stat];
            _lastId = _statView.Keys.Count - 1;
            StartStatValue = (int)_stat.GetAmount();
            _currentStatId = GetValidStatId(_statView.Keys.IndexOf(StartStatValue));
            ButtonLast.onClick.AddListener(OnButtonLastClick);
            ButtonNext.onClick.AddListener(OnButtonNextClick);
        }

        // PORTED_RVA: 0x520fd78
        private void OnButtonLastClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            _currentStatId = GetValidStatId(_currentStatId - 1);
            CallChanged();
        }

        // PORTED_RVA: 0x520fe34
        private void OnButtonNextClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            _currentStatId = GetValidStatId(_currentStatId + 1);
            CallChanged();
        }

        // PORTED_RVA: 0x520fd60
        private int GetValidStatId(int expectedStatId)
        {
            if (expectedStatId > _lastId)
            {
                expectedStatId = 0;
            }
            return expectedStatId < 0 ? _lastId : expectedStatId;
        }

        // PORTED_RVA: 0x520fe18
        private void CallChanged()
        {
            OnChanged?.Invoke();
        }

        // PORTED_RVA: 0x520fed4
        public void SetStat()
        {
            _stat.SetAmount(CurrentValue);
        }

        // PORTED_RVA: 0x520ff88
        public void SetActive(bool state)
        {
            Icon.SetAlpha(state ? 1f : 0.3f);
            ButtonLast.interactable = state;
            ButtonNext.interactable = state;
        }

        // PORTED_RVA: 0x520ffec
        public override void Dispose()
        {
            OnChanged = null;
            ButtonLast.onClick.RemoveListener(OnButtonLastClick);
            ButtonNext.onClick.RemoveListener(OnButtonNextClick);
        }

        // PORTED_RVA: 0x52100e8
        public CustomizationStatController()
        {
        }
    }
}
