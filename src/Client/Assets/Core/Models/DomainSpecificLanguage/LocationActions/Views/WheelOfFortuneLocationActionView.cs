// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.WheelOfFortuneLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.SlotMachine;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine;
using Assets.Core.Game.Battle.Location.SunLight;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Property;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public sealed class WheelOfFortuneLocationActionView : LocationActionView<SlotMachineLocationAction, SlotMachineLocationActionViewDescription>
    {
        private const string WheelDialogId = "wheel_dialog";
        private readonly CameraMover _cameraMover;
        private readonly SunLightSystem _sunLightSystem;
        private float _initialShadowDistance;
        private float _targetShadowDistance;
        private float _shadowAnimationDelay;

        // PORTED_RVA: 0x4666bbc
        public WheelOfFortuneLocationActionView(GameManager manager, BattleController battleController, SlotMachineLocationAction action)
            : base(manager, battleController, action)
        {
            MoveCameraCurvesSo curves = Manager.LoadManager.GetLoader(LoaderType.Other).Get<MoveCameraCurvesSo>(ViewDescription.CurvesForMoveAddressable);
            _cameraMover = new CameraMover(battleController.CameraSystemController, curves);
            _sunLightSystem = battleController.SunLightController;
        }

        // PORTED_RVA: 0x4666cf0
        protected override async void OnInit()
        {
            base.OnInit();
            _initialShadowDistance = _sunLightSystem.ShadowDistance;
            _targetShadowDistance = ViewDescription.TargetShadowDistance;
            _shadowAnimationDelay = ViewDescription.ShadowAnimationDelay;
            Vector3 targetPos = Action.Target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            (Vector3, Vector3, Vector3) info = ViewDescription.CameraTarget.GetInfo(targetPos);
            _cameraMover.MoveCameraToPosition(info.Item1, info.Item2, info.Item3, OnCameraMovedIn);

            Dictionary<string, object> dialogParams = new Dictionary<string, object>
            {
                { "content_id", ViewDescription.ContentId },
                { "location_object", Action.Target },
                { "enter_camera_duration", _cameraMover.MoveDuration },
            };

            if (!await Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(WheelDialogId, dialogParams)))
            {
                _cameraMover.ReturnCameraToOriginalPosition(null, true);
                Action.ActionComplete();
            }
            else
            {
                Manager.ModelView.DialogsModel.DialogHide += OnDialogHide;
                Action.OnUpdate += Update;
            }
        }

        // PORTED_RVA: 0x4666d98
        private void OnCameraMovedIn(TweenAnimation animation)
        {
            _sunLightSystem.ShadowDistance = _targetShadowDistance;
            _sunLightSystem.UpdateSunLightRendering();
        }

        // PORTED_RVA: 0x4666dbc
        private void Update(double deltaTime)
        {
            _shadowAnimationDelay -= (float)deltaTime;
            if (_shadowAnimationDelay > 0f || !_cameraMover.IsInProcess)
            {
                return;
            }

            _sunLightSystem.ShadowDistance = Mathf.Lerp(_sunLightSystem.ShadowDistance, _targetShadowDistance, Mathf.Clamp01(_cameraMover.EvaluateAnimationProgress()));
            _sunLightSystem.UpdateSunLightRendering();
        }

        // PORTED_RVA: 0x4666e70
        private void OnDialogHide(string dialogId)
        {
            if (dialogId != WheelDialogId)
            {
                return;
            }

            _shadowAnimationDelay = 0f;
            _targetShadowDistance = _initialShadowDistance;
            _cameraMover.ReturnCameraToOriginalPosition(OnCameraReturn);
        }

        // PORTED_RVA: 0x4666f4c
        private void OnCameraReturn(TweenAnimation animation)
        {
            Action.ActionComplete();
        }

        // PORTED_RVA: 0x4666f64
        protected override void OnActionComplete(ILocationAction action)
        {
            _sunLightSystem.ShadowDistance = _initialShadowDistance;
            _sunLightSystem.UpdateSunLightRendering();
        }

        // PORTED_RVA: 0x4666f88
        protected override void OnDispose()
        {
            Manager.ModelView.DialogsModel.DialogHide -= OnDialogHide;
            Action.OnUpdate -= Update;
            _cameraMover.Stop();
            base.OnDispose();
        }
    }
}
