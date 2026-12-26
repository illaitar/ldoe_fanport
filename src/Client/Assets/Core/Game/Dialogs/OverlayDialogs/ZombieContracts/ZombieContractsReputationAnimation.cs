// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieContractsReputationAnimation
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Tween;
using Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieCatchingContracts.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts
{
    public class ZombieContractsReputationAnimation : ControllerBase
    {
        [Space]
        public GameObject MaxLevelGo;

        [Space]
        public CustomText Reputation;
        public CustomText Count;

        [Space]
        public SpriteFeelAnimation BarAnimation;
        public CounterAnimation CounterAnimation;

        private float _currentMaxMax;
        private float AnimationDuration = 0.6f;
        private IResource _points;
        private GameManager _manager;
        private ZombieCatchingContractsDialogViewDescription _description;

        // PORTED_RVA: 0x4f1fe78
        public void Init(GameManager manager, ZombieCatchingContractsDialogViewDescription description)
        {
            _description = description;
            _manager = manager;
            _points = _manager.Player.Resources.Get<IResource>(_description.ResourceId);
            _points.AmountChanged += PointsOnAmountChanged;
            UpdatePoints(true);
        }

        // PORTED_RVA: 0x4f205a4
        private void PointsOnAmountChanged(IResource resource, double oldValue, double newValue)
        {
            UpdatePoints();
        }

        // PORTED_RVA: 0x4f20070
        private void UpdatePoints(bool immediately = false)
        {
            int points = (int)_points.GetAmount();
            ZombieContractsReputation reputation = _description.GetReputation(points);
            int currentMin = reputation.LastMax;
            bool complete = reputation.Complete;
            if (!complete)
            {
                Count.enabled = true;
                MaxLevelGo.SetSafeActive(false);
            }
            else if (points >= reputation.CurrentMax)
            {
                points = reputation.CurrentMax;
            }

            int currentMax = reputation.CurrentMax;
            float prevMax = _currentMaxMax;
            _currentMaxMax = currentMax;
            float progress = (float)(points - currentMin) / (currentMax - currentMin);
            BarAnimation.StopAndReset();
            CounterAnimation.StopAndReset();
            if (!complete && prevMax > 0f && prevMax <= points && !immediately)
            {
                float current = CounterAnimation.To;
                float ratio = current == points ? 0f : Mathf.Clamp01((currentMin - current) / (points - current));
                float firstDuration = ratio * AnimationDuration;
                float secondDuration = AnimationDuration - firstDuration;
                BarAnimation.Duration = firstDuration;
                BarAnimation.From = BarAnimation.To;
                BarAnimation.To = 1f;
                BarAnimation.AddOnFinish(_ =>
                {
                    BarAnimation.From = 0f;
                    BarAnimation.Duration = secondDuration;
                    BarAnimation.To = progress;
                    BarAnimation.Play();
                });

                CounterAnimation.Format = "{0:0}/" + currentMin;
                CounterAnimation.Duration = firstDuration;
                CounterAnimation.From = BarAnimation.To;
                CounterAnimation.To = currentMin;
                CounterAnimation.AddOnFinish(_ =>
                {
                    SetReputationLabel(reputation.ReputationLabel);
                    CounterAnimation.Format = "{0:0}/" + _currentMaxMax;
                    CounterAnimation.Duration = secondDuration;
                    CounterAnimation.From = currentMin;
                    CounterAnimation.To = points;
                    CounterAnimation.Play();
                });
            }
            else
            {
                BarAnimation.Duration = AnimationDuration;
                BarAnimation.From = immediately ? progress : BarAnimation.To;
                BarAnimation.To = progress;
                if (!complete)
                {
                    SetReputationLabel(reputation.ReputationLabel);
                }
                else
                {
                    CounterAnimation.AddOnFinish(_ =>
                    {
                        Count.enabled = false;
                        MaxLevelGo.SetSafeActive(true);
                        SetReputationLabel(reputation.ReputationLabel);
                    });
                }

                CounterAnimation.Format = "{0:0}/" + _currentMaxMax;
                CounterAnimation.Duration = AnimationDuration;
                CounterAnimation.From = immediately ? points : CounterAnimation.To;
                CounterAnimation.To = points;
            }

            BarAnimation.Play(immediately);
            CounterAnimation.Play(immediately);
        }

        // PORTED_RVA: 0x4f20740
        private void SetReputationLabel(string reputationLabel)
        {
            Reputation.text = LocalizationManager.GetTermTranslation(reputationLabel, true);
        }

        // PORTED_RVA: 0x4f207e4
        public override void Dispose()
        {
            if (_points != null)
            {
                _points.AmountChanged -= PointsOnAmountChanged;
            }

            BarAnimation.Stop();
            CounterAnimation.Stop();
        }

        // PORTED_RVA: 0x4f208f8
        public ZombieContractsReputationAnimation()
        {
        }
    }
}
