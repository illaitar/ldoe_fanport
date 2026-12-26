// PORTED_CLASS: Assets.Core.Models.LocationEventAction.RunLocationActionDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.LocationEventAction
{
    public class RunLocationActionDescription : LocationEventActionDescription
    {
        private readonly string _actionId;

        // PORTED_RVA: 0x5ce0a58
        public RunLocationActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _actionId = descrNode.GetString("action_id", "");
        }

        // PORTED_RVA: 0x5ce0ae4
        protected override void OnMake(IEntity player, IEntity location, IArguments arguments)
        {
            LocationActionDescriptionBase description = player.Context.References.LocationActions.Get<LocationActionDescriptionBase>(_actionId);
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(description.Type, new object[]
            {
                description,
                player.Context.Location.BattleContext,
                player.Context.Player.Character,
                null
            });
            player.Context.Location.Actions.AddAction(action);
        }
    }
}
