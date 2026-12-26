// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.OpenShopPackGlobalMapActionDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description
{
    public class OpenShopPackGlobalMapActionDescription : global::Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.GlobalMapActionDescriptionBase
    {
        private readonly string _packId;

        // PORTED_RVA: 0x484f58c
        public OpenShopPackGlobalMapActionDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _packId = descrNode.GetString("pack_id", "");
        }

        // PORTED_RVA: 0x484f628
        protected override void OnMake(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments)
        {
            entity.Context.ModelView.DialogsModel.ShowShopPackDialogDeferred(_packId, null);
        }
    }
}
