// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.HitTargetArrowLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.Weapon.Views;
using Extensions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class HitTargetArrowLocationActionView : ArrowLocationActionView
    {
        private readonly CharacterController _targetController;
        private readonly HitArrowLocationAction _hitAction;
        private readonly bool _ricochet;

        // PORTED_RVA: 0x4610e70
        public HitTargetArrowLocationActionView(GameManager manager, BattleController battleController, HitArrowLocationAction action)
            : base(manager, battleController, action)
        {
            _targetController = battleController.Characters[action.TargetCharacterModel];
            _hitAction = (HitArrowLocationAction)Action;
            _ricochet = _hitAction.Ricochet;
        }

        // PORTED_RVA: 0x4611014
        protected override void OnTargetReached()
        {
            HitArrowLocationAction hitAction = (HitArrowLocationAction)Action;
            WeaponView weaponView = Manager.References.WeaponViews[hitAction.WeaponDescription.Id];
            _targetController.PlaySound(weaponView.GetHitSounds(hitAction.WeaponStack, 0));
            _targetController.CharacterContainer.DeathSplashSfx.Play(
                _targetController.CharacterContainer.DeathTransfrom.position,
                _owner.CharacterContainer.DeathTransfrom.position);
            AttachArrowToTarget();
            _arrowController.ClearPosition();
            Manager.CacheManager.Release(_arrowController);
        }

        // PORTED_RVA: 0x46111a4
        private void AttachArrowToTarget()
        {
            if (!_ricochet)
            {
                AttachedToTransformArrowFx fx = Manager.CacheManager.Take<AttachedToTransformArrowFx>(CacheType.Object, ViewDescription.AttachObjectKey);
                Quaternion rotation = Quaternion.Euler((Action.TargetPosition - _owner.Model.Position).RotationVector());
                CharacterContainer container = _targetController.CharacterContainer;
                Transform attachTransform = container.AnimatorController.Ragdoll.Count > 0
                    ? container.AnimatorController.Ragdoll[_hitAction.PartIndex].transform
                    : container.DeathTransfrom;
                fx.Init(Manager, attachTransform, new Vector3(0f, 0f, -ViewDescription.AttachDepth), rotation, ViewDescription.AttachTime);
            }
            else
            {
                RicochetArrowFx fx = Manager.CacheManager.Take<RicochetArrowFx>(CacheType.Object, ViewDescription.RicochetObjectKey);
                Quaternion rotation = Quaternion.Euler((Action.TargetPosition - _owner.Model.Position).RotationVector());
                fx.Init(Manager, Action.Position, rotation, ViewDescription.AttachTime);
            }
        }

        // PORTED_RVA: 0x4611484
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
