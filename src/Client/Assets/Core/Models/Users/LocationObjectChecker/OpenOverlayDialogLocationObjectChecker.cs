// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.OpenOverlayDialogLocationObjectChecker
using System.Collections.Generic;
using Assets.Core.Game.Dialogs;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class OpenOverlayDialogLocationObjectChecker : LocationObjectCheckerBase
    {
        private readonly string _dialogId;

        // PORTED_RVA: 0x6061b14
        public OpenOverlayDialogLocationObjectChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _dialogId = descrNode.GetString("dialog_id", "");
        }

        // PORTED_RVA: 0x6061bb0
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (!context.ManagerModelView.DialogsModel.OverlayDialogs.DialogLoaded(_dialogId))
            {
                return true;
            }
            ModalDialogController controller = context.ManagerModelView.DialogsModel.OverlayDialogs.Get<ModalDialogController>(_dialogId);
            controller.Blocked = false;
            return !controller.IsShow && !controller.IsAnimate;
        }
    }
}
