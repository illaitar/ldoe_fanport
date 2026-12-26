// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationDoorController
using Assets.Core.Any.Tween;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class LocationDoorController : global::Assets.Core.Game.Battle.Location.Generation.LocationDoorControllerBase
    {
        private global::Assets.Core.Game.Battle.Location.Generation.LocationDoorContainer _container;

        // PORTED_RVA: 0x4ad11ec
        public override float Radius => _container.TargetSelectorRadius;

        // PORTED_RVA: 0x4ad1204
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view)
        {
            _container = (LocationDoorContainer)Container;
            base.Init(manager, battleController, location, view);
        }

        // PORTED_RVA: 0x4ad1630
        protected override void OnOpen(bool immediately)
        {
            foreach (TweenVector3Animation tweenAnimation in _container.TweenAnimations)
            {
                tweenAnimation.Play(immediately);
            }
        }

        // PORTED_RVA: 0x4ad1780
        protected override void OnClose(bool immediately)
        {
            foreach (TweenVector3Animation tweenAnimation in _container.TweenAnimations)
            {
                tweenAnimation.PlayInvert(immediately);
            }
        }

        // PORTED_RVA: 0x4ad18cc
        public override void Dispose()
        {
            if (_container != null)
            {
                foreach (TweenVector3Animation tweenAnimation in _container.TweenAnimations)
                {
                    tweenAnimation.Stop();
                }
            }
            base.Dispose();
        }

        // PORTED_RVA: 0x4ad1ae0
        public LocationDoorController()
        {
        }
    }
}
