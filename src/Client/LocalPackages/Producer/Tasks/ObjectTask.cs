// PORTED_CLASS: LocalPackages.Producer.Tasks.ObjectTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Models.DataItems;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Client.Models.References;
using Extensions;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    public sealed class ObjectTask : ProducerTask<ObjectTaskDescription>
    {
        private const string DescriptionIdKey = "description_id";

        private LocationModel _location;
        private LocationObjectModel _model;
        private SpawnedEntity _spawn;
        private string _objectId;
        private DataItem<sbyte> _state;
        private ObjectHealthComponentDescription _health;
        private bool _healthActive;
        private ProducerInteractionOverrides _interactionOverrides;
        private ObjectActionEntry _activeAction;
        private Action _activeActionCallback;

        // PORTED_RVA: 0x479d9b8
        // PORTED_RVA: 0x479da68
        internal event Action<string> ActionUsed;

        // PORTED_RVA: 0x479db18
        // PORTED_RVA: 0x479dbc8
        internal event Action<string> StateEntered;

        // PORTED_RVA: 0x479dcd8
        internal bool IsSpawned => TaskState == ProducerTaskState.Running && _model != null;

        // PORTED_RVA: 0x479dcfc
        internal string ObjectId => _objectId;

        // PORTED_RVA: 0x479dd04
        internal LocationObjectModel Model => _model;

        // PORTED_RVA: 0x479dd0c
        internal string CurrentState
        {
            get
            {
                if (_state == null)
                {
                    return null;
                }

                int index = _state.GetValue();
                if (index >= 0 && index < Description.States.Count)
                {
                    return Description.States[index];
                }

                return null;
            }
        }

        // PORTED_RVA: 0x479dc78
        public ObjectTask(ObjectTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x479d5d4
        internal static ObjectTask Find(IReadOnlyList<ProducerTask> tasks, string objectId)
        {
            if (tasks == null || string.IsNullOrEmpty(objectId))
            {
                return null;
            }

            foreach (ProducerTask task in tasks)
            {
                if (task is ObjectTask objectTask
                    && objectTask.TaskState == ProducerTaskState.Running
                    && objectTask._location != null
                    && objectTask._objectId == objectId)
                {
                    return objectTask;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x479dd94
        protected override void OnStart()
        {
            _location = Context.Location;
            References references = Context.EntityContext?.References;
            if (references == null || _location == null)
            {
                Complete(ObjectTaskDescription.OutFlowPort);
                return;
            }

            RemoveObject();
            string producerId = RuntimeProducer?.Id;
            _objectId = ProducerObjectDescriptions.Register(references, producerId, Description);
            Outputs.Set(Description.Id, ObjectTaskDescription.ObjectIdOutputPort, _objectId);
            if (!string.IsNullOrEmpty(Description.BlackboardKey))
            {
                Context.Set(Description.BlackboardKey, _objectId);
            }

            if (!TrySpawn())
            {
                Complete(ObjectTaskDescription.OutFlowPort);
                return;
            }

            _interactionOverrides = Context.EntityContext?.ProducerManager?.InteractionOverrides;
            _health = _model.Description.Components.TryGetValue(ObjectTaskDescription.HealthComponentKey, out IObjectComponentDescription healthComp)
                ? healthComp as ObjectHealthComponentDescription
                : null;
            LocationSbyteObjectComponentDescription stateDesc =
                (LocationSbyteObjectComponentDescription)_model.Description.Components[Description.StateKey];
            _state = stateDesc.GetLocationResource(_location, _model);
            EnterState(0);
            Activate(ObjectTaskDescription.OutFlowPort);
        }

        // PORTED_RVA: 0x479fb1c
        protected override void OnUpdate()
        {
            if (!IsAlive())
            {
                RemoveInteractionOverride();
                _model = null;
                Complete(ObjectTaskDescription.OutFlowPort);
                return;
            }

            CheckHealth();
        }

        // PORTED_RVA: 0x479fd30
        protected override bool CanComplete() => false;

        // PORTED_RVA: 0x479fd38
        protected override void OnStop()
        {
            RemoveInteractionOverride();
            if (Description.CleanupOnEnd)
            {
                RemoveObject();
            }
        }

        // PORTED_RVA: 0x479fdac
        protected override void OnReset()
        {
            RemoveInteractionOverride();
            _location = null;
            _model = null;
            _objectId = null;
            _state = null;
            _health = null;
            _healthActive = false;
            _interactionOverrides = null;
        }

        // PORTED_RVA: 0x479d8ec
        internal void SetState(string state)
        {
            if (TaskState != ProducerTaskState.Running || _model == null)
            {
                return;
            }

            int index = Description.States.IndexOf(state);
            if (index >= 0 && index != _state.GetValue())
            {
                EnterState(index);
            }
        }

        // PORTED_RVA: 0x479fa38
        private void EnterState(int index)
        {
            _state.SetValue((sbyte)index);
            string state = Description.States[index];
            ApplyHealth(state);
            RefreshInteractionOverride();
            StateEntered?.Invoke(state);
        }

        // PORTED_RVA: 0x479f3e4
        private bool TrySpawn()
        {
            if (!TryPlace(out Vector3 position, out float rotation))
            {
                return false;
            }

            Dictionary<string, object> initNode = new Dictionary<string, object>
            {
                { "position", new List<float> { position.x, position.y, position.z } },
                { "rotation", new List<float> { 0f, rotation, 0f } }
            };

            LocationObjectModel model = _location.LocationObjects.CreateItem(null, _objectId, initNode);
            if (model == null)
            {
                return false;
            }

            if (model.TryGetProperty("position", out Assets.Core.Models.Property.Vector3Property posProp))
            {
                posProp.Value = position;
            }

            if (model.TryGetProperty("rotation", out Assets.Core.Models.Property.Vector3Property rotProp))
            {
                rotProp.Value = new Vector3(0f, rotation, 0f);
            }

            _location.LocationObjects.AddItem(model, string.Empty, initNode);
            model.SetSerializable(false);
            if (!_location.LocationObjects.TryGetIndex(model, out string uid))
            {
                return false;
            }

            _model = model;
            _spawn = new SpawnedEntity
            {
                NodeId = Description.Id,
                CleanupOnLeave = true,
                CleanupOnEnd = Description.CleanupOnEnd,
                LocationId = _location.Description?.Id,
                Uid = uid,
                Location = _location,
                Data = new Dictionary<string, object> { { DescriptionIdKey, _objectId } }
            };
            TrackSpawn(_spawn);
            return true;
        }

        // PORTED_RVA: 0x47a00c4
        private bool TryPlace(out Vector3 position, out float rotation)
        {
            position = Description.Position;
            rotation = Description.Rotation;
            if (string.IsNullOrEmpty(Description.PoiId))
            {
                return true;
            }

            if (!_location.ActiveMajorMinorPointsOfInterests.TryGetValue(Description.PoiId, out MajorMinorPointOfInterestModel poi))
            {
                return false;
            }

            position = poi.AdjustPosition(Description.Position);
            rotation = poi.AdjustRotation(Description.Rotation);
            return true;
        }

        // PORTED_RVA: 0x479fe20
        private void ApplyHealth(string state)
        {
            if (_health == null)
            {
                return;
            }

            bool active = Description.HealthStates.Contains(state);
            if (_healthActive != active)
            {
                _healthActive = active;
                int value = active ? _health.Amount : 0;
                _health.GetLocationResource(_location, _model).SetValue(value);
            }
        }

        // PORTED_RVA: 0x479fc24
        private void CheckHealth()
        {
            if (!_healthActive)
            {
                return;
            }

            if (_health.GetAmount(_location, _model) > 0)
            {
                return;
            }

            _healthActive = false;
            if (!string.IsNullOrEmpty(Description.DepletedState))
            {
                SetState(Description.DepletedState);
            }

            if (TaskState == ProducerTaskState.Running)
            {
                Activate(ObjectTaskDescription.DepletedFlowPort);
            }
        }

        // PORTED_RVA: 0x479ff0c
        private void RefreshInteractionOverride()
        {
            ObjectActionEntry available = FindAvailableAction(CurrentState);
            if (available == _activeAction)
            {
                return;
            }

            RemoveInteractionOverride();
            if (available == null || _interactionOverrides == null)
            {
                return;
            }

            Action callback = null;
            callback = () => OnInteractionUsed(available, callback);
            _activeAction = available;
            _activeActionCallback = callback;
            _interactionOverrides.Add(
                _model,
                ProducerObjectDescriptions.ActionDescriptionId(_objectId, available),
                callback);
        }

        // PORTED_RVA: 0x47a0244
        private ObjectActionEntry FindAvailableAction(string state)
        {
            foreach (ObjectActionEntry action in Description.Actions)
            {
                if (action.AvailableIn.Count == 0 || action.AvailableIn.Contains(state))
                {
                    return action;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x47a047c
        private void OnInteractionUsed(ObjectActionEntry action, Action used)
        {
            if (_activeActionCallback != used || TaskState != ProducerTaskState.Running || _model == null)
            {
                return;
            }

            RemoveInteractionOverride();
            if (!string.IsNullOrEmpty(action.ThenState))
            {
                SetState(action.ThenState);
            }

            if (TaskState == ProducerTaskState.Running && _model != null)
            {
                RefreshInteractionOverride();
            }

            ActionUsed?.Invoke(action.Id);
            if (TaskState == ProducerTaskState.Running)
            {
                Activate(ObjectTaskDescription.UseFlowPort(action.Id));
            }
        }

        // PORTED_RVA: 0x479fbd8
        private void RemoveInteractionOverride()
        {
            if (_activeActionCallback != null && _model != null && _interactionOverrides != null)
            {
                _interactionOverrides.Remove(_model, _activeActionCallback);
            }

            _activeAction = null;
            _activeActionCallback = null;
        }

        // PORTED_RVA: 0x479fb60
        private bool IsAlive()
        {
            return _model != null && _location.LocationObjects.TryGetIndex(_model, out _);
        }

        // PORTED_RVA: 0x479e494
        private void RemoveObject()
        {
            if (_spawn == null)
            {
                return;
            }

            CleanupSpawn(_spawn);
            Context.EntityTracker.Untrack(_spawn);
            _spawn = null;
            _model = null;
        }

        // PORTED_RVA: 0x47a0598
        internal override bool IsSpawnAlive(SpawnedEntity spawn)
        {
            return FindSpawned(spawn) != null;
        }

        // PORTED_RVA: 0x47a0718
        internal override void CleanupSpawn(SpawnedEntity spawn)
        {
            LocationObjectModel found = FindSpawned(spawn);
            if (found != null)
            {
                spawn.Location.LocationObjects.RemoveItem(spawn.Uid);
            }
        }

        // PORTED_RVA: 0x47a05b4
        private static LocationObjectModel FindSpawned(SpawnedEntity spawn)
        {
            if (spawn == null || spawn.Location == null || string.IsNullOrEmpty(spawn.Uid))
            {
                return null;
            }

            LocationObjectModel item = spawn.Location.LocationObjects.GetItem(spawn.Uid);
            if (item == null)
            {
                return null;
            }

            if (spawn.Data != null
                && spawn.Data.TryGetValue(DescriptionIdKey, out object rawDescId)
                && item.Description.Id == (string)rawDescId)
            {
                return item;
            }

            return null;
        }

        // PORTED_RVA: 0x47a0790
        public override string GetRuntimeDisplayValue()
        {
            if (TaskState != ProducerTaskState.Running || _model == null)
            {
                return null;
            }

            string state = CurrentState;
            if (_healthActive)
            {
                return string.Format("{0}, HP {1}", state, _health.GetAmount(_location, _model));
            }

            return state;
        }
    }
}
