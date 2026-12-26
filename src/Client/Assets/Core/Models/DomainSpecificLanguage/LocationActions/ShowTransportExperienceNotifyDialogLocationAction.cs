// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ShowTransportExperienceNotifyDialogLocationAction
using Assets.Core.Game.Dialogs.ChopperMods;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ShowTransportExperienceNotifyDialogLocationAction : DelayLocationAction<DelayLocationActionDescription>
    {
        // PORTED_RVA: 0x459e100
        public ShowTransportExperienceNotifyDialogLocationAction(DelayLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x459e178
        protected override void OnDelayComplete()
        {
            base.OnDelayComplete();
            if (!_context.ManagerModelView.DecorativeNotifyQueue.IsActiveOrQueued("transport_experience_notify"))
            {
                _context.ManagerModelView.DecorativeNotifyQueue.Enqueue("transport_experience_notify", () =>
                {
                    _context.ManagerModelView.DialogsModel.OverlayDialogs.Get<TransportExperienceNotifyDialogController>("transport_experience_notify").SetupAndShow();
                });
                return;
            }

            _context.ManagerModelView.DialogsModel.OverlayDialogs.Get<TransportExperienceNotifyDialogController>("transport_experience_notify").SetupAndShow();
        }
    }
}
