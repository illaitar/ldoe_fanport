// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.HarpoonAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.MovingObjects;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Weapon.Views;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class HarpoonAttackLocationActionView : WeaponAttackLocationActionView
    {
        private HarpoonAttackLocationAction _attackAction;
        private ArrowController _arrowController;
        private HarpoonAttacKLocationActionViewDescription _viewDescription;
        private WeaponView _weaponViewDescription;

        // PORTED_RVA: 0x4610814
        public HarpoonAttackLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
            _attackAction = (HarpoonAttackLocationAction)Action;
            _viewDescription = (HarpoonAttacKLocationActionViewDescription)base.ViewDescription;
        }

        // PORTED_RVA: 0x4610980
        protected override void OnStart()
        {
            base.OnStart();
            _arrowController = Manager.CacheManager.Take<ArrowController>(CacheType.Object, _viewDescription.PoolKey);
            _arrowController.Container.Object.SetSafeActive(true);
            Transform arrowTransform = _arrowController.Container.Transform;
            arrowTransform.SetParent(Character.CharacterContainer.AnimatorController.WeaponContainer.ShootTransform, false);
            arrowTransform.localRotation = Quaternion.identity;
            arrowTransform.localPosition = _viewDescription.ArrowOffset;
            _weaponViewDescription = Manager.References.WeaponViews[Action.Weapon.Id];
        }

        // PORTED_RVA: 0x4610bec
        protected override void PlayStartSound()
        {
            string sound = _weaponViewDescription.GetHitEmptySounds(Action.WeaponStack, 0);
            if (!string.IsNullOrEmpty(sound))
            {
                PlaySound(sound);
            }
        }

        // PORTED_RVA: 0x4610cd8
        protected override void OnHit(bool critical, bool blankShot)
        {
            base.OnHit(critical, blankShot);
            ResetArrow();
            string sound = _weaponViewDescription.GetHitEmptySounds(Action.WeaponStack, 1);
            if (!string.IsNullOrEmpty(sound))
            {
                PlaySound(sound);
            }
        }

        // PORTED_RVA: 0x4610df4
        private void ResetArrow()
        {
            _arrowController.Container.Transform.SetParent(null, false);
            _arrowController.ClearPosition();
            _arrowController.Dispose();
        }

        // PORTED_RVA: 0x4610e54
        protected override void OnDispose()
        {
            base.OnDispose();
            ResetArrow();
        }
    }
}
