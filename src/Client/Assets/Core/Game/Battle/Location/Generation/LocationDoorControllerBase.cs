// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationDoorControllerBase
using Assets.Core.Models.DecorObjects.Views;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public abstract class LocationDoorControllerBase : global::Assets.Core.Game.Battle.Location.Generation.UseDecorControllerBase
    {
        private global::Assets.Core.Models.DecorObjects.Views.LocationDoorView _locationDoorView;
        private global::Assets.Core.Game.Battle.Location.Generation.LocationDoorContainerBase _baseContainer;
        private bool _state;

        // PORTED_RVA: 0x4ad1af0
        public override float Radius => 1f;

        // PORTED_RVA: 0x4ad1af8
        public override string ControllerTag => "location_door";

        // PORTED_RVA: 0x4ad12f0
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view)
        {
            _locationDoorView = (LocationDoorView)view;
            _baseContainer = (LocationDoorContainerBase)Container;
            base.Init(manager, battleController, location, view);
            SimpleLocationObject simpleLocationObject = (SimpleLocationObject)_locationObject;
            simpleLocationObject.SetAsPrimitiveProperty("trigger_id", _locationDoorView.TriggerId);
            simpleLocationObject.SetAsPrimitiveProperty("requirement_id", _locationDoorView.RequirementId);
            simpleLocationObject.SetAsPrimitiveProperty("price_id", _locationDoorView.PriceId);
            simpleLocationObject.SetAsPrimitiveProperty("closed_notify", _locationDoorView.ClosedNotify);
            _state = LocationModel.CheckTrigger(_locationDoorView.TriggerId);
            if (_state)
            {
                Open(true);
            }
            else
            {
                Close(true);
            }
            LocationModel.TriggerChanged += OnTriggerChanged;
        }

        // PORTED_RVA: 0x4ad1c30
        protected override string GetLocationObjectId()
        {
            return _locationDoorView.LocationObjectId;
        }

        // PORTED_RVA: 0x4ad1c48
        private void OnTriggerChanged(string triggerid, bool value)
        {
            if (triggerid != View.TriggerId || _state == value)
            {
                return;
            }
            _state = value;
            if (value)
            {
                Open(false);
            }
            else
            {
                Close(false);
            }
        }

        // PORTED_RVA: 0x4ad1b38
        private void Open(bool immediately)
        {
            if (!immediately)
            {
                GameManager.SoundManager.PlaySound(_locationDoorView.OpenSound, _baseContainer.Transform);
            }
            SetupParts(true);
            OnOpen(immediately);
        }

        protected abstract void OnOpen(bool immediately);

        // PORTED_RVA: 0x4ad1bb4
        private void Close(bool immediately)
        {
            if (!immediately)
            {
                GameManager.SoundManager.PlaySound(_locationDoorView.CloseSound, _baseContainer.Transform);
            }
            SetupParts(false);
            OnClose(immediately);
        }

        protected abstract void OnClose(bool immediate);

        // PORTED_RVA: 0x4ad1cc0
        private void SetupParts(bool state)
        {
            foreach (GameObject doorOpenedObject in _baseContainer.DoorOpenedObjects)
            {
                doorOpenedObject.SetSafeActive(state);
            }
            foreach (GameObject doorClosedObject in _baseContainer.DoorClosedObjects)
            {
                doorClosedObject.SetSafeActive(!state);
            }
        }

        // PORTED_RVA: 0x4ad1ec8
        public override bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            if (_locationDoorView.UseRule == "only_closed")
            {
                return !_state;
            }
            if (_locationDoorView.UseRule == "only_openned")
            {
                return _state;
            }
            return _locationDoorView.UseRule != "false";
        }

        // PORTED_RVA: 0x4ad1a50
        public override void Dispose()
        {
            if (LocationModel != null)
            {
                LocationModel.TriggerChanged -= OnTriggerChanged;
            }
            base.Dispose();
        }

        // PORTED_RVA: 0x4ad1ae8
        protected LocationDoorControllerBase()
        {
        }
    }
}
