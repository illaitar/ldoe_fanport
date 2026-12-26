// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ReduceMusicVolumeLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ReduceMusicVolumeLocationActionView : LocationActionView<ReduceMusicVolumeLocationAction, ReduceMusicVolumeLocationActionViewDescription>
    {
        private CharacterModel _characterModel;
        private CharacterModel _playerCharacter;
        private SoundManager _soundManager;

        // PORTED_RVA: 0x464518c
        public ReduceMusicVolumeLocationActionView(GameManager manager, BattleController battleController, ReduceMusicVolumeLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x46451fc
        protected override void OnInit()
        {
            base.OnInit();
            _characterModel = Action.Character;
            _playerCharacter = Manager.Player.Character;
            _soundManager = Manager.SoundManager;
            AdjustMusicVolume();
            _characterModel.OnChangePosition += OnChangePositions;
            _playerCharacter.OnChangePosition += OnChangePositions;
        }

        // PORTED_RVA: 0x4645414
        private void OnChangePositions(Vector3 arg1, Vector3 arg2, bool arg3, bool arg4)
        {
            AdjustMusicVolume();
        }

        // PORTED_RVA: 0x4645344
        private void AdjustMusicVolume()
        {
            float volume = ViewHelpers.CalculateLocationMusicVolumeAdjustment(_characterModel.Position, _playerCharacter.Position, ViewDescription.ZeroVolumeDistance, ViewDescription.MaxVolumeDistance);
            _soundManager.SetOverrideMusicVolume(volume, ViewDescription.FadeTime);
        }

        // PORTED_RVA: 0x4645418
        protected override void OnActionComplete(ILocationAction action)
        {
            _soundManager.SetOverrideMusicVolume(1f, ViewDescription.FadeTime);
        }

        // PORTED_RVA: 0x4645474
        protected override void OnDispose()
        {
            base.OnDispose();
            _characterModel.OnChangePosition -= OnChangePositions;
            _playerCharacter.OnChangePosition -= OnChangePositions;
        }
    }
}
