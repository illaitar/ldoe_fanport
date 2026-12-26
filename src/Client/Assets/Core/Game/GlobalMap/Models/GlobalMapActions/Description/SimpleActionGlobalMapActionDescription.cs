// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.SimpleActionGlobalMapActionDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description
{
    public class SimpleActionGlobalMapActionDescription : global::Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.GlobalMapActionDescriptionBase
    {
        private readonly string _actionId;

        // PORTED_RVA: 0x484f6ec
        public SimpleActionGlobalMapActionDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _actionId = descrNode.GetString("action_id", "");
        }

        // PORTED_RVA: 0x484f788
        public override bool Check(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments)
        {
            if (!base.Check(entity, arguments))
            {
                return false;
            }
            return entity.Context.References.Actions[_actionId].Check(entity, arguments);
        }

        // PORTED_RVA: 0x484f910
        protected override void OnMake(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments)
        {
            entity.Context.References.Actions[_actionId].Make(entity, arguments);
        }
    }
}
