// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Containers.DescriptionCraftCountSliderContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Client.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.UI.State;

namespace Assets.Core.Game.Dialogs.Craft.Containers
{
    public class DescriptionCraftCountSliderContainer : MonoBehaviour
    {
        [SerializeField]
        private Slider _slider;
        [SerializeField]
        private CustomText _countLabel;
        [SerializeField]
        private UISimplePushButtonView _minusButton;
        [SerializeField]
        private UISimplePushButtonView _plusButton;
        [SerializeField]
        private StateElementBase _stateElement;
        [SerializeField]
        private StateElementBase _interactionElement;
        [SerializeField]
        private float _changeCountPeriod;
        [SerializeField]
        private float _firstButtonPressDelayPeriod;
        private int _maxValue;
        private float _timePressPeriod;
        private float _firstTimePressPeriod;

        // PORTED_RVA: 0x521bdec
        // PORTED_RVA: 0x521c0d0
        public event EventHandler<int> OnSliderValueChanged;

        // PORTED_RVA: 0x522174c
        private void Start()
        {
            _slider.onValueChanged.AddListener(OnSliderChanged);
            _minusButton.OnClick.AddListener(OnMinusButtonClick);
            _plusButton.OnClick.AddListener(OnPlusButtonClick);
        }

        // PORTED_RVA: 0x52218c4
        private void OnMinusButtonClick()
        {
            _slider.value = Mathf.Max(0, (int)_slider.value - 1);
            UpdateButtons();
        }

        // PORTED_RVA: 0x52219b8
        private void OnPlusButtonClick()
        {
            _slider.value = Mathf.Min((int)_slider.value + 1, (int)_slider.maxValue);
            UpdateButtons();
        }

        // PORTED_RVA: 0x5221930
        private void UpdateButtons()
        {
            int val = (int)_slider.value;
            _minusButton.Interactable = val > 1;
            _plusButton.Interactable = val < _slider.maxValue;
        }

        // PORTED_RVA: 0x521bf94
        public void SetSliderValue(int value)
        {
            _slider.value = value;
            UpdateCountLabel();
            UpdateButtons();
        }

        // PORTED_RVA: 0x5215afc
        public void SetInteractionState(bool state)
        {
            _interactionElement.State = state ? 1 : 0;
        }

        // PORTED_RVA: 0x521beb0
        public void SetMaxSliderValue(int value)
        {
            _maxValue = value;
            _slider.maxValue = value;
            UpdateCountLabel();
            UpdateButtons();
            _stateElement.State = value > 1 ? 1 : 0;
        }

        // PORTED_RVA: 0x521bf3c
        public void ShowSlider(bool value)
        {
            _stateElement.State = value ? 1 : 0;
        }

        // PORTED_RVA: 0x5221b20
        private void OnSliderChanged(float value)
        {
            OnSliderValueChanged?.Invoke(this, (int)value);
            UpdateCountLabel();
            UpdateButtons();
        }

        // PORTED_RVA: 0x5221b70
        private void LateUpdate()
        {
            if ((_minusButton.Interactable && _minusButton.IsPressed) || (_plusButton.Interactable && _plusButton.IsPressed))
            {
                _firstTimePressPeriod += Time.deltaTime;
                if (_firstTimePressPeriod >= _firstButtonPressDelayPeriod)
                {
                    _timePressPeriod += Time.deltaTime;
                    if (_timePressPeriod >= _changeCountPeriod)
                    {
                        _timePressPeriod -= _changeCountPeriod;
                        if (_minusButton.IsPressed)
                        {
                            _slider.value = Mathf.Max(0, (int)_slider.value - 1);
                        }
                        else
                        {
                            _slider.value = Mathf.Min((int)_slider.value + 1, (int)_slider.maxValue);
                        }
                        UpdateButtons();
                    }
                }
            }
            else
            {
                _timePressPeriod = 0f;
                _firstTimePressPeriod = 0f;
            }
        }

        // PORTED_RVA: 0x5221a3c
        private void UpdateCountLabel()
        {
            _countLabel.text = string.Format("{0}/{1}", (int)_slider.value, _maxValue);
        }

        // PORTED_RVA: 0x5221c50
        private void OnDestroy()
        {
            _slider.onValueChanged.RemoveListener(OnSliderChanged);
            _minusButton.OnClick.RemoveListener(OnMinusButtonClick);
            _plusButton.OnClick.RemoveListener(OnPlusButtonClick);
        }

        // PORTED_RVA: 0x5221dc8
        public DescriptionCraftCountSliderContainer()
        {
        }
    }
}
