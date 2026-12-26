// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ResetAtvHarpoonLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    internal class ResetAtvHarpoonLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        public TransportModel TransportModel
        {
            // PORTED_RVA: 0x4596a60
            get;
        }

        // PORTED_RVA: 0x4596a68
        public ResetAtvHarpoonLocationAction(
            SimpleLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            TransportModel = ((CharacterModel)owner).Transport;
        }

        // PORTED_RVA: 0x4596b24
        protected override void OnInit()
        {
            TransportModel.Context.ModelView.GameEventsManager.TriggerEvent("ResetAtvHarpoon");
        }

        // PORTED_RVA: 0x4596b90
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x4596bd8
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4596bdc
        protected override void Disposed()
        {
        }
    }
}
