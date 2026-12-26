// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.PlayGuitarLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;
using Random = UnityEngine.Random;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class PlayGuitarLocationActionView : LocationActionView<PlayGuitarLocationAction, PlayGuitarLocationActionViewDescription>
    {
        private readonly CharacterController _characterController;
        private ISoundUnit _currentSound;
        private string _currentSoundId;
        private Action _currentAction;
        private double _pauseTime;
        private int _estimateCount;

        // PORTED_RVA: 0x463f418
        public PlayGuitarLocationActionView(GameManager manager, BattleController battleController, PlayGuitarLocationAction action)
            : base(manager, battleController, action)
        {
            _characterController = BattleController.Characters[Action.Character];
            Action.Character.CallSetTool(ViewDescription.ToolId);
            Action.Character.CallAnimation(ViewDescription.Animation, ViewDescription.AnimationIndex, string.Empty, -1);
            _currentAction = StartPlay;
            Action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x463f66c
        private void OnUpdate(double deltaTime)
        {
            _pauseTime -= deltaTime;
            if (_pauseTime <= 0.0)
            {
                _currentAction?.Invoke();
            }
        }

        // PORTED_RVA: 0x463f69c
        private void StartPlay()
        {
            _currentSoundId = GetRandomSoundId();
            _estimateCount = ViewDescription.SoundDict[_currentSoundId];
            PlayCurrent();
        }

        // PORTED_RVA: 0x463f814
        private void PlayCurrent()
        {
            _currentSound = Manager.SoundManager.PlayMusic(_currentSoundId, _characterController.CachedTransform, true, ViewDescription.FadeIn);
            _pauseTime = _currentSound != null ? _currentSound.Length - ViewDescription.FadeOut : 0.0;
            _estimateCount--;
            _currentAction = _estimateCount > 0 ? PlayCurrent : StopPlay;
        }

        // PORTED_RVA: 0x463f9d0
        private void StopPlay()
        {
            _pauseTime = ViewDescription.FadeOut + ViewDescription.PauseTime;
            if (_currentSound != null)
            {
                _currentSound.Stop(ViewDescription.FadeOut);
            }
            _currentAction = StartPlay;
        }

        // PORTED_RVA: 0x463f730
        private string GetRandomSoundId()
        {
            int index = Random.Range(0, ViewDescription.SoundList.Count);
            while (true)
            {
                string soundId = ViewDescription.SoundList[index];
                if (soundId != _currentSoundId)
                {
                    return soundId;
                }
                if (ViewDescription.SoundList.Count < 2)
                {
                    return soundId;
                }
                index = Random.Range(0, ViewDescription.SoundList.Count);
            }
        }

        // PORTED_RVA: 0x463fb04
        protected override void OnActionComplete(ILocationAction action)
        {
            Action.OnUpdate -= OnUpdate;
            if (_currentSound != null)
            {
                _currentSound.Stop(ViewDescription.FadeOut);
            }
            Action.Character.CallSetTool(null);
            _currentAction = null;
        }

        // PORTED_RVA: 0x463fc70
        protected override void OnDispose()
        {
            base.OnDispose();
            Action.OnUpdate -= OnUpdate;
        }
    }
}
