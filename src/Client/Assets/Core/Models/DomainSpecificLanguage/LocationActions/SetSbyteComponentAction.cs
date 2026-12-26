// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SetSbyteComponentAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SetSbyteComponentAction : LocationActionBase<SetSbyteComponentActionDescription>
    {
        // PORTED_RVA: 0x459c8e4
        public SetSbyteComponentAction(
            SetSbyteComponentActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x459c95c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x459c960
        protected override void OnStart()
        {
            LocationObjectModel target = (LocationObjectModel)Target;
            LocationSbyteObjectComponentDescription component = target.Description.Components.Get<LocationSbyteObjectComponentDescription>(Description.Component);
            component.SetAmount(Context.LocationModel, target, Description.Value);
            Complete();
        }

        // PORTED_RVA: 0x459ca94
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x459ca98
        protected override void Disposed()
        {
        }
    }
}
