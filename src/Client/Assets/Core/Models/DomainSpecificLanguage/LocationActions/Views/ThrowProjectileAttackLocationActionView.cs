// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ThrowProjectileAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ThrowProjectileAttackLocationActionView : WeaponAttackLocationActionView
    {
        private IResource _healthResource;
        private CharacterModel _characterModel;
        private bool _detached;

        // PORTED_RVA: 0x4657824
        public ThrowProjectileAttackLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x4657828
        protected override void OnStart()
        {
            base.OnStart();
            _characterModel = Action.Character;
            Action.OnComplete += OnComplete;
            _healthResource = _characterModel.Stats["health"];
            _healthResource.AmountChanged += OnHealthAmountChanged;
        }

        // PORTED_RVA: 0x4657b80
        protected override void OnHit(bool critical, bool blankShot)
        {
            base.OnHit(false, blankShot);
            if (ViewDescription.UseAttackSplashSfx && Character.CharacterContainer.AttackSplashSfx != null)
            {
                Character.CharacterContainer.AttackSplashSfx.Stop(0f);
            }
        }

        // PORTED_RVA: 0x4657e34
        private void OnHealthAmountChanged(IResource resource, double oldValue, double newValue)
        {
            if (resource.GetAmount() <= 0.0)
            {
                DetachAll();
            }
        }

        // PORTED_RVA: 0x46580bc
        protected void OnComplete(ILocationAction action)
        {
            DetachAll();
        }

        // PORTED_RVA: 0x4657ef4
        private void DetachAll()
        {
            if (_detached)
            {
                return;
            }
            _detached = true;
            _healthResource.AmountChanged -= OnHealthAmountChanged;
            Action.OnComplete -= OnComplete;
        }

        // PORTED_RVA: 0x46580c0
        protected override void OnDispose()
        {
            DetachAll();
            base.OnDispose();
        }
    }
}
