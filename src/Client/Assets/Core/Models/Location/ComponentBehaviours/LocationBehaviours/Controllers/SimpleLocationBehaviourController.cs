// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.SimpleLocationBehaviourController
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.BehaviourContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers
{
    public class SimpleLocationBehaviourController : LocationBehaviourControllerBase<SimpleLocationBehaviourDescription, SimpleBehaviourContext>
    {
        // PORTED_RVA: 0x5d5152c
        public SimpleLocationBehaviourController(SimpleLocationBehaviourDescription behaviourDescription, SimpleBehaviourContext context)
            : base(behaviourDescription, context)
        {
        }

        // PORTED_RVA: 0x5d5158c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x5d51590
        protected override void OnBehaviourInit()
        {
        }

        // PORTED_RVA: 0x5d51594
        protected override void Attach()
        {
        }

        // PORTED_RVA: 0x5d51598
        protected override void Detach()
        {
        }

        // PORTED_RVA: 0x5d5159c
        protected override void OnDisposeBehaviour()
        {
        }

        // PORTED_RVA: 0x5d515a0
        protected override void OnDispose()
        {
        }
    }
}
