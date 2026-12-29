// PORTED_CLASS: Assets.Core.Game.GlobalMap.MapUI.Buttons.DestinationInfo.DestinationInfoController
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Users;
using Extensions;
using I2.Loc;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.GlobalMap.MapUI.Buttons.DestinationInfo
{
    public class DestinationInfoController : ControllerBase
    {
        public DestinationInfoContainer Container;

        private GameManager _manager;

        private GlobalMapMovement _globalMapMovement;

        private double _prevTs;

        private Player _player;

        private CameraDrag _mapCameraDrag;

        // PORTED_RVA: 0x4854dd4
        public void Init(GameManager manager, CameraDrag mapCameraDrag)
        {
            _mapCameraDrag = mapCameraDrag;
            _manager = manager;
            _player = _manager.Player;
            _globalMapMovement = _player.GlobalMapMovement;
            UpdateView();
            _globalMapMovement.MoveStarted += OnMoveStarted;
            _globalMapMovement.ChangeSpeed += OnChangeSpeed;
            _globalMapMovement.Arrived += OnArrived;
            Container.FocusButton.onClick.AddListener(OnFocusButtonClick);
            LocalizationManager.OnLocalizeEvent += LocalizationManagerOnOnLocalizeEvent;
        }

        // PORTED_RVA: 0x485546c
        private void LocalizationManagerOnOnLocalizeEvent()
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4855470
        private void OnFocusButtonClick()
        {
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.ActiveGlobalMapAdapter != null)
            {
                global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.ActiveGlobalMapAdapter.CenterOnCell(
                    global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.Session.ActiveCell);
                return;
            }
            Vector3 v3Position = _manager.Player.GlobalMapMovement.MapPoints.GetV3Position(_manager.References, _globalMapMovement.GlobalMapPointId);
            _mapCameraDrag.Focus(v3Position);
            _manager.AnalyticsManager.CurrentLocationClick();
        }

        // PORTED_RVA: 0x4855078
        public void UpdateView()
        {
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled)
            {
                var ow = global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance;
                var tr = ow.ActiveMapTravel;
                if (tr != null && !tr.Completed)
                {
                    Container.NameLabel.text = ow.GetCellDisplayTitleRu(tr.Target);
                    Container.DestinationLabel.gameObject.SetActive(true);
                    Container.LocationLabel.gameObject.SetActive(false);
                }
                else
                {
                    Container.NameLabel.text = ow.GetCellDisplayTitleRu(ow.Session.ActiveCell);
                    Container.DestinationLabel.gameObject.SetActive(false);
                    Container.LocationLabel.gameObject.SetActive(true);
                }
                return;
            }
            GlobalMapDescription globalMapDescription = _globalMapMovement.GlobalMapDescription;
            GlobalMapLocationDescription globalMapLocationDescription = _globalMapMovement.GlobalMapLocationDescription;
            GlobalMapLocationViewDescription globalMapLocationViewDescription = _manager.References.GlobalMapsView[globalMapDescription.Id].Locations[globalMapLocationDescription.Id];
            string id = globalMapLocationViewDescription.Id;
            if (_manager.Player.OpponentNames.ContainsKey(id))
            {
                Container.NameLabel.text = string.Format(LocalizationManager.GetTermTranslation("ui_destination_players_base"), TextHelper.CorrectName(Container.NameLabel.font, _manager.Player.OpponentNames[id]));
            }
            else
            {
                Container.NameLabel.text = LocalizationManager.GetTermTranslation(globalMapLocationViewDescription.Name.GetLabel(_manager.Player, _manager.EntityContext.Arguments));
            }
            Container.DestinationLabel.gameObject.SetActive(_globalMapMovement.IsMoving);
            Container.LocationLabel.gameObject.SetActive(!_globalMapMovement.IsMoving);
        }

        // PORTED_RVA: 0x4855500
        private void OnMoveStarted(GlobalMapMovement globalMapMovement, double timeToEnd)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4855504
        private void OnChangeSpeed(GlobalMapMovement globalMapMovement, int energyPrice, double timeToEnd)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4855508
        private void OnArrived(GlobalMapMovement globalMapMovement)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x485550c
        public override void Dispose()
        {
            LocalizationManager.OnLocalizeEvent -= LocalizationManagerOnOnLocalizeEvent;
            Container.FocusButton.onClick.RemoveListener(OnFocusButtonClick);
            Container.LocationLabel.gameObject.SetSafeActive(false);
            Container.DestinationLabel.gameObject.SetSafeActive(false);
            Container.NameLabel.Release();
            _globalMapMovement.MoveStarted -= OnMoveStarted;
            _globalMapMovement.ChangeSpeed -= OnChangeSpeed;
            _globalMapMovement.Arrived -= OnArrived;
        }

        // PORTED_RVA: 0x4855794
        public DestinationInfoController()
        {
        }
    }
}
