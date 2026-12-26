// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseGasStationPalletLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.DragBoxObjects.Views;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UseGasStationPalletLocationActionView : LocationActionView<UseGasStationPalletLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x465ebf8
        public UseGasStationPalletLocationActionView(GameManager manager, BattleController battleController, UseGasStationPalletLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x465ec68
        protected override void OnActionComplete(ILocationAction action)
        {
            if (Action.Increment <= 0)
            {
                return;
            }

            ResourceComponentDescription resourceComp = Action.Pallet.Description.Components.Get<ResourceComponentDescription>("location_resource");
            IResource locationResource = BattleController.Location.Resources.Get<IResource>(resourceComp.GetResourceId());
            List<string> associationKeys = Manager.References.ContentViews[Action.Pallet.Description.Id].ParamsNode.GetStringList("association_keys");
            DragBoxObjectView dragBoxView = Manager.References.DragBoxObjectViews[associationKeys[(int)locationResource.GetAmount()]];
            Manager.SoundManager.PlaySound(dragBoxView.DropSound);
        }
    }
}
