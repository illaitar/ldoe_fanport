// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.MissArrowLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class MissArrowLocationActionView : ArrowLocationActionView
    {
        // PORTED_RVA: 0x463406c
        public MissArrowLocationActionView(GameManager manager, BattleController battleController, MissArrowLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x4634074
        protected override void OnTargetReached()
        {
            AttachArrowToTarget();
            base.OnTargetReached();
        }

        // PORTED_RVA: 0x4634090
        private void AttachArrowToTarget()
        {
            AttachedToTransformArrowFx fx = Manager.CacheManager.Take<AttachedToTransformArrowFx>(CacheType.Object, ViewDescription.AttachObjectKey);
            fx.Init(
                Manager,
                null,
                new Vector3(Action.Position.x, ViewDescription.AttachHeight, Action.Position.z),
                _arrowController.Container.Transform.rotation,
                ViewDescription.AttachTime);
        }

        // PORTED_RVA: 0x46341ac
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
