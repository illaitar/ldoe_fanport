// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.SlotMachineLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.SlotMachine;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public sealed class SlotMachineLocationActionView : LocationActionView<SlotMachineLocationAction, SlotMachineLocationActionViewDescription>
    {
        private readonly CameraMover _cameraMover;
        private ISlotMachineObjectContainer _slotMachineContainer;

        // PORTED_RVA: 0x464d104
        public SlotMachineLocationActionView(GameManager manager, BattleController battleController, SlotMachineLocationAction action) : base(manager, battleController, action)
        {
            MoveCameraCurvesSo curves = manager.LoadManager.GetLoader(LoaderType.Other).Get<MoveCameraCurvesSo>(ViewDescription.CurvesForMoveAddressable);
            _cameraMover = new CameraMover(battleController.CameraSystemController, curves);
        }

        // PORTED_RVA: 0x464d21c
        protected override void OnInit()
        {
            base.OnInit();
            _slotMachineContainer = (ISlotMachineObjectContainer)BattleController.LocationController.ObjectsCollection.GetLyingLocationObjectPair((LocationObjectModel)Action.Target).Value.Container;
            Vector3 targetPos = Action.Target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            (Vector3 position, Vector3 middlePosition, Vector3 rotation) = ViewDescription.CameraTarget.GetInfo(targetPos);
            _cameraMover.MoveCameraToPosition(position, middlePosition, rotation);
            Dictionary<string, object> param = new Dictionary<string, object>
            {
                { "content_id", ViewDescription.ContentId },
                { "target_id", Action.Target.LocationObjectId },
                { "enter_camera_duration", _cameraMover.MoveDuration }
            };
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("slot_machine_dialog", param));
            Manager.ModelView.DialogsModel.DialogHide += OnDialogHide;
        }

        // PORTED_RVA: 0x464d878
        private void OnDialogHide(string dialogId)
        {
            if (dialogId != "slot_machine_dialog")
            {
                return;
            }
            // PORTED_RVA: 0x464dacc
            _cameraMover.ReturnCameraToOriginalPosition(_ => Action.ActionComplete());
        }

        // PORTED_RVA: 0x464d948
        private void OnCameraReturn()
        {
            Action.ActionComplete();
        }

        // PORTED_RVA: 0x464d960
        protected override void OnActionComplete(ILocationAction action)
        {
            _slotMachineContainer.PlayHeaderStart();
        }

        // PORTED_RVA: 0x464da04
        protected override void OnDispose()
        {
            Manager.ModelView.DialogsModel.DialogHide -= OnDialogHide;
            _cameraMover.Stop();
            base.OnDispose();
        }
    }
}
