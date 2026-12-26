// PORTED_CLASS: Assets.Core.Models.DeepLink.OpenOverlayDialogDeepLink
using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DeepLink
{
    public class OpenOverlayDialogDeepLink : DeepLink
    {
        private readonly string _dialogId;
        private readonly IDictionary<string, object> _dialogParams;

        // PORTED_RVA: 0x5e20dc0
        public OpenOverlayDialogDeepLink(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            _dialogId = descrNode.GetString("dialog_id", "");
            _dialogParams = global::Extensions.RawNodeDetacher.DetachRawNode(descrNode.TryGetNode("params"));
        }

        // PORTED_RVA: 0x5e20e98
        public override void Invoke(BattleContext context)
        {
            context.ManagerModelView.DialogsModel.ShowOverlayDialog(new DialogParams(_dialogId, new Dictionary<string, object>(_dialogParams)));
        }
    }
}
