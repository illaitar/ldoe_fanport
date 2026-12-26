// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPointController
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.GlobalMap.GlobalMapPoint;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap
{
    public abstract class GlobalMapPointController
    {
        protected readonly Player _player;

        protected readonly GameManager _manager;

        protected readonly GlobalMapMovement _globalMapMovement;

        protected readonly GlobalMapUiController _globalMapUiController;

        protected readonly GlobalMapPlayerModelView _playerModelView;

        protected readonly GlobalMapLocationDescription _locationDescription;

        protected readonly IGlobalMapPointContainer _container;

        protected readonly GlobalMapLocationViewDescription _locationViewDescription;

        protected Vector3 _followPosition;

        private GlobalMapLocationRequirementsDescription _requirements;

        private readonly List<IRequirementObserver> _requirementObservers = new List<IRequirementObserver>();

        // PORTED_RVA: 0x483a550
        public Vector3 FollowPosition => _followPosition;

        public abstract Transform RootTransform { get; }

        // PORTED_RVA: 0x4835874
        protected GlobalMapPointController(GameManager manager, GlobalMapUiController globalMapUiController, Player player, GlobalMapPlayerModelView playerModelView, GlobalMapLocationDescription locationDescription, IGlobalMapPointContainer container)
        {
            _manager = manager;
            _player = player;
            _playerModelView = playerModelView;
            _locationDescription = locationDescription;
            _globalMapUiController = globalMapUiController;
            _container = container;
            _container.Init(_globalMapUiController.Container.MainCanvas, _globalMapUiController.Container.MapCamera);
            _globalMapMovement = _manager.Player.GlobalMapMovement;
            _locationViewDescription = _player.References.GlobalMapsView[_player.GlobalMapMovement.GlobalMapDescription.Id].Locations[locationDescription.Id];
        }

        // PORTED_RVA: 0x4836208
        public virtual void Attach()
        {
            _requirements = _locationDescription.Requirements;
            ApplyRequirementsState(_requirements.Check(_player));
            foreach (KeyValuePair<string, IRequirement> requirement in _requirements)
            {
                IRequirementObserver observer = FactoryManager.Factory.Build<IRequirementObserver>(requirement.Value.Type, _player, requirement.Value);
                _requirementObservers.Add(observer);
                observer.Completed += OnRequirementObserverCompleted;
                observer.Incompleted += OnRequirementObserverIncompleted;
                observer.Attach();
            }
            Vector2 position = _manager.Player.GlobalMapMovement.MapPoints.GetPosition(_manager.References, _locationDescription);
            Physics.Raycast(new Ray(new Vector3(position.x, 10f, position.y), Vector3.down), out RaycastHit hitInfo, 1 << 26);
            _followPosition = new Vector3(position.x, hitInfo.point.y, position.y);
            _container.Follow(_followPosition);
            _container.OnClick += OnButtonClick;
            if (_player.OpponentNames.TryGetValue(_locationDescription.Id, out string userName))
            {
                _container.SetUserName(userName);
            }
        }

        // PORTED_RVA: 0x48371a4
        public virtual void SetMarkerActive(bool active)
        {
            _container.SetMarkerActive(active);
        }

        // PORTED_RVA: 0x483a81c
        protected virtual void ApplyRequirementsState(bool state)
        {
            _container.SetActive(state);
        }

        // PORTED_RVA: 0x4837720
        protected virtual void OnRequirementObserverCompleted(IRequirementObserver observer)
        {
            ApplyRequirementsState(true);
            _container.Follow(_followPosition);
        }

        // PORTED_RVA: 0x4837828
        protected virtual void OnRequirementObserverIncompleted(IRequirementObserver observer)
        {
            ApplyRequirementsState(false);
        }

        // PORTED_RVA: 0x483a8c8
        protected void OnButtonClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            string dialogId = null;
            string type = _locationDescription.Type;
            if (type == "horde")
            {
                dialogId = "zombie_hord";
            }
            else if (type == "raid")
            {
                dialogId = "raiders_attack";
            }
            if (!string.IsNullOrEmpty(dialogId))
            {
                _globalMapUiController.Container.OverlayDialogsController.Get(dialogId).Show();
                return;
            }
            if (_globalMapMovement.IsMoving)
            {
                return;
            }
            if (_playerModelView.IsEnteringLocation)
            {
                return;
            }
            YesNoDialog yesNoDialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("yes_no");
            if (yesNoDialog.IsShow)
            {
                return;
            }
            GlobalMapLocationViewDescription currentLocationView = _manager.References.GlobalMapsView[_globalMapMovement.GlobalMapDescription.Id].Locations[_globalMapMovement.GlobalMapLocationDescription.Id];
            foreach (GlobalMapLocationExitNotifiesViewDescription exitNotify in currentLocationView.ExitNotifies)
            {
                if (_manager.References.Requirements[exitNotify.RequirementId].Requirement.Check(_manager.Player))
                {
                    yesNoDialog.Setup(exitNotify.ContentId);
                    yesNoDialog.AddOnConfirm(OnNotify);
                    yesNoDialog.Show();
                    return;
                }
            }
            SelectLocation();
        }

        // PORTED_RVA: 0x483b04c
        private void OnNotify(bool result)
        {
            if (result)
            {
                SelectLocation();
            }
        }

        // PORTED_RVA: 0x483af28
        public void SelectLocation()
        {
            if (!_player.ServerCommandModel.IsEmpty)
            {
                return;
            }
            MapPoint mapPoint = new MapPoint(_locationDescription, _followPosition);
            _playerModelView.SelectMapPoint(mapPoint);
        }

        // PORTED_RVA: 0x4837d68
        public virtual void Detach()
        {
            _container.OnClick -= OnButtonClick;
            _container.SetActive(false);
            foreach (IRequirementObserver observer in _requirementObservers)
            {
                observer.Detach();
                observer.Completed -= OnRequirementObserverCompleted;
                observer.Incompleted -= OnRequirementObserverIncompleted;
            }
            _requirementObservers.Clear();
        }
    }
}
