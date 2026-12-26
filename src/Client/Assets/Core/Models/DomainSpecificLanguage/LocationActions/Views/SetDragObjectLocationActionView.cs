// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.SetDragObjectLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class SetDragObjectLocationActionView : LocationActionView<SetDragObjectLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x4648fc4
        public SetDragObjectLocationActionView(GameManager manager, BattleController battleController, SetDragObjectLocationAction action) : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x4649034
        protected override void OnActionComplete(ILocationAction action)
        {
            string resourceId = Action.Target.Description.Components.Get<ResourceComponentDescription>("location_resource").GetResourceId();
            int index = (int)BattleController.Location.Resources.Get<IResource>(resourceId).GetAmount();
            string key = Manager.References.ContentViews[Action.Target.Description.Id].ParamsNode.GetStringList("association_keys")[index];
            Manager.SoundManager.PlaySound(Manager.References.DragBoxObjectViews[key].DropSound);
        }
    }
}
