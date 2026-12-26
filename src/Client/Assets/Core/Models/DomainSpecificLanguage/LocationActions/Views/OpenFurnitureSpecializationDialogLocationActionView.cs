// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.OpenFurnitureSpecializationDialogLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Dialogs.FurnitureSpecializationDialog;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Rooms;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class OpenFurnitureSpecializationDialogLocationActionView : OpenDialogLocationActionView<SimpleOpenDialogLocationAction, SimpleLocationActionViewDescription>
    {
        private FurnitureBuildingDescription _furnitureBuildingDescription;
        private IBuilding _building;
        private IRoom _room;

        // PORTED_RVA: 0x463b47c
        public OpenFurnitureSpecializationDialogLocationActionView(GameManager manager, BattleController battleController, SimpleOpenDialogLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x463b4ec
        protected override void OnActionComplete(ILocationAction action)
        {
            if (Action.Target is IBuilding building && building.Description is FurnitureBuildingDescription)
            {
                _building = building;
                _furnitureBuildingDescription = (FurnitureBuildingDescription)_building.Description;
                _room = Action.Context.LocationModel.RoomsModel.GetRoom(_building.X, _building.Y);
                if (_room != null && _room.GetRoomInfo().Item1 == _furnitureBuildingDescription.Specialization)
                {
                    OpenDialog();
                    return;
                }

                FurnitureSpecializationDescription specialization = Manager.References.FurnitureSpecializationViews[_furnitureBuildingDescription.Specialization];
                Notify notify = new Notify
                {
                    Text = LocalizationManager.GetTermTranslation(specialization.FailNotification),
                    HudType = NotifyHudType.Neutral,
                    Icon = string.Empty,
                    IconColor = Color.white
                };
                BattleController.Player.ShowNotificationMessage(notify, string.Empty);
            }
        }

        // PORTED_RVA: 0x463ba8c
        protected override void OpenDialog()
        {
            if (_building == null || _room == null || _furnitureBuildingDescription == null)
            {
                return;
            }

            Dictionary<string, object> dialogParams = new Dictionary<string, object>();
            dialogParams.Add("room", _room);
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(Action.Description.DialogId, dialogParams));
        }
    }
}
