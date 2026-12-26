// PORTED_CLASS: Assets.Core.Models.LocationEventAction.CreateLocationEntityActionLocationEventActionDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.LocationEventAction
{
    public class CreateLocationEntityActionLocationEventActionDescription : LocationEventActionDescription
    {
        private readonly string _action;

        // PORTED_RVA: 0x5cde110
        public CreateLocationEntityActionLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _action = descrNode.GetString("action", "");
        }

        // PORTED_RVA: 0x5cde19c
        protected override void OnMake(IEntity playerEntity, IEntity location, IArguments arguments)
        {
            LocationActionDescriptionBase description = References.Instance.LocationActions[_action];
            Player player = (Player)playerEntity;
            BattleContext battleContext = new BattleContext(player, null, (LocationModel)location, player.References, player.Context.AnalyticsManager, player.TsNow, player.Context.ModelView, null, null, null);
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(description.Type, new object[] { description, battleContext, player.Character, null });
            location.Get<LocationEntityActions>("actions").AddAction(action);
        }
    }
}
