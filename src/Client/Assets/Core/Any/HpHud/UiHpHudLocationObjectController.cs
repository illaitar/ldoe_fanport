// PORTED_CLASS: Assets.Core.Any.HpHud.UiHpHudLocationObjectController
using System;
using Assets.Core.Any.BattlerHud;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.MainUI.HealthBar;
using Extensions;
using UnityEngine;

namespace Assets.Core.Any.HpHud
{
    public class UiHpHudLocationObjectController : UiHudBattlerController
    {
        public HealthContainer Container;
        private float _currentPercent;
        private float _currentBlinkLevel;
        private bool _isAnimate;
        private bool _healthChanged;
        private Color _barBackColor;
        private Color _whiteColor = Color.white;
        private int _maxHp;
        private int _currentHp;

        // PORTED_RVA: 0x5346684
        private void Start()
        {
            if (!InitedController)
            {
                gameObject.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x5344800
        public void Init(int currentHp, int maxHp)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            gameObject.SetSafeActive(true);
            _maxHp = maxHp;
            _currentHp = currentHp;
            ResetBar();
        }

        // PORTED_RVA: 0x5344874
        public void UpdateHp(int currentHp, int maxHp)
        {
            _maxHp = maxHp;
            _currentHp = currentHp;
            _healthChanged = true;
        }

        // PORTED_RVA: 0x5346734
        private void UpdateHealth()
        {
            _currentPercent = CalcPercent();
            if (!_isAnimate)
            {
                _isAnimate = true;
                _currentBlinkLevel = 1f;
            }
        }

        // PORTED_RVA: 0x53467d4
        private void Update()
        {
            if (!InitedController)
            {
                return;
            }

            if (_healthChanged)
            {
                _healthChanged = false;
                UpdateHealth();
            }

            if (!_isAnimate)
            {
                return;
            }

            if (_currentPercent > Container.Bar.fillAmount)
            {
                Container.BarBack.fillAmount = _currentPercent;
                _barBackColor = Container.HealColor;
                float fillAmount = Mathf.MoveTowards(Container.Bar.fillAmount, _currentPercent, GetSpeed(Container.Bar.fillAmount));
                Container.Bar.fillAmount = fillAmount;
                if (System.Math.Abs(fillAmount - _currentPercent) < 0.01f)
                {
                    _isAnimate = false;
                }
            }
            else if (_currentPercent < Container.BarBack.fillAmount)
            {
                Container.Bar.fillAmount = _currentPercent;
                _barBackColor = Container.DamareColor;
                float fillAmount = Mathf.MoveTowards(Container.BarBack.fillAmount, _currentPercent, GetSpeed(Container.BarBack.fillAmount));
                Container.BarBack.fillAmount = fillAmount;
                if (System.Math.Abs(fillAmount - _currentPercent) < 0.01f)
                {
                    _isAnimate = false;
                }
            }

            if (_currentBlinkLevel > 0f)
            {
                _currentBlinkLevel = Mathf.MoveTowards(_currentBlinkLevel, 0f, Time.deltaTime);
                _ = Container.BarBack.color;
                Container.BarBack.SetPreparedColor(Color.LerpUnclamped(_barBackColor, _whiteColor, _currentBlinkLevel));
            }
            else
            {
                Container.BarBack.SetPreparedColor(_barBackColor);
            }
        }

        // PORTED_RVA: 0x5346ac0
        private float GetSpeed(float pos)
        {
            return Time.deltaTime * Mathf.Clamp(Mathf.Abs(pos - _currentPercent) * 3f, 0.1f, 2f);
        }

        // PORTED_RVA: 0x5346794
        private float CalcPercent()
        {
            if (_maxHp <= 0)
            {
                return 0f;
            }

            return Mathf.Clamp01((float)_currentHp / _maxHp);
        }

        // PORTED_RVA: 0x53466ac
        private void ResetBar()
        {
            _isAnimate = false;
            _currentPercent = CalcPercent();
            Container.Bar.fillAmount = _currentPercent;
            Container.BarBack.fillAmount = _currentPercent;
        }

        // PORTED_RVA: 0x5346b14
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            gameObject.SetSafeActive(false);
            _isAnimate = false;
        }

        // PORTED_RVA: 0x5346b50
        public UiHpHudLocationObjectController()
        {
        }
    }
}
