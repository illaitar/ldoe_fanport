// PORTED_CLASS: Assets.Core.Sync.Views.CurrencyView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using Assets.Core.Sync.Views.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Sync.Views
{
    public class CurrencyView : UiPointerObject
    {
        [SerializeField]
        private Image _currencyIcon;

        [SerializeField]
        private CustomText _currencyAmount;

        [SerializeField]
        private float _animationDuration = 1f;

        private readonly YieldInstruction _waitStep = new WaitForEndOfFrame();
        private Coroutine _animationCoroutine;
        private long _lastAmount;
        private long _targetAmount;
        private bool _isShortFormat;

        // PORTED_RVA: 0x540b868
        public RectTransform RectTransform => _currencyIcon.rectTransform;

        // PORTED_RVA: 0x540b558
        public void SetCurrencyIcon(Sprite sprite)
        {
            _currencyIcon.sprite = sprite;
        }

        // PORTED_RVA: 0x540b570
        public void SetShortFormat(bool value)
        {
            _isShortFormat = value;
        }

        // PORTED_RVA: 0x540b578
        public void SetAmountInstantly(long amount)
        {
            _targetAmount = amount;
            SetAmount(amount);
        }

        // PORTED_RVA: 0x540b580
        private void SetAmount(long amount)
        {
            string formatted = _isShortFormat
                ? TextHelper.FormatNumberToShortName(amount, 2)
                : amount.ToString();
            _currencyAmount.SetText(formatted);
            _lastAmount = amount;
        }

        // PORTED_RVA: 0x540b62c
        public void SetAmountAnimated(long amount)
        {
            InnerStop();
            _targetAmount = amount;
            if (GameObject.activeInHierarchy)
            {
                _animationCoroutine = StartCoroutine(Animate(amount));
            }
            else
            {
                SetAmount(amount);
            }
        }

        // PORTED_RVA: 0x540b778
        private IEnumerator Animate(long amount)
        {
            long startAmount = _lastAmount;
            float elapsed = 0f;
            long diff = Math.Abs(amount - startAmount);
            float duration = diff < 10L
                ? _animationDuration * 0.25f
                : (diff < 100L ? _animationDuration * 0.5f : _animationDuration);

            while (elapsed < duration)
            {
                SetAmount(Lerp(startAmount, amount, elapsed / duration));
                yield return _waitStep;
                elapsed += Time.deltaTime;
            }

            SetAmount(amount);
        }

        // PORTED_RVA: 0x540b81c
        private long Lerp(long from, long to, float t)
        {
            float value = (float)(to - from) * t + (float)from;
            return float.IsPositiveInfinity(value) ? long.MinValue : (long)value;
        }

        // PORTED_RVA: 0x540b84c
        public void Stop()
        {
            SetAmount(_targetAmount);
            InnerStop();
        }

        // PORTED_RVA: 0x540b6a8
        private void InnerStop()
        {
            if (_animationCoroutine != null)
            {
                StopCoroutine(_animationCoroutine);
                _animationCoroutine = null;
            }
        }

        // PORTED_RVA: 0x540b880
        public CurrencyView()
        {
        }
    }
}
