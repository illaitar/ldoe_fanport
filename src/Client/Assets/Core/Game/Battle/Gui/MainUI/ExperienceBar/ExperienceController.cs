// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.ExperienceBar.ExperienceController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.ExperienceBar
{
    public class ExperienceController : global::Assets.Core.Game.ControllerBase
    {
        public global::Assets.Core.Game.Battle.Gui.MainUI.ExperienceBar.ExperienceContainer Container;
        private global::Assets.Core.Game.Battle.Gui.MainUI.ExperienceBar.ExperienceBarViewDescription _viewDescription;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Battle.IUiController _uiController;
        private global::Assets.Core.Models.Resources.IExperienceResource _experienceResource;
        private global::Assets.Core.Models.Resources.IResource _claimedPerkPointsResource;
        private const string ExpStr = "+{0}xp";
        private bool _isBoostActive;
        private float _animationDelay;
        private double _boostAmount;
        private global::Assets.Core.Models.Users.Player _player;
        private double _absBoost;
        private float _updateDelayTime;

        // PORTED_RVA: 0x4cd9460
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.IUiController uiController)
        {
            _uiController = uiController;
            _manager = manager;
            _player = _manager.Player;
            _animationDelay = 0f;
            _viewDescription = new global::Assets.Core.Game.Battle.Gui.MainUI.ExperienceBar.ExperienceBarViewDescription(_manager.References.ContentViews["experience_bar"].ParamsNode);
            _experienceResource = _manager.Player.Resources.Get<global::Assets.Core.Models.Resources.IExperienceResource>("experience");
            _experienceResource.AmountChanged += OnExperienceChanged;
            _experienceResource.LevelChanged += OnLevelChanged;
            _claimedPerkPointsResource = _manager.Player.Resources[_manager.References.PlayerPerks.ClaimedPerkPointsResourceId];
            _claimedPerkPointsResource.AmountChanged += OnPerkPointsChanged;
            _boostAmount = 1.0;
            if (Container.ExpBoostGo != null)
            {
                Container.ExpBoostGo.SetSafeActive(false);
            }
            UpdateView(false);
        }

        // PORTED_RVA: 0x4cd9c58
        private void OnPerkPointsChanged(global::Assets.Core.Models.Resources.IResource resource, double oldvalue, double newvalue)
        {
            UpdateView(false);
        }

        // PORTED_RVA: 0x4cd9c60
        private void OnExperienceChanged(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            double delta = newValue - oldValue;
            if (delta > 0.0)
            {
                Container.ExpLabel.text = string.Format(ExpStr, delta);
                Container.ExpLabel.color = GetCurrentColor();
                if (!Container.ExpAnimation.isPlaying && isActiveAndEnabled)
                {
                    Container.ExpAnimation.Play("XP_Hud");
                }
            }
            UpdateView(true);
        }

        // PORTED_RVA: 0x4cd9e04
        private void OnLevelChanged(global::Assets.Core.Models.Resources.IResource resource, int oldValue, int newValue)
        {
            UpdateView(false);
            _manager.SoundManager.PlaySound("sounds_character_level_up");
            _uiController.FollowNotify(global::I2.Loc.LocalizationManager.GetTermTranslation("notify_level_up"), global::Assets.Core.Any.NotifyHud.NotifyHudType.Good, false, null);
        }

        // PORTED_RVA: 0x4cd9f60
        private void Update()
        {
            if (_uiController == null || Container.ExpBoostGo == null)
            {
                return;
            }

            _updateDelayTime += global::UnityEngine.Time.deltaTime;
            if (_updateDelayTime >= 1f)
            {
                UpdateBoostMode();
                _updateDelayTime = 0f;
            }

            UpdateBoostAnimation();
        }

        // PORTED_RVA: 0x4cda024
        private void UpdateBoostMode()
        {
            int levelIndex = _player.Get<global::Assets.Core.Models.Resources.ResourceCollection>("resources")
                .Get<global::Assets.Core.Models.Resources.IExperienceResource>("experience").CurrentLevelIndex;
            double boostAmount = _experienceResource.Modifier.Generate(_manager.Player, null);
            double baseBoost = _player.Resources[_viewDescription.BaseBoostResource].GetAmount();
            _absBoost = global::System.Math.Abs((_boostAmount - 1.0) - baseBoost);
            bool isBoostActive = _absBoost > 0.001f && (float)(levelIndex + 1) < _viewDescription.IgnoreBoostLevel;

            if (_boostAmount == boostAmount && _isBoostActive == isBoostActive)
            {
                return;
            }

            _boostAmount = boostAmount;
            _isBoostActive = isBoostActive;
            Container.Bar.SetPreparedColor(GetCurrentColor());
            Container.ExpBoostGo.SetSafeActive(_isBoostActive);
            Container.BoostAmountLabel.text = string.Format(_viewDescription.BoostString, global::System.Math.Round(((_boostAmount - baseBoost) - 1.0) * 100.0));
        }

        // PORTED_RVA: 0x4cd9d98
        private global::UnityEngine.Color GetCurrentColor()
        {
            if (_isBoostActive && _absBoost > (double)_viewDescription.ExperienceBoostActivationValue)
            {
                return _viewDescription.ActiveBoostColor;
            }
            return _viewDescription.InactiveBoostColor;
        }

        // PORTED_RVA: 0x4cda514
        private void UpdateBoostAnimation()
        {
            if (!_isBoostActive)
            {
                return;
            }

            if (_animationDelay >= _viewDescription.AnimationPeriod)
            {
                _animationDelay = 0f;
                if (_absBoost > (double)_viewDescription.ExperienceBoostActivationValue)
                {
                    Container.DelayAnimation.Play();
                }
            }
            else
            {
                _animationDelay += global::UnityEngine.Time.deltaTime;
            }
        }

        // PORTED_RVA: 0x4cda59c
        private float CalculateExperiencePercent(int levelIndex)
        {
            if (_experienceResource.CurrentLevelIndex != levelIndex)
            {
                return 1f;
            }
            if (_experienceResource.Levels.Count <= levelIndex + 1)
            {
                return 1f;
            }
            int prevExp = levelIndex == 0 ? 0 : _experienceResource.Levels[levelIndex - 1].ExperienceAmount;
            int nextExp = _experienceResource.Levels[levelIndex].ExperienceAmount;
            return (float)(_experienceResource.GetAmount() - (double)prevExp) / (float)(nextExp - prevExp);
        }

        // PORTED_RVA: 0x4cd999c
        private void UpdateView(bool isAnimated)
        {
            int currentLevelIndex = _experienceResource.CurrentLevelIndex;
            UpdateLevel(currentLevelIndex + 1);
            Container.BarAnimation.SetValue(CalculateExperiencePercent(currentLevelIndex), isAnimated);
            if (_experienceResource.CurrentLevelIndex + 1 >= _experienceResource.Levels.Count)
            {
                Container.PercentLabel.text = string.Empty;
            }
            if (global::Assets.Core.Any.Platform.CurrentLdoePlatform != global::Assets.Core.Manager.LdoePlatform.Pc)
            {
                RotateLevelPanels(_manager, Container);
            }
        }

        // PORTED_RVA: 0x4cda994
        private void UpdateLevel(int newLevel)
        {
            Container.LevelLabel.text = newLevel.ToString();
        }

        // PORTED_RVA: 0x4cdac28
        private void UpdatePercent(float percent)
        {
            Container.PercentLabel.text = ((int)(percent * 100f)).ToString() + "%";
            Container.Bar.fillAmount = percent;
        }

        // PORTED_RVA: 0x4cda9dc
        private void RotateLevelPanels(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Gui.MainUI.ExperienceBar.ExperienceContainer container)
        {
            double points = manager.References.Amounts[_manager.References.PlayerPerks.PointsAmountId].Amount.Generate(manager.Player, null);
            if (container.LevelPanel != null)
            {
                container.LevelPanel.SetSafeActive(points <= 0.0);
            }
            if (container.LevelUpPanel != null)
            {
                container.LevelUpPanel.SetSafeActive(points > 0.0);
            }
        }

        // PORTED_RVA: 0x4cdacf4
        public void OnEnable()
        {
            Container.ExpLabel.enabled = false;
        }

        // PORTED_RVA: 0x4cdad1c
        public override void Dispose()
        {
            Container.ExpAnimation.Stop();
            if (_experienceResource != null)
            {
                _experienceResource.AmountChanged -= OnExperienceChanged;
                _experienceResource.LevelChanged -= OnLevelChanged;
            }
            if (_claimedPerkPointsResource != null)
            {
                _claimedPerkPointsResource.AmountChanged -= OnPerkPointsChanged;
            }
            CachedGo.SetSafeActive(false);
            _uiController = null;
        }

        // PORTED_RVA: 0x4cdafb0
        public ExperienceController()
        {
        }
    }
}
