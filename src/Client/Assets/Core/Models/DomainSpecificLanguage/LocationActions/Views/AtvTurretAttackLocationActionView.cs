// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.AtvTurretAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Weapon.Views;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    internal class AtvTurretAttackLocationActionView : LocationActionView<AtvTurretAttackLocationAction, AtvTurretAttackLocationActionViewDescription>
    {
        private readonly CharacterController _character;
        private readonly GeneralTransportController _transportController;
        private AtvTurretContainer _container;

        // PORTED_RVA: 0x45ed0d4
        public AtvTurretAttackLocationActionView(GameManager manager, BattleController battleController, AtvTurretAttackLocationAction action)
            : base(manager, battleController, action)
        {
            _character = BattleController.Characters[Action.Character];
            _transportController = BattleController.LocationController.ObjectsCollection.LocationTransports[Action.Transport];
        }

        // PORTED_RVA: 0x45ed258
        protected override void OnInit()
        {
            if (_transportController.CurrentPlaceholderOwner.TryGetGameObject(Action.Description.PrefabId, out GameObject gameObject)
                && gameObject.TryGetComponent(out _container))
            {
                PlayEffectSfx();
                AttackAnimation();
            }
            PlayStartSound();
        }

        // PORTED_RVA: 0x45ed42c
        private void AttackAnimation()
        {
            if (_container.Animator != null && !string.IsNullOrEmpty(ViewDescription.Animation))
            {
                _container.Animator.Play(ViewDescription.Animation, -1, float.NegativeInfinity);
            }
        }

        // PORTED_RVA: 0x45ed4f0
        private void PlayStartSound()
        {
            WeaponView weaponView = Manager.References.WeaponViews[Action.Weapon.Id];
            if (Action.HitState < weaponView.HitSoundsCount)
            {
                string sound = weaponView.GetHitSounds(null, Action.HitState);
                if (!string.IsNullOrEmpty(sound))
                {
                    PlaySound(sound);
                }
            }
        }

        // PORTED_RVA: 0x45ed5dc
        private void PlaySound(string sound)
        {
            _character.PlaySound(sound);
        }

        // PORTED_RVA: 0x45ed38c
        private void PlayEffectSfx()
        {
            if (_container.VfxRoot != null)
            {
                _container.VfxRoot.SetSelfDestruction(false);
                _container.VfxRoot.Play();
            }
        }

        // PORTED_RVA: 0x45ed5f8
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
