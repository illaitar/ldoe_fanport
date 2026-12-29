// PORTED_CLASS: Assets.Core.Game.GlobalMap.MapUI.Buttons.GoInButton.GoInButtonController
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap.MapUI.Buttons.GoInButton
{
    public class GoInButtonController : UiPushButtonController
    {
        private GlobalMapController _sceneController;

        private Player _player;

        private GlobalMapMovement _mapMovement;

        private GlobalMapPlayerModelView _playerModelView;

        private bool _isActive;

        // PORTED_RVA: 0x4854624
        public override string KeyId => "global_map_enter_location";

        // PORTED_RVA: 0x4854664
        public override string InputActionId => "GlobalMap/EnterLocation";

        // PORTED_RVA: 0x48546a4
        // PORTED_RVA: 0x48546ac
        public GoInButtonContainer GoInContainer { get; private set; }

        // PORTED_RVA: 0x48546b4
        public void Setup(GlobalMapController sceneController, Canvas canvas, Camera targetCamera)
        {
            GoInContainer = (GoInButtonContainer)Container;
            _sceneController = sceneController;
            _playerModelView = _sceneController.PlayerModelView;
            _player = Manager.Player;
            _mapMovement = _player.GlobalMapMovement;
            _mapMovement.MoveStarted += MapMovementOnMoveStarted;
            _mapMovement.Arrived += MapMovementOnArrived;
            _mapMovement.LocationLevelChanged += OnLocationLevelChanged;
            _playerModelView.EnteringLocationStatusChanged += OnEnteringLocationStatusChanged;
            GoInContainer.FollowPoint.Init(canvas, targetCamera);
            bool flag = CalcButtonState();
            SetActive(flag);
            if (flag)
            {
                UpdateButtonPos();
            }
        }

        // PORTED_RVA: 0x4854b18
        protected override void StateDeactivated()
        {
            if (_isActive)
            {
                Manager.SoundManager.PlaySound("sounds_interface_main_click");
                if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled)
                {
                    var ow = global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance;
                    if (ow.IsAdditiveMapOverlayOpen)
                    {
                        ow.CloseAdditiveGlobalMapOverlay();
                    }
                    else
                    {
                        ow.ReturnFromGlobalMapToActiveCell();
                    }
                    return;
                }
                _playerModelView.EnterLocation();
            }
        }

        // PORTED_RVA: 0x48549e0
        private void SetActive(bool value)
        {
            _isActive = value;
            GoInContainer.Root.SetActive(value);
        }

        // PORTED_RVA: 0x4854b98
        private void MapMovementOnArrived(GlobalMapMovement globalmapmovement)
        {
            bool flag = CalcButtonState();
            SetActive(flag);
            if (flag)
            {
                UpdateButtonPos();
            }
        }

        // PORTED_RVA: 0x4854bd8
        private void MapMovementOnMoveStarted(GlobalMapMovement globalmapmovement, double timetoend)
        {
            SetActive(CalcButtonState());
        }

        // PORTED_RVA: 0x4854bf8
        private void OnLocationLevelChanged(GlobalMapMovement globalmapmovement, int currentlevel)
        {
            UpdateButtonPos();
        }

        // PORTED_RVA: 0x4854bfc
        private void OnEnteringLocationStatusChanged()
        {
            SetActive(CalcButtonState());
        }

        // PORTED_RVA: 0x48549a4
        private bool CalcButtonState()
        {
            return !_mapMovement.IsMoving && !_playerModelView.IsEnteringLocation;
        }

        // PORTED_RVA: 0x4854a0c
        private void UpdateButtonPos()
        {
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled)
            {
                var ow = global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance;
                Vector3 owPos = ow.ActiveGlobalMapAdapter != null
                    ? ow.ActiveGlobalMapAdapter.CellToWorldOnTerrain(ow.Session.ActiveCell, 0f) + new Vector3(0f, 0f, -2.5f)
                    : global::Assets.Core.Game.OpenWorld.OpenWorldGlobalMapSceneAdapter.CellToWorld(ow.Session.ActiveCell, 0f) + new Vector3(0f, 0f, -2.5f);
                GoInContainer.FollowPoint.Follow(owPos);
                return;
            }
            Vector3 position = _sceneController.Container.LocationPoints.IsContains(_mapMovement.GlobalMapLocationDescription.Id)
                ? _sceneController.Container.LocationPoints.Get(_mapMovement.GlobalMapLocationDescription.Id).DefaultButtonsPosition
                : (Manager.Player.GlobalMapMovement.MapPoints.GetV3Position(Manager.References, _mapMovement.GlobalMapPointId) + new Vector3(0f, 0f, -1.75f));
            GoInContainer.FollowPoint.Follow(position);
        }

        // PORTED_RVA: 0x4854c1c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4854c20
        protected override void OnDispose()
        {
            _mapMovement.MoveStarted -= MapMovementOnMoveStarted;
            _mapMovement.Arrived -= MapMovementOnArrived;
            _mapMovement.LocationLevelChanged -= OnLocationLevelChanged;
            _playerModelView.EnteringLocationStatusChanged -= OnEnteringLocationStatusChanged;
        }

        // PORTED_RVA: 0x4854dc4
        public GoInButtonController()
        {
        }
    }
}
