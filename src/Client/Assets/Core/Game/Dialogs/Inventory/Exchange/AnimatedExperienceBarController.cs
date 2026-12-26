// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Exchange.AnimatedExperienceBarController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.Resources;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Exchange
{
    public sealed class AnimatedExperienceBarController : ControllerBase
    {
        [Space]
        public CustomText Level;
        public CustomText Description;
        [Space]
        public CounterAnimation Count;
        public SpriteFeelAnimation Bar;
        [Space]
        public float AnimationDuration = 0.6f;
        [Space]
        [SerializeField]
        private Button _infoButton;
        [SerializeField]
        private StateElementBase _infoState;
        private IExperienceResource _experience;
        private IDictionary<int, string> _levelsDescription;
        private string _defaultLevelDescription;
        private Action _onInfoButtonClicked;

        // PORTED_RVA: 0x50d17cc
        public void Init(
            IExperienceResource experience,
            IDictionary<int, string> levelsDescription,
            string defaultLevelDescription,
            Action onInfoButtonClicked = null)
        {
            if (InitedController)
            {
                return;
            }
            _experience = experience;
            _levelsDescription = levelsDescription;
            _defaultLevelDescription = defaultLevelDescription;
            _onInfoButtonClicked = onInfoButtonClicked;
            if (_infoState != null)
            {
                _infoState.State = _onInfoButtonClicked != null ? 1 : 0;
            }
            UpdateView(true);
            UpdateLevel();
            Attach();
            InitedController = true;
        }

        // PORTED_RVA: 0x50d23b0
        private void OnExperienceChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x50d23b8
        private void OnLevelChanged(IResource resource, int oldValue, int newValue)
        {
            UpdateLevel();
        }

        // PORTED_RVA: 0x50d23bc
        private void OnInfoButtonClicked()
        {
            _onInfoButtonClicked?.Invoke();
        }

        // PORTED_RVA: 0x50d18fc
        private void UpdateView(bool immediately = false)
        {
            int amount = (int)_experience.GetAmount();
            int currentLevelIndex = _experience.CurrentLevelIndex;
            int recountedLevelIndex = _experience.RecountedLevelIndex;
            float progress = 1f;
            int minExp = 0;
            if (!IsMaxLevel())
            {
                minExp = recountedLevelIndex == 0 ? 0 : _experience.Levels[recountedLevelIndex - 1].ExperienceAmount;
                int maxExp = _experience.Levels[recountedLevelIndex].ExperienceAmount;
                progress = (float)(amount - minExp) / (maxExp - minExp);
            }
            else if (_experience is InfinityExperienceResource infinityExperience)
            {
                int infLevel = infinityExperience.GetLevelIndex(amount);
                int prevExp = infinityExperience.GetExperienceAmount(infLevel - 1);
                int nextExp = infinityExperience.GetExperienceAmount(infLevel);
                minExp = prevExp;
                progress = (float)(amount - prevExp) / ((float)nextExp - (float)prevExp);
            }
            Bar.StopAndReset();
            if (currentLevelIndex < recountedLevelIndex && !immediately)
            {
                float from = Bar.To;
                float remaining = 1f - from;
                float firstDuration = AnimationDuration * (remaining / (remaining + progress));
                float secondDuration = AnimationDuration - firstDuration;
                Bar.From = from;
                Bar.To = 1f;
                Bar.Duration = firstDuration;
                Bar.AddOnFinish(_ =>
                {
                    Bar.From = 0f;
                    Bar.Duration = secondDuration;
                    Bar.To = progress;
                    Bar.Play();
                });
            }
            else
            {
                Bar.Duration = AnimationDuration;
                Bar.From = immediately ? progress : Bar.To;
                Bar.To = progress;
            }
            Bar.Play(immediately);
            Count.StopAndReset();
            UpdateCounterFormat();
            Count.From = immediately ? amount - minExp : Count.To;
            Count.To = amount - minExp;
            Count.Play(immediately);
        }

        // PORTED_RVA: 0x50d1edc
        private void UpdateLevel()
        {
            UpdateCounterFormat();
            Level.text = string.Format(
                LocalizationManager.GetTermTranslation("ui_reputation_item_window_level"),
                _experience.RecountedLevelIndex + 1);
            string term = _levelsDescription.TryGetValue(_experience.RecountedLevelIndex, out string levelDesc)
                ? levelDesc
                : _defaultLevelDescription;
            Description.text = LocalizationManager.GetTermTranslation(term);
        }

        // PORTED_RVA: 0x50d2570
        private void UpdateCounterFormat()
        {
            if (!IsMaxLevel())
            {
                int levelIndex = _experience.RecountedLevelIndex;
                int minExp = levelIndex == 0 ? 0 : _experience.Levels[levelIndex - 1].ExperienceAmount;
                int maxExp = _experience.Levels[levelIndex].ExperienceAmount;
                Count.StringFormat = "{0:0}/" + string.Format("{0}", maxExp - minExp);
            }
            else if (_experience is InfinityExperienceResource infinityExperience)
            {
                int levelIndex = infinityExperience.GetLevelIndex((int)_experience.GetAmount());
                int minExp = infinityExperience.GetExperienceAmount(levelIndex - 1);
                int maxExp = infinityExperience.GetExperienceAmount(levelIndex);
                Count.StringFormat = "{0:0}/" + string.Format("{0}", (float)maxExp - (float)minExp);
            }
            else
            {
                Count.StringFormat = LocalizationManager.GetTermTranslation("ui_short_maximum");
            }
        }

        // PORTED_RVA: 0x50d23e0
        private bool IsMaxLevel()
        {
            return _experience.RecountedLevelIndex + 1 >= _experience.Levels.Count;
        }

        // PORTED_RVA: 0x50d21a0
        private void Attach()
        {
            _experience.AmountChanged += OnExperienceChanged;
            _experience.LevelChanged += OnLevelChanged;
            _infoButton.onClick.AddListener(OnInfoButtonClicked);
        }

        // PORTED_RVA: 0x50d2a4c
        private void Detach()
        {
            _experience.AmountChanged -= OnExperienceChanged;
            _experience.LevelChanged -= OnLevelChanged;
            _infoButton.onClick.RemoveListener(OnInfoButtonClicked);
        }

        // PORTED_RVA: 0x50d2c64
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            Detach();
            Bar.Stop();
            Count.Stop();
            InitedController = false;
        }

        // PORTED_RVA: 0x50d2cb4
        public AnimatedExperienceBarController()
        {
        }
    }
}
