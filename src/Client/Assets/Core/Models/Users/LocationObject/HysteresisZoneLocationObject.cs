// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.HysteresisZoneLocationObject
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Location;
using Assets.Core.Models.Model;
using Assets.Core.Models.Property;
using Assets.Core.Models.Transport;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObject
{
    public class HysteresisZoneLocationObject : ILocationObject, IUIdentified
    {
        private readonly LocationDescription _locationDescription;
        private readonly HashSet<ILocationObject> _hysteresisObjects = new HashSet<ILocationObject>();
        private readonly Dictionary<string, IProperty> _properties;
        private readonly ActualProperty<bool> _activeState;

        // PORTED_RVA: 0x6075320
        public event LocationObjectHandler OnPreEnter;

        // PORTED_RVA: 0x6075458
        public event LocationObjectHandler OnEnter;

        // PORTED_RVA: 0x6075590
        public event LocationObjectHandler OnStay;

        // PORTED_RVA: 0x60756c8
        public event LocationObjectHandler OnExit;

        // PORTED_RVA: 0x6075800
        public event LocationObjectHandler OnUse;

        // PORTED_RVA: 0x6075938
        public event LocationObjectHandler OnAttack;

        // PORTED_RVA: 0x6075a70
        public event Action DataChanged;

        // PORTED_RVA: 0x6075ba8
        public string LocationObjectId => Id;

        // PORTED_RVA: 0x6075bb0
        private string Id { get; }

        // PORTED_RVA: 0x60767d8
        public string UId { get; private set; }

        // PORTED_RVA: 0x6075bb8
        public HysteresisZoneLocationObject(string id, LocationDescription locationDescription)
        {
            _locationDescription = locationDescription;
            _properties = new Dictionary<string, IProperty>();
            _activeState = new ActualProperty<bool>(true);
            _properties.Add("active", _activeState);
            Id = id;
        }

        // PORTED_RVA: 0x6075d64
        public void Process(BattleContext context, CharacterModel character, Vector3 newPosition, Vector3 oldPosition)
        {
            if (!_activeState.Value)
            {
                return;
            }

            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && context.Player.GlobalMapMovement.CurrentLevel == 0
                && context.Player.Character == character)
            {
                return;
            }

            bool isLocationCharacter = context.Player.Character != character;
            double health = character.Stats["health"].GetAmount();
            if (!Contains(character))
            {
                if ((CheckLeavePosition(newPosition, isLocationCharacter) && !CheckLeavePosition(oldPosition, isLocationCharacter) && health > 0.0)
                    || (CheckLeavePosition(newPosition, isLocationCharacter, 3) && health > 0.0))
                {
                    _hysteresisObjects.Add(character);
                    CallEnter(character);
                }
            }
            else if (!CheckBorderPosition(newPosition) && CheckBorderPosition(oldPosition))
            {
                _hysteresisObjects.Remove(character);
                CallExit(character);
            }
        }

        // PORTED_RVA: 0x60761c0
        public void ProcessTransport(BattleContext context, TransportModel model, Bounds bounds, Vector3 oldPosition)
        {
            if (!_activeState.Value)
            {
                return;
            }

            if (model.Driver == null)
            {
                return;
            }

            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && context.Player.GlobalMapMovement.CurrentLevel == 0
                && context.Player.Character == model.Driver)
            {
                return;
            }

            double health = model.Driver.Stats["health"].GetAmount();
            Bounds oldBounds = new Bounds { center = oldPosition, extents = bounds.extents };

            if (!Contains(model))
            {
                if ((CheckLeaveBoundsPosition(bounds) && !CheckLeaveBoundsPosition(oldBounds) && health > 0.0)
                    || (CheckLeaveBoundsPosition(bounds) && health > 0.0))
                {
                    _hysteresisObjects.Add(model);
                    CallEnter(model);
                }
            }
            else if (!CheckBorderBoundsPosition(bounds) && CheckBorderBoundsPosition(oldBounds))
            {
                _hysteresisObjects.Remove(model);
                CallExit(model);
            }
        }

        // PORTED_RVA: 0x6076064
        public bool Contains(ILocationObject model)
        {
            return _hysteresisObjects.Contains(model);
        }

        // PORTED_RVA: 0x6076618
        public Vector3 GetClosestPointOnBorder(Vector3 targetPoint)
        {
            return new Vector3(
                Mathf.Clamp(targetPoint.x, _locationDescription.MinBorderX, _locationDescription.MaxBorderX),
                targetPoint.y,
                Mathf.Clamp(targetPoint.z, _locationDescription.MinBorderZ, _locationDescription.MaxBorderZ));
        }

        // PORTED_RVA: 0x607665c
        public void RemoveObject(ILocationObject locationObject)
        {
            if (_hysteresisObjects.Contains(locationObject))
            {
                _hysteresisObjects.Remove(locationObject);
            }
        }

        // PORTED_RVA: 0x66dfb2c
        public T SetProperty<T>(string key, T property) where T : IModel
        {
            _properties.Add(key, (IProperty)property);
            return property;
        }

        // PORTED_RVA: 0x60766ec
        public bool CallPreEnter(ILocationObject owner)
        {
            return OnPreEnter != null && OnPreEnter(owner);
        }

        // PORTED_RVA: 0x6076134
        public bool CallEnter(ILocationObject owner)
        {
            return OnEnter != null && OnEnter(owner);
        }

        // PORTED_RVA: 0x607670c
        public bool CallOnStay(ILocationObject owner)
        {
            return OnStay != null && OnStay(owner);
        }

        // PORTED_RVA: 0x60761a0
        public bool CallExit(ILocationObject owner)
        {
            return OnExit != null && OnExit(owner);
        }

        // PORTED_RVA: 0x607672c
        public bool CallUse(ILocationObject owner)
        {
            return OnUse != null && OnUse(owner);
        }

        // PORTED_RVA: 0x607674c
        public bool CallAttack(ILocationObject owner)
        {
            return OnAttack != null && OnAttack(owner);
        }

        // PORTED_RVA: 0x607676c
        public void CallDataChanged()
        {
            DataChanged?.Invoke();
        }

        // PORTED_RVA: 0x66df964
        public T GetProperty<T>(string key)
        {
            return (T)_properties[key];
        }

        // PORTED_RVA: 0x66dfd6c
        public bool TryGetProperty<T>(string key, out T property)
        {
            if (_properties.TryGetValue(key, out IProperty value))
            {
                property = (T)value;
                return true;
            }

            property = default;
            return false;
        }

        // PORTED_RVA: 0x6076788
        public void Clear()
        {
            _hysteresisObjects.Clear();
        }

        // PORTED_RVA: 0x60760bc
        private bool CheckLeavePosition(Vector3 position, bool isLocationCharacter, int count = 1)
        {
            float border = _locationDescription.LeaveBorder * count;
            if (isLocationCharacter)
            {
                border *= 3f;
            }

            return position.x >= _locationDescription.MaxBorderX + border
                || position.x <= _locationDescription.MinBorderX - border
                || position.z >= _locationDescription.MaxBorderZ + border
                || position.z <= _locationDescription.MinBorderZ - border;
        }

        // PORTED_RVA: 0x6076154
        private bool CheckBorderPosition(Vector3 position)
        {
            return position.x >= _locationDescription.MaxBorderX
                || position.x <= _locationDescription.MinBorderX
                || position.z >= _locationDescription.MaxBorderZ
                || position.z <= _locationDescription.MinBorderZ;
        }

        // PORTED_RVA: 0x60764d8
        private bool CheckLeaveBoundsPosition(Bounds bounds, int count = 1)
        {
            float border = _locationDescription.LeaveBorder * count + 0.27f;
            return bounds.max.x + 0.1f >= _locationDescription.MaxBorderX + border
                || bounds.min.x - 0.1f <= _locationDescription.MinBorderX - border
                || bounds.max.z + 0.1f >= _locationDescription.MaxBorderZ + border
                || bounds.min.z - 0.1f <= _locationDescription.MinBorderZ - border;
        }

        // PORTED_RVA: 0x607658c
        private bool CheckBorderBoundsPosition(Bounds bounds)
        {
            return bounds.max.x + 0.1f >= _locationDescription.MaxBorderX
                || bounds.min.x - 0.1f <= _locationDescription.MinBorderX
                || bounds.max.z + 0.1f >= _locationDescription.MaxBorderZ
                || bounds.min.z - 0.1f <= _locationDescription.MinBorderZ;
        }

        // PORTED_RVA: 0x60767e8
        public void SetUId(string uid)
        {
            UId = uid;
        }
    }
}
