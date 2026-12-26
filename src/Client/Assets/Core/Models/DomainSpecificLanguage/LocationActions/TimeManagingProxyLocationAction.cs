// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.TimeManagingProxyLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class TimeManagingProxyLocationAction : ProxyLocationActionBase<DelayProxyLocationActionDescription>, ICharacterAndTargetLocationAction, ICharacterLocationAction, ILocationAction, ISerializableObject, ITargetLocationAction
    {
        private double _elapsedTime;
        private ILocationAction _action;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x45b9f70
            get;
        }

        public new ILocationObject Target
        {
            // PORTED_RVA: 0x45b9f78
            get => _target;
        }

        // PORTED_RVA: 0x45b9f80
        public TimeManagingProxyLocationAction(DelayProxyLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Character = (CharacterModel)_owner;
        }

        // PORTED_RVA: 0x45ba04c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45ba050
        protected override void OnStart()
        {
            if (!Description.IsSimple)
            {
                Character.States.Activate("busy");
                Character.States.Deactivate("default");
            }
            _action = DoAction();
        }

        // PORTED_RVA: 0x45ba1f4
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            if (_elapsedTime >= Description.Delay)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x45ba288
        protected override void Completed()
        {
            base.Completed();
            if (!Description.IsSimple)
            {
                Character.States.Deactivate("busy");
                Character.States.Activate("default");
            }
        }

        // PORTED_RVA: 0x45ba42c
        protected override void Disposed()
        {
            _action?.Dispose();
        }
    }
}
