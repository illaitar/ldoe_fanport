// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.WheelOfFortune.VipWheelOfFortuneWheelController
using System;
using System.Collections;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Battle.Gui.WheelOfFortune;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.WheelOfFortune
{
    public sealed class VipWheelOfFortuneWheelController : ControllerBase
    {
        [SerializeField]
        private VipWheelOfFortuneWheelContainer _container;
        private const float AnglesInRound = 360f;
        private ISoundManager _soundManager;
        private IEntity _entity;
        private VipWheelOfFortuneViewDescription _viewDescription;
        private IExperienceResource _vipExperienceResource;
        private ISoundUnit _rollSound;
        private int _currentSector;
        private float _currentOffsetFromSectorCenter;

        // PORTED_RVA: 0x4af42d8
        // PORTED_RVA: 0x4af4bfc
        public event Action Complete;

        // PORTED_RVA: 0x4af3eec
        public void Init(ISoundManager soundManager, IEntity entity, VipWheelOfFortuneViewDescription viewDescription)
        {
            _soundManager = soundManager;
            _entity = entity;
            _viewDescription = viewDescription;
            _vipExperienceResource = _entity.Get<ResourceCollection>("resources").Get<IExperienceResource>(_viewDescription.VipExperienceResourceId);
            ShowRewardsOnWheel();
            RunRollAnimation(Random.Range(0, _container.SectorsCount), true);
            Attach();
        }

        // PORTED_RVA: 0x4af5154
        private void Attach()
        {
            _vipExperienceResource.LevelChanged += OnVipLevelChanged;
        }

        // PORTED_RVA: 0x4af5244
        private void OnVipLevelChanged(IResource resource, int oldValue, int newValue)
        {
            ShowRewardsOnWheel();
        }

        // PORTED_RVA: 0x4af43b4
        public void Spin(int indexOfSector)
        {
            StopAllCoroutines();
            RunRollAnimation(indexOfSector, false, _ => Complete?.Invoke());
            RunRendererAnimation();
            StartCoroutine(RunSound(_container.WheelRollSound));
            StartCoroutine(RunSound(_container.StopWheelRollSound, new WaitForSeconds(_container.RotateAnimation.Duration - 0.25f)));
        }

        // PORTED_RVA: 0x4af4d8c
        private void ShowRewardsOnWheel()
        {
            for (int i = 0; i < _container.RewardAmounts.Count; i++)
            {
                if (_container.RewardAmounts[i] == null)
                {
                    continue;
                }

                string text = _viewDescription.SectorsViewDescriptions.ContainsKey(i)
                    ? _viewDescription.SectorsViewDescriptions[i].SectorLabel.GetLabel(_entity, _entity.EntityContext.Arguments)
                    : string.Empty;
                _container.RewardAmounts[i].text = text;
            }
        }

        // PORTED_RVA: 0x4af502c
        private void RunRollAnimation(int newIndexOfSector, bool immediately = false, Action<TweenAnimation> actonOnFinish = default)
        {
            _container.RotateAnimation.Stop();
            _container.RotateAnimation.Duration = Random.Range(_container.MinTime, _container.MaxTime);
            _container.RotateAnimation.Angles = CalcAnglesForSpin(newIndexOfSector);
            _container.RotateAnimation.Axis = Vector3.right;
            if (actonOnFinish != null)
            {
                _container.RotateAnimation.AddOnFinish(actonOnFinish);
            }

            _container.RotateAnimation.Play(immediately);
            _currentSector = newIndexOfSector;
        }

        // PORTED_RVA: 0x4af5350
        private float CalcAnglesForSpin(int newIndexOfSector)
        {
            float sectorAngle = AnglesInRound / _container.SectorsCount;
            float maxOffset = sectorAngle * 0.5f - _container.MinOffsetFromSectorBorder;
            float offset = Random.Range(-maxOffset, maxOffset);
            int diff = _currentSector - newIndexOfSector;
            if (_currentSector <= newIndexOfSector)
            {
                diff += _container.SectorsCount;
            }

            float totalAngle = sectorAngle * diff + _container.AdditionalRounds * AnglesInRound - _currentOffsetFromSectorCenter;
            _currentOffsetFromSectorCenter = offset;
            return -(offset + totalAngle);
        }

        // PORTED_RVA: 0x4af5248
        private void RunRendererAnimation()
        {
            _container.RendererAnimation.Stop();
            _container.RendererAnimation.Delay = 0f;
            _container.RendererAnimation.Duration = _container.RotateAnimation.Duration * 0.95f;
            _container.RendererAnimation.Play();
        }

        // PORTED_RVA: 0x4af52b4
        private IEnumerator RunSound(string soundId, YieldInstruction soundDelay = default)
        {
            if (soundDelay != null)
            {
                yield return soundDelay;
            }

            _rollSound?.Stop();
            _rollSound = _soundManager.PlaySound(soundId);
        }

        // PORTED_RVA: 0x4af5430
        private void Detach()
        {
            _vipExperienceResource.LevelChanged -= OnVipLevelChanged;
        }

        // PORTED_RVA: 0x4af5524
        public override void Dispose()
        {
            Detach();
            StopAllCoroutines();
            _rollSound?.Stop();
            _container.RotateAnimation.Stop();
        }

        // PORTED_RVA: 0x4af55f0
        public VipWheelOfFortuneWheelController()
        {
        }
    }
}
