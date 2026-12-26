// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.StopCharacterMoveLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class StopCharacterMoveLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly IState _cancelled;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x45b1880
            get;
            // PORTED_RVA: 0x45b1888
            private set;
        }

        // PORTED_RVA: 0x45b1890
        public StopCharacterMoveLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
            Character = (CharacterModel)owner;
            _cancelled = Character.States["cancel_action"];
        }

        // PORTED_RVA: 0x45b19fc
        protected override void OnInit()
        {
            _cancelled.Changed += OnCancelledChanged;
            Character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x45b1b88
        protected override void OnStart()
        {
            Character.ClearDpadSpeed();
            Complete();
        }

        // PORTED_RVA: 0x45b1be4
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45b1be8
        private void OnCancelledChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x45b1c30
        protected override void Completed()
        {
            base.Completed();
            _cancelled.Changed -= OnCancelledChanged;
        }

        // PORTED_RVA: 0x45b1d44
        protected override void Disposed()
        {
        }
    }
}
