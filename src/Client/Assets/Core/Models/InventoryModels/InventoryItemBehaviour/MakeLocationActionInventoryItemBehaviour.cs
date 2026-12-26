// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryItemBehaviour.MakeLocationActionInventoryItemBehaviour
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryItemBehaviour
{
    public class MakeLocationActionInventoryItemBehaviour : InventoryItemBehaviour
    {
        private readonly LocationActionDescriptionBase _action;

        // PORTED_RVA: 0x5db2704
        public LocationActionDescriptionBase ActionDescription => _action;

        // PORTED_RVA: 0x5db2348
        public MakeLocationActionInventoryItemBehaviour(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            string actionId = descrNode.GetString("action", "");
            _action = References.Instance.LocationActions[actionId];
        }

        // PORTED_RVA: 0x5db243c
        public override bool Check(IEntity entity, IArguments arguments = null)
        {
            return _requirement.Check(entity, arguments);
        }

        // PORTED_RVA: 0x5db24f4
        public override void Use(Player player, LocationModel location, CharacterModel character, IInventories inventories, References references, IInventoryStack stack)
        {
            BattleContext context = new BattleContext(player, null, location, references, player.Context.AnalyticsManager, player.TsNow, player.Context.ModelView, null, null, null);
            ILocationAction action = FactoryManager.Instance.Build<ILocationAction>(_action.Type, _action, context, character, null);
            location.Actions.AddAction(action);
        }
    }
}
