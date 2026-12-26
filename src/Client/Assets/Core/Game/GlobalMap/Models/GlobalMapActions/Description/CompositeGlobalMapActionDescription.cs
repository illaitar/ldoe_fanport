// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.CompositeGlobalMapActionDescription
using System.Linq;
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description
{
    public class CompositeGlobalMapActionDescription : global::Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.GlobalMapActionDescriptionBase
    {
        private readonly global::System.Collections.Generic.IList<global::Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.IGlobalMapActionDescription> _actions;

        // PORTED_RVA: 0x484df3c
        public CompositeGlobalMapActionDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _actions = CreateDescriptionList<global::Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.IGlobalMapActionDescription>(descrNode.GetNodeList("actions"));
        }

        // PORTED_RVA: 0x484e180
        public override bool Check(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments)
        {
            return _actions.All(action => action.Check(entity, arguments));
        }

        // PORTED_RVA: 0x484e284
        protected override void OnMake(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments)
        {
            foreach (global::Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.IGlobalMapActionDescription action in _actions)
            {
                action.Make(entity, arguments);
            }
        }
    }
}
