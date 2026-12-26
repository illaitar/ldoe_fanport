// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.InitBuilderCategoriesBehaviourController
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.BehaviourContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers
{
    public class InitBuilderCategoriesBehaviourController : LocationBehaviourControllerBase<BuilderLocationBehaviourDescription, SimpleBehaviourContext>
    {
        // PORTED_RVA: 0x5d4e060
        public InitBuilderCategoriesBehaviourController(BuilderLocationBehaviourDescription behaviourDescription, SimpleBehaviourContext context)
            : base(behaviourDescription, context)
        {
        }

        // PORTED_RVA: 0x5d4e0c0
        protected override void OnInit()
        {
            BehaviourDescription.InitBuilderCategories(BehaviourContext.BattleController.BattleContext.References, BehaviourContext.BattleController.LocationModelView);
        }

        // PORTED_RVA: 0x5d4e130
        protected override void OnBehaviourInit()
        {
        }

        // PORTED_RVA: 0x5d4e134
        protected override void Attach()
        {
        }

        // PORTED_RVA: 0x5d4e138
        protected override void Detach()
        {
        }

        // PORTED_RVA: 0x5d4e13c
        protected override void OnDisposeBehaviour()
        {
        }

        // PORTED_RVA: 0x5d4e140
        protected override void OnDispose()
        {
        }
    }
}
