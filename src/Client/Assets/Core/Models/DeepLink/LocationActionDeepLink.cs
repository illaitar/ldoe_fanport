// PORTED_CLASS: Assets.Core.Models.DeepLink.LocationActionDeepLink
using System.Collections.Generic;
using Extensions;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DeepLink
{
    public class LocationActionDeepLink : DeepLink
    {
        private readonly string _actionId;

        // PORTED_RVA: 0x5e20980
        public LocationActionDeepLink(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            _actionId = descrNode.GetString("action_id", "");
        }

        // PORTED_RVA: 0x5e20a1c
        public override void Invoke(BattleContext context)
        {
            LocationActionDescriptionBase description = context.References.LocationActions[_actionId];
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(description.Type, description, context, context.Player.Character, null);
            context.LocationModel.Actions.AddAction(action);
        }
    }
}
