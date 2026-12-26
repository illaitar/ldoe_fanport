// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.NpcMultipleFakeThrowItemsLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class NpcMultipleFakeThrowItemsLocationActionView : LocationActionView<NpcMultipleFakeThrowItemsLocationAction, NpcMultipleThrowItemsLocationActionViewDescription>
    {
        private readonly CharacterController _characterController;
        private GameObject _effect;

        // PORTED_RVA: 0x4636ac0
        public NpcMultipleFakeThrowItemsLocationActionView(GameManager manager, BattleController battleController, NpcMultipleFakeThrowItemsLocationAction action)
            : base(manager, battleController, action)
        {
            _characterController = battleController.Characters[action.CharacterModel];
        }

        // PORTED_RVA: 0x4636bdc
        protected override void OnInit()
        {
            if (!string.IsNullOrEmpty(ViewDescription.Animation))
            {
                _characterController.CharacterContainer.AnimatorController.StartAction(Animator.StringToHash(ViewDescription.Animation), ViewDescription.AnimationIndex, 1f);
            }
            if (ViewDescription.UseAttackSplashSfx && _characterController.CharacterContainer.AttackSplashSfx != null)
            {
                _characterController.CharacterContainer.AttackSplashSfx.Play();
            }
            if (ViewDescription.TryGetRandomAttackStartSound(out string sound))
            {
                Manager.SoundManager.PlaySound(sound, _characterController.transform, true);
            }
            if (!string.IsNullOrEmpty(ViewDescription.EffectPath))
            {
                GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Sfx).Get<GameObject>(ViewDescription.EffectPath);
                _effect = Object.Instantiate(prefab, _characterController.transform);
            }
        }

        // PORTED_RVA: 0x4636e2c
        protected override void OnActionComplete(ILocationAction action)
        {
            TryReleaseEffect();
        }

        // PORTED_RVA: 0x4636e30
        private void TryReleaseEffect()
        {
            if (_effect != null)
            {
                Object.Destroy(_effect);
                _effect = null;
            }
        }

        // PORTED_RVA: 0x4636ed0
        protected override void OnDispose()
        {
            TryReleaseEffect();
            base.OnDispose();
        }
    }
}
