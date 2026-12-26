// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPlayerController
using Assets.Core.Any;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Dialogs.ChopperMods;
using Assets.Core.Game.GlobalMap.PlayerPoint;
using Assets.Core.Game.GlobalMap.Road;
using Assets.Core.Manager;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Transport.View;
using Assets.Core.Models.TsNow;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap
{
    public class GlobalMapPlayerController
    {
        private readonly GameManager _manager;

        private readonly RoadController _roadController;

        private readonly GlobalMapMovement _globalMapMovement;

        private readonly GlobalMapPlayerContainer _container;

        private readonly ITsNow _tsNow;

        private bool _ride;

        private FollowPersistentTarget _followTarget;

        // PORTED_RVA: 0x4833ca4
        public GlobalMapPlayerController(GameManager manager, GlobalMapController sceneController)
        {
            _manager = manager;
            _container = sceneController.Container.PlayerPoint;
            _roadController = sceneController.Container.RoadController;
            _roadController.Init(manager);
            _globalMapMovement = _manager.Player.GlobalMapMovement;
            _tsNow = _manager.TsNow;
            GlobalMapUiContainer uiContainer = sceneController.GlobalMapUiController.Container;
            _container.Init(_manager, uiContainer.MainCanvas, uiContainer.MapCamera, _globalMapMovement, _roadController, uiContainer.MapPointersController.Container.PlayerPointer);
        }

        // PORTED_RVA: 0x4838df8
        public void Attach()
        {
            _container.SetActive(true);
            Vector2 position = _manager.Player.GlobalMapMovement.MapPoints.GetPosition(_manager.References, _globalMapMovement.GlobalMapPointId);
            _container.FollowPoint.Follow(position);
            _followTarget = new FollowPersistentTarget(() => _container.Current3DPosition, false);
            _container.FollowPointer.Follow(_followTarget);
            _globalMapMovement.MoveStarted += OnMoveStarted;
            _globalMapMovement.Arrived += GlobalMapMovementOnArrived;
            _globalMapMovement.ChangeSpeed += GlobalMapMovementOnChangeSpeed;
            if (_globalMapMovement.IsMoving)
            {
                MovePlayer();
            }
            else
            {
                _container.SetPosition(position);
            }
            UpdateView();
        }

        // PORTED_RVA: 0x4839484
        private void GlobalMapMovementOnChangeSpeed(GlobalMapMovement globalMapMovement, int energyPrice, double timeToEnd)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4839144
        private void UpdateView()
        {
            _roadController.SetState(_globalMapMovement.IsBoosted);
            bool isRide = _globalMapMovement.IsRide;
            if (_ride && !isRide)
            {
                UiNotifyHudController notifyHud = _manager.CacheManager.Take<UiNotifyHudController>(CacheType.Object, "ui_hud");
                notifyHud.Init(_manager);
                notifyHud.CachedTransform.position = _container.NotifyTransform.position;
                Vector3 localPosition = notifyHud.CachedTransform.localPosition;
                notifyHud.CachedTransform.localPosition = new Vector3(localPosition.x, localPosition.y + 70f, localPosition.z);
                notifyHud.Show(LocalizationManager.GetTermTranslation("out_of_fuel", true, 0, true, false, null, null, true), 32, 0.5f, 2f, NotifyHudType.Bad);
                TransportModel transport = _manager.Player.Transport.GetGlobalMapTransport();
                TransportView transportView = _manager.References.TransportViews[transport.Description.Id];
                string soundSet = transportView.GetSoundSet(transport.PaintPattern);
                TransportSoundDescription soundDescription = new TransportSoundDescription(_manager.References.ContentViews[soundSet].ParamsNode);
                string outOfFuelSound = string.IsNullOrEmpty(soundDescription.OutOfFuelSound) ? transportView.OutOfFuelSound : soundDescription.OutOfFuelSound;
                _manager.SoundManager.PlaySound(outOfFuelSound);
            }
            _ride = isRide;
            _container.UpdateIcon(isRide);
        }

        // PORTED_RVA: 0x48395f4
        private void GlobalMapMovementOnArrived(GlobalMapMovement globalMapMovement)
        {
            _ride = false;
            _roadController.Clear();
        }

        // PORTED_RVA: 0x48390ec
        private void MovePlayer()
        {
            _ride = false;
            _container.StartMove();
        }

        // PORTED_RVA: 0x4839988
        public void Update()
        {
            _container.UpdateMovement(_tsNow.Now);
        }

        // PORTED_RVA: 0x4839acc
        private void OnMoveStarted(GlobalMapMovement globalMapMovement, double timeToEnd)
        {
            MovePlayer();
        }

        // PORTED_RVA: 0x4839ad0
        public void Detach()
        {
            _globalMapMovement.MoveStarted -= OnMoveStarted;
            _globalMapMovement.Arrived -= GlobalMapMovementOnArrived;
            _globalMapMovement.ChangeSpeed -= GlobalMapMovementOnChangeSpeed;
            _followTarget.Dispose();
            _container.SetActive(false);
        }
    }
}
