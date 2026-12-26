// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.BunkerProgressController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Resources;
using Extensions;
using Assets.Core.Factory;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog
{
    public class BunkerProgressController : ControllerBase
    {
        [SerializeField]
        private Image _progressBar;
        [SerializeField]
        private CustomText _chestName;
        [SerializeField]
        private GameObject _leftTimeRoot;
        [SerializeField]
        private CustomText _leftTime;
        [SerializeField]
        private SpriteFeelAnimation _progressBarAnimation;
        [SerializeField]
        private CounterAnimation _pointsCounterAnimation;
        [SerializeField]
        private ScaleAnimation _chestGlow;
        [SerializeField]
        private Vector3 _chestGlowMaxScale;

        private GameManager _manager;
        private BunkersDescription _description;
        private BunkersDialogModelView _modelView;
        private IExperienceResource _experience;
        private IAmountObserver _availableToCollectTsObserver;
        private int _currentLevel;
        private bool _timeHidden;
        private Queue<float> _progress;
        private bool _inAnimate;

        // PORTED_RVA: 0x52f2940
        public void Init(GameManager manager, BunkersDescription description, BunkersDialogModelView modelView)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _description = description;
            _modelView = modelView;
            _progress = new Queue<float>();
            _experience = _description.GetExperienceResource(_manager.Player);
            _currentLevel = _experience.CurrentLevelIndex;
            _availableToCollectTsObserver = FactoryManager.Factory.Build<IAmountObserver>(_description.AvailableToCollectTs.Type, new object[]
            {
                _manager.Player,
                _description.AvailableToCollectTs
            });
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x52f2cac
        private void UpdateView()
        {
            UpdateTime();
            int level = _experience.CurrentLevelIndex;
            int prevExp = _experience.GetExperienceAmount(level - 1);
            double curExp = _experience.ExperienceAmount;
            int nextExp = _experience.GetExperienceAmount(level);
            int levelDelta = nextExp - prevExp;
            double curProgress = curExp - prevExp;
            _progressBar.fillAmount = (float)curProgress / levelDelta;
            _chestName.text = string.Format(LocalizationManager.GetTermTranslation(_description.ChestName, true), _currentLevel + 1);
            _pointsCounterAnimation.Label.text = _experience.IsMaxLevel
                ? LocalizationManager.GetTermTranslation(_description.MaxLevelTerm, true)
                : string.Format("{0}/{1}", curProgress, levelDelta);
        }

        // PORTED_RVA: 0x52f36c8
        private void OnForceModelViewUpdate()
        {
            _currentLevel = _experience.CurrentLevelIndex;
            UpdateView();
        }

        // PORTED_RVA: 0x52f377c
        private void OnSecondsRateTick()
        {
            UpdateTime();
        }

        // PORTED_RVA: 0x52f33d4
        private void UpdateTime()
        {
            if (_experience.MaxLevelIndex + 1 <= _currentLevel)
            {
                SetTimeState(false);
                return;
            }

            double left = _description.AvailableToCollectTs.Generate(_manager.Player, _manager.EntityContext.Arguments) - _manager.TsNow.Now;
            if (left <= 0.0)
            {
                if (!_timeHidden)
                {
                    SetTimeState(false);
                    _modelView.CallRewardsUnlocked();
                }
                return;
            }

            SetTimeState(true);
            _leftTime.SetText(TextHelper.ParsTime(left, false));
        }

        // PORTED_RVA: 0x52f37cc
        private void OnExperienceChanged(double oldValue, double newValue, double overdraft)
        {
            if (_experience.MaxLevelIndex < _experience.CurrentLevelIndex)
            {
                return;
            }

            if (newValue < oldValue || Math.Abs(oldValue - newValue) < 0.0010000000474974513)
            {
                return;
            }

            _progress.Enqueue(CalcChestProgress(oldValue, newValue));
            if (_inAnimate)
            {
                return;
            }

            _inAnimate = true;
            _currentLevel = _experience.CurrentLevelIndex;
            RecursiveProgressAnimation(_progress.Dequeue());
        }

        // PORTED_RVA: 0x52f41f4
        private void OnTsAmountChanged(IAmountObserver observer)
        {
            UpdateTime();
        }

        // PORTED_RVA: 0x52f3780
        private void SetTimeState(bool state)
        {
            _leftTimeRoot.SetSafeActive(state);
            _timeHidden = !state;
        }

        // PORTED_RVA: 0x52f3a30
        private float CalcChestProgress(double oldValue, double newValue)
        {
            if (newValue < oldValue)
            {
                return 0f;
            }

            int oldLvl = _experience.GetLevelIndex(oldValue);
            int newLvl = _experience.GetLevelIndex(newValue);
            if (_experience.MaxLevelIndex < newLvl)
            {
                return newLvl - oldLvl;
            }

            int prevExp = _experience.GetExperienceAmount(newLvl - 1);
            int nextExp = _experience.GetExperienceAmount(newLvl);
            return (float)(newValue - prevExp) / (nextExp - prevExp) + (newLvl - oldLvl);
        }

        // PORTED_RVA: 0x52f3cec
        private void RecursiveProgressAnimation(float progress, bool isFirstIteration = true)
        {
            _progressBarAnimation.Stop();
            _pointsCounterAnimation.Stop();
            if (Math.Abs(progress) < 1e-05f && _experience.IsMaxLevel)
            {
                _progressBarAnimation.Progress.fillAmount = 1f;
                _pointsCounterAnimation.Label.SetText(LocalizationManager.GetTermTranslation(_description.MaxLevelTerm, true));
                _inAnimate = false;
                return;
            }

            _progressBarAnimation.From = isFirstIteration ? _progressBarAnimation.Progress.fillAmount : 0f;
            _pointsCounterAnimation.From = isFirstIteration ? _pointsCounterAnimation.From : 0f;
            float clamped = Mathf.Clamp01(progress);
            _progressBarAnimation.To = clamped;
            int delta = _experience.GetExperienceAmount(_currentLevel) - _experience.GetExperienceAmount(_currentLevel - 1);
            _pointsCounterAnimation.To = (float)Math.Round(clamped * delta);
            _pointsCounterAnimation.StringFormat = "{0:0}/" + delta;
            if (progress >= 1f)
            {
                _progressBarAnimation.AddOnFinish(_ =>
                {
                    _currentLevel++;
                    _chestName.text = string.Format(LocalizationManager.GetTermTranslation(_description.ChestName, true), _currentLevel + 1);
                    string poolId = _description.BunkerChestRewardsId.GetLabel(_manager.Player, _manager.EntityContext.Arguments);
                    IList<int> addedCards = _description.BunkerChestRewards[poolId].ViewRewardsOfBunkerLevels[_currentLevel - 1];
                    if (_currentLevel < _experience.MaxLevelIndex + 1)
                    {
                        IList<int> nextCards = _description.BunkerChestRewards[poolId].ViewRewardsOfBunkerLevels[_currentLevel];
                        _modelView.CallLevelUp(addedCards, nextCards);
                    }
                    else
                    {
                        UpdateTime();
                        _modelView.CallLevelUp(addedCards, new List<int>());
                        _modelView.CallRewardsUnlocked();
                    }
                    RecursiveProgressAnimation(progress - 1f, false);
                });
            }
            else
            {
                _progressBarAnimation.AddOnFinish(_ =>
                {
                    if (_progress.Count > 0)
                    {
                        RecursiveProgressAnimation(_progress.Dequeue());
                        return;
                    }
                    _inAnimate = false;
                });
            }
            _progressBarAnimation.Play();
            _pointsCounterAnimation.Play();
        }

        // PORTED_RVA: 0x52f4200
        private void OnLevelUp(IList<int> arg1, IList<int> arg2)
        {
            _chestGlow.gameObject.SetSafeActive(true);
            _chestGlow.From = Vector3.zero;
            _chestGlow.To = _chestGlowMaxScale;
            _chestGlow.PinPong = true;
            _chestGlow.Play();
        }

        // PORTED_RVA: 0x52f30b0
        private void Attach()
        {
            _manager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
            _experience.OnExperienceAmountChanged += OnExperienceChanged;
            _modelView.ForceViewUpdate += OnForceModelViewUpdate;
            _modelView.OnLevelUp += OnLevelUp;
            _availableToCollectTsObserver.Changed += OnTsAmountChanged;
            _availableToCollectTsObserver.Attach();
        }

        // PORTED_RVA: 0x52f42c0
        private void Detach()
        {
            _manager.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;
            _experience.OnExperienceAmountChanged -= OnExperienceChanged;
            _modelView.ForceViewUpdate -= OnForceModelViewUpdate;
            _modelView.OnLevelUp -= OnLevelUp;
            _availableToCollectTsObserver.Changed -= OnTsAmountChanged;
            _availableToCollectTsObserver.Detach();
        }

        // PORTED_RVA: 0x52f45e8
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            Detach();
            _progress.Clear();
            _progressBarAnimation.Stop();
            _pointsCounterAnimation.StopAndReset();
        }

        // PORTED_RVA: 0x52f4680
        public BunkerProgressController()
        {
        }
    }
}
