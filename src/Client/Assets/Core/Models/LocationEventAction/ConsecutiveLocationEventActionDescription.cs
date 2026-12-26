// PORTED_CLASS: Assets.Core.Models.LocationEventAction.ConsecutiveLocationEventActionDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Models.LocationEventAction
{
    public class ConsecutiveLocationEventActionDescription : AsyncLocationEventActionDescription
    {
        private readonly IList<ILocationEventActionDescription> _actions;

        // PORTED_RVA: 0x5cdc868
        public ConsecutiveLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IList<IDictionary<string, object>> nodeList = descrNode.GetNodeList("actions");
            _actions = new List<ILocationEventActionDescription>();
            foreach (IDictionary<string, object> node in nodeList)
            {
                _actions.Add(FactoryManager.Factory.Build<ILocationEventActionDescription>(node.GetString("type", ""), new object[] { node }));
            }
        }

        // PORTED_RVA: 0x5cdcd40
        protected override async IAwaiter<Unit> OnAsyncMake(IEntity player, IEntity location, IArguments arguments)
        {
            foreach (ILocationEventActionDescription action in _actions)
            {
                if (action is AsyncLocationEventActionDescription asyncAction)
                {
                    await asyncAction.AsyncMake(player, location, arguments);
                }
                else
                {
                    action.Make(player, location, arguments);
                }
            }
            return Unit.unit;
        }
    }
}
