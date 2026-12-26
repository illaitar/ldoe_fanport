// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.InstantStartBikePushingBikeLocationAction
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class InstantStartBikePushingBikeLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private ILocationObject _targetObject;

        public BattleContext Context
        {
            // PORTED_RVA: 0x456b6d0
            get;
            // PORTED_RVA: 0x456b6d8
            private set;
        }

        public TransportModel TransportModel
        {
            // PORTED_RVA: 0x456b6e0
            get;
            // PORTED_RVA: 0x456b6e8
            private set;
        }

        public CharacterModel Character
        {
            // PORTED_RVA: 0x456b6f0
            get;
            // PORTED_RVA: 0x456b6f8
            private set;
        }

        // PORTED_RVA: 0x456b700
        public InstantStartBikePushingBikeLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _targetObject = target;
            Character = (CharacterModel)owner;
            Context = context;
            TransportModel = (TransportModel)target;
        }

        // PORTED_RVA: 0x456b834
        protected override void OnInit()
        {
            Character.States.Activate("busy");
            Character.States.Activate("stun_resist");
            Character.States.Activate("push_bike");
            Character.States.Deactivate("default");
            TransportModel.SetDriver(Character);
        }

        // PORTED_RVA: 0x456bab0
        protected override void OnStart()
        {
            Complete();
            LocationActionDescriptionBase pushActionDescr = Context.References.LocationActions["push_bike"];
            ILocationAction pushAction = FactoryManager.Factory.Build<ILocationAction>(pushActionDescr.Type, pushActionDescr, Context, TransportModel, _targetObject);
            Context.LocationModel.Actions.AddAction(pushAction);
        }

        // PORTED_RVA: 0x456bcec
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x456bcf0
        protected override void Disposed()
        {
        }
    }
}
