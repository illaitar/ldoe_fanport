// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SetCaughtUsePointLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SetCaughtUsePointLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        // PORTED_RVA: 0x459b530
        public SetCaughtUsePointLocationAction(
            SimpleLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x459b5a8
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x459b5ac
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x459b5f4
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x459b5f8
        protected override void Disposed()
        {
        }
    }
}
