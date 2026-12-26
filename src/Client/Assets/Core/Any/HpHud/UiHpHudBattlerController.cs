// PORTED_CLASS: Assets.Core.Any.HpHud.UiHpHudBattlerController
using System;
using Assets.Core.Any.BattlerHud;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.MainUI.HealthBar;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.BoolFlags;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Resources;
using Extensions;
using UnityEngine;

namespace Assets.Core.Any.HpHud
{
    public class UiHpHudBattlerController : UiHudBattlerController
    {
        public HealthContainer Container;
        private LimitedResource _healthResource;
        private float _currentPercent;
        private float _currentBlinkLevel;
        private bool _isAnimate;
        private bool _healthChanged;
        private Color _barBackColor;
        private Color _whiteColor = Color.white;
        private CharacterModel _characterModel;
        private UIHudItemDescription _description;
        private BoolFlag _showBoolFlag;
        private bool _alwaysShow;

        // PORTED_RVA: 0x5344a14
        private void Start()
        {
            if (!InitedController)
            {
                gameObject.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x5344a3c
        public void Init(UIHudItemDescription description, CharacterModel characterModel, AvatarViewDescription avatarViewDescription)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            gameObject.SetSafeActive(true);
            _characterModel = characterModel;
            _healthResource = _characterModel.Stats.Get<LimitedResource>("health");
            _description = description;
            _showBoolFlag = _characterModel.Context.Player.BoolFlags[_description.BoolFlagId];
            _alwaysShow = avatarViewDescription.AlwaysShowBattlerHpBar;
            Container.Bar.color = avatarViewDescription.ColorHpBar;
            SetVisibleState(_alwaysShow || _showBoolFlag.IsActive);
            ResetBar();
            Attach();
        }

        // PORTED_RVA: 0x5344d08
        private void Attach()
        {
            _healthResource.AmountChanged += OnHealthChanged;
            _showBoolFlag.Changed += OnBoolFlagChanged;
        }

        // PORTED_RVA: 0x5344e08
        private void OnHealthChanged(IResource resource, double oldvalue, double newvalue)
        {
            _healthChanged = true;
        }

        // PORTED_RVA: 0x5344e14
        private void Detach()
        {
            if (_healthResource == null)
            {
                return;
            }

            _healthResource.AmountChanged -= OnHealthChanged;
            _showBoolFlag.Changed -= OnBoolFlagChanged;
        }

        // PORTED_RVA: 0x5344f30
        private void OnBoolFlagChanged()
        {
            if (_alwaysShow)
            {
                return;
            }

            if (_showBoolFlag.IsActive)
            {
                AnimateShow(_description.ShowSettings.Item1, _description.ShowSettings.Item2);
            }
            else
            {
                AnimateHide(_description.HideSettings.Item1, _description.HideSettings.Item2);
            }
        }

        // PORTED_RVA: 0x5344ff0
        private float SetHealth()
        {
            float amount = (float)_healthResource.GetAmount();
            if (amount <= 0f)
            {
                amount = 0f;
            }

            return amount / _healthResource.Maximum;
        }

        // PORTED_RVA: 0x5345044
        private void UpdateHealth()
        {
            _currentPercent = SetHealth();
            if (!_isAnimate)
            {
                _isAnimate = true;
                _currentBlinkLevel = 1f;
            }

            if (_healthResource.GetAmount() <= 0.0)
            {
                InnerDispose();
            }
        }

        // PORTED_RVA: 0x53450c4
        private void DetachCharacter()
        {
            Container.RootGo.SetSafeActive(false);
            _characterModel = null;
            _isAnimate = false;
        }

        // PORTED_RVA: 0x5345104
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

        // PORTED_RVA: 0x53453a0
        private float GetSpeed(float pos)
        {
            return Time.deltaTime * Mathf.Clamp(Mathf.Abs(pos - _currentPercent) * 3f, 0.1f, 2f);
        }

        // PORTED_RVA: 0x5344cb8
        private void ResetBar()
        {
            _isAnimate = false;
            _currentPercent = SetHealth();
            Container.Bar.fillAmount = _currentPercent;
            Container.BarBack.fillAmount = _currentPercent;
        }

        // PORTED_RVA: 0x53450ac
        private void InnerDispose()
        {
            DetachCharacter();
            Detach();
        }

        // PORTED_RVA: 0x53453f4
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            InnerDispose();
        }

        // PORTED_RVA: 0x5345424
        public UiHpHudBattlerController()
        {
        }
    }
}
