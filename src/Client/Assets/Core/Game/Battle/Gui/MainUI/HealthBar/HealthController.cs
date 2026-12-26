// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.HealthBar.HealthController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.HealthBar
{
    public class HealthController : global::Assets.Core.Game.ControllerBase
    {
        public global::Assets.Core.Game.Battle.Gui.MainUI.HealthBar.HealthContainer Container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Models.Resources.LimitedResource _healthResource;
        private float _currentPercent;
        private float _currentBlinkLevel;
        private bool _isAnimate;
        private global::UnityEngine.Color _barBackColor;
        private global::UnityEngine.Color _whiteColor;
        private bool _isPlayer;
        private global::Assets.Core.Models.Characters.CharacterModel _characterModel;
        private global::System.Collections.Generic.List<global::Assets.Core.Models.Effect.IEffect> _effectsData;
        private bool _healthChanged;
        private global::Assets.Core.Game.Battle.Gui.MainUI.HealthBar.IElementalArmorHealthBarController _elementalArmorController;

        // PORTED_RVA: 0x4cd7760
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            _manager = manager;
            global::I2.Loc.LocalizationManager.OnLocalizeEvent += OnNameLocalize;
            if (Container.ArmorPanelContainer != null)
            {
                _elementalArmorController = new global::Assets.Core.Game.Battle.Gui.MainUI.HealthBar.ElementalArmorHealthBarController(Container.ArmorPanelContainer, _manager);
            }
            else
            {
                _elementalArmorController = new global::Assets.Core.Game.Battle.Gui.MainUI.HealthBar.EmptyElementalArmorHealthBarController();
            }
        }

        // PORTED_RVA: 0x4cd78ec
        public void AttachCharacter(global::Assets.Core.Models.Characters.CharacterModel characterModel)
        {
            Unsubscribe();
            _characterModel = characterModel;
            _isPlayer = _characterModel == _manager.Player.Character;
            _healthResource = _characterModel.Stats.Get<global::Assets.Core.Models.Resources.LimitedResource>("health");
            _effectsData = _characterModel.Effects.EffectsData;
            _elementalArmorController.AttachCharacter(characterModel);

            if (_healthResource.GetAmount() <= 0.0)
            {
                DetachCharacter();
                return;
            }

            UpdateColor();
            UpdateBotSymbol(characterModel);
            DrawName();
            Subscribe();
            Reset();
            Container.RootGo.SetSafeActive(true);
        }

        // PORTED_RVA: 0x4cd82f4
        private void Subscribe()
        {
            _healthResource.AmountChanged += OnHealthChanged;
            _healthResource.BoostChanged += OnHealthChanged;
            if (_isPlayer)
            {
                _manager.Player.OnSetPlayerName += OnSetPlayerName;
                _characterModel.Effects.OnAdded += OnCharacterEffect;
                _characterModel.Effects.OnRemoved += OnCharacterEffect;
            }
        }

        // PORTED_RVA: 0x4cd7b40
        private void Unsubscribe()
        {
            if (_isPlayer)
            {
                _manager.Player.OnSetPlayerName -= OnSetPlayerName;
            }
            if (_characterModel != null)
            {
                _characterModel.Effects.OnAdded -= OnCharacterEffect;
                _characterModel.Effects.OnRemoved -= OnCharacterEffect;
            }
            if (_healthResource != null)
            {
                _healthResource.AmountChanged -= OnHealthChanged;
                _healthResource.BoostChanged -= OnHealthChanged;
            }
        }

        // PORTED_RVA: 0x4cd8578
        private void OnCharacterEffect(global::Assets.Core.Models.Effect.IEffect effect)
        {
            if (effect.Type == "heal_over_time")
            {
                UpdatePlayerHOTBarAmount();
            }
        }

        // PORTED_RVA: 0x4cd8014
        private void UpdateBotSymbol(global::Assets.Core.Models.Characters.CharacterModel characterModel)
        {
            double now = _manager.TsNow.Now;
            var avatarView = _manager.References.AvatarsView[characterModel.AvatarDescription.Id];
            if (Container.BotAutoGo != null)
            {
                Container.BotAutoGo.SetSafeActive(avatarView.IsBot && (long)now % 1200 > 600);
            }
        }

        // PORTED_RVA: 0x4cd8b1c
        private void OnNameLocalize()
        {
            if (_characterModel != null)
            {
                DrawName();
            }
        }

        // PORTED_RVA: 0x4cd81d4
        private void DrawName()
        {
            string name;
            if (_isPlayer)
            {
                name = _manager.Player.Name;
            }
            else
            {
                var avatarView = _manager.References.AvatarsView[_characterModel.AvatarDescription.Id];
                name = avatarView.IsRandomName
                    ? _characterModel.Name
                    : global::I2.Loc.LocalizationManager.GetTermTranslation(_characterModel.Name);
            }
            SetCharacterName(name);
        }

        // PORTED_RVA: 0x4cd8bc8
        private void OnSetPlayerName(string newName)
        {
            SetCharacterName(newName);
        }

        // PORTED_RVA: 0x4cd8b2c
        private void SetCharacterName(string newName)
        {
            if (Container.CharacterNameLabel != null)
            {
                Container.CharacterNameLabel.SetText(newName);
            }
        }

        // PORTED_RVA: 0x4cd84f4
        public void Reset()
        {
            _isAnimate = false;
            _currentPercent = SetHealth();
            Container.Bar.fillAmount = _currentPercent;
            Container.BarBack.fillAmount = _currentPercent;
            Container.BarDebuff.fillAmount = GetDebuffHealth();
            UpdatePlayerHOTBarAmount();
        }

        // PORTED_RVA: 0x4cd8bcc
        private float SetHealth()
        {
            double hp = _healthResource.GetAmount();
            if (hp < 0.0)
            {
                hp = 0.0;
            }
            float maxHp = _healthResource.Maximum;
            Container.HealthAmountLabel.text = ((int)hp).ToString();
            return (float)(hp / (double)maxHp);
        }

        // PORTED_RVA: 0x4cd8c80
        private float GetDebuffHealth()
        {
            double decrease = _healthResource.DecreaseAmount;
            if (decrease < 0.0)
            {
                decrease = 0.0;
            }
            float maxHp = _healthResource.Maximum;
            return (float)(decrease / (double)maxHp);
        }

        // PORTED_RVA: 0x4cd8cd4
        private void OnHealthChanged(global::Assets.Core.Models.Resources.IResource resource, double oldvalue, double newvalue)
        {
            _healthChanged = true;
        }

        // PORTED_RVA: 0x4cd8ce0
        private void UpdateHealth()
        {
            _currentPercent = SetHealth();
            Container.BarDebuff.fillAmount = GetDebuffHealth();
            if (!_isAnimate)
            {
                _isAnimate = true;
                _currentBlinkLevel = 1f;
            }
            if (_healthResource.GetAmount() <= 0.0)
            {
                DetachCharacter();
                return;
            }
            UpdatePlayerHOTBarAmount();
        }

        // PORTED_RVA: 0x4cd8650
        private void UpdatePlayerHOTBarAmount()
        {
            if (!_isPlayer || Container.BarHealOverTime == null)
            {
                return;
            }

            float totalHeal = 0f;
            foreach (var effect in _effectsData)
            {
                if (effect.Type == "heal_over_time")
                {
                    var view = _manager.References.EffectViews.Get<global::Assets.Core.Models.Effect.Views.ViewDescriptions.HealOverTimeEffectViewDescription>(effect.Description.Id);
                    int ticksLeft = ((global::Assets.Core.Models.Effect.TickEffect)effect).GetTicksLeft();
                    totalHeal += view._tickHealAmount * ticksLeft;
                }
            }

            float fill = 0f;
            if (totalHeal > 0f)
            {
                float hp = global::UnityEngine.Mathf.Max(0f, (float)_healthResource.GetAmount());
                float maxHp = _healthResource.Maximum;
                float decrease = global::UnityEngine.Mathf.Max(0f, (float)_healthResource.DecreaseAmount);
                fill = global::UnityEngine.Mathf.Clamp(hp + totalHeal, 0f, maxHp - decrease) / maxHp;
            }

            if (Container.BarHealOverTime.fillAmount != fill)
            {
                Container.BarHealOverTime.fillAmount = fill;
            }
        }

        // PORTED_RVA: 0x4cd8d70
        private void Update()
        {
            if (_healthChanged)
            {
                _healthChanged = false;
                UpdateHealth();
            }

            if (!_isAnimate)
            {
                return;
            }

            if (Container.Bar.fillAmount < _currentPercent)
            {
                Container.BarBack.fillAmount = _currentPercent;
                _barBackColor = Container.HealColor;
                float next = global::UnityEngine.Mathf.MoveTowards(Container.Bar.fillAmount, _currentPercent, GetSpeed(Container.Bar.fillAmount));
                Container.Bar.fillAmount = next;
                if (next == _currentPercent)
                {
                    _isAnimate = false;
                }
            }
            else if (Container.BarBack.fillAmount > _currentPercent)
            {
                Container.Bar.fillAmount = _currentPercent;
                _barBackColor = Container.DamareColor;
                float next = global::UnityEngine.Mathf.MoveTowards(Container.BarBack.fillAmount, _currentPercent, GetSpeed(Container.BarBack.fillAmount));
                Container.BarBack.fillAmount = next;
                if (next == _currentPercent)
                {
                    _isAnimate = false;
                }
            }

            if (_currentBlinkLevel > 0f)
            {
                _currentBlinkLevel = global::UnityEngine.Mathf.MoveTowards(_currentBlinkLevel, 0f, global::UnityEngine.Time.deltaTime);
                _ = Container.BarBack.color;
                Container.BarBack.SetPreparedColor(global::UnityEngine.Color.LerpUnclamped(_barBackColor, _whiteColor, _currentBlinkLevel));
            }
            else
            {
                Container.BarBack.SetPreparedColor(_barBackColor);
            }
        }

        // PORTED_RVA: 0x4cd8fb4
        private float GetSpeed(float pos)
        {
            return global::UnityEngine.Time.deltaTime * global::UnityEngine.Mathf.Clamp(global::UnityEngine.Mathf.Abs(pos - _currentPercent) * 3f, 0.1f, 2f);
        }

        // PORTED_RVA: 0x4cd7e38
        private void UpdateColor()
        {
            switch (_characterModel.Attitude)
            {
                case global::Assets.Core.Models.Characters.Attitude.Aggressive:
                    Container.Bar.SetPreparedColor(Container.AggressiveColorHpBar);
                    if (Container.BarLabel != null)
                    {
                        Container.BarLabel.SetPreparedColor(Container.AggressiveColorHp);
                    }
                    break;
                case global::Assets.Core.Models.Characters.Attitude.Neutral:
                    Container.Bar.SetPreparedColor(Container.NeutralColorHpBar);
                    if (Container.BarLabel != null)
                    {
                        Container.BarLabel.SetPreparedColor(Container.NeutralColorHp);
                    }
                    break;
                case global::Assets.Core.Models.Characters.Attitude.Friendly:
                    Container.Bar.SetPreparedColor(Container.FriendlyColorHpBar);
                    if (Container.BarLabel != null)
                    {
                        Container.BarLabel.SetPreparedColor(Container.FriendlyColorHp);
                    }
                    break;
            }
        }

        // PORTED_RVA: 0x4cd7d4c
        public void DetachCharacter()
        {
            Unsubscribe();
            _elementalArmorController.DetachCharacter();
            _isAnimate = false;
            Container.RootGo.SetSafeActive(false);
            _characterModel = null;
            _effectsData = null;
            _isPlayer = false;
        }

        // PORTED_RVA: 0x4cd9008
        public override void Dispose()
        {
            DetachCharacter();
            global::I2.Loc.LocalizationManager.OnLocalizeEvent -= OnNameLocalize;
        }

        // PORTED_RVA: 0x4cd90b4
        public HealthController()
        {
            _whiteColor = global::UnityEngine.Color.white;
        }
    }
}
