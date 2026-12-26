// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.RectangularAttackWithProjectileLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.MovingObjects;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class RectangularAttackWithProjectileLocationActionView : RectangularAttackLocationActionView
    {
        private ArrowController _arrowController;
        private readonly RectangularAttackWithProjectileLocationActionViewDescription _viewDescription;

        // PORTED_RVA: 0x4644ca0
        public RectangularAttackWithProjectileLocationActionView(GameManager manager, BattleController battleController, RectangularAttackLocationAction action)
            : base(manager, battleController, action)
        {
            _viewDescription = ViewDescription as RectangularAttackWithProjectileLocationActionViewDescription;
            _attackAction.OnHit += InitProjectile;
        }

        // PORTED_RVA: 0x4644dfc
        private void InitProjectile(bool critical, bool blankShot)
        {
            _arrowController = Manager.CacheManager.Take<ArrowController>(CacheType.Object, _viewDescription.FlyObjectKey);
            _arrowController.Container.FollowObject.ResetFollow(true);
            Vector3 startPosition = Character.Model.Position + _viewDescription.ProjectileStartPositionOffset;
            Vector3 direction = _attackAction.HasAnyTarget ? (_attackAction.GetTargetPosition() - Character.Model.Position).normalized : Character.CharacterContainer.transform.forward;
            Vector3 endPosition = Character.Model.Position + direction * _attackAction.Description.MaxDistance + _viewDescription.ProjectileStartPositionOffset;
            _arrowController.StartMoving(startPosition, endPosition, _viewDescription.ProjectileSpeed);
        }
    }
}
