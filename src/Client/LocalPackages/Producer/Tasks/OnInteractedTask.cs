// PORTED_CLASS: LocalPackages.Producer.Tasks.OnInteractedTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    public sealed class OnInteractedTask : ProducerEntityEventTask<OnInteractedTaskDescription>
    {
        private readonly Dictionary<LocationObjectModel, Action> _overriddenTargets = new Dictionary<LocationObjectModel, Action>();
        private readonly List<ProducerEntityEvent> _present = new List<ProducerEntityEvent>();
        private ProducerInteractionOverrides _interactionOverrides;
        private string _actionId;
        private bool _watchesOwner;
        private CharacterModel _owner;

        // PORTED_RVA: 0x47a4ac4
        public override bool NeedsTick => Description.TrackingKey.FallbackValue == "owner";

        // PORTED_RVA: 0x47a3d78
        public OnInteractedTask(OnInteractedTaskDescription description, IProducerContext context)
            : base(description, context, ProducerEntityEventKind.Spawned, ProducerEntityEventKind.Killed, ProducerEntityEventKind.Despawned)
        {
        }

        // PORTED_RVA: 0x47a3ed4
        protected override bool Subscribe()
        {
            _actionId = RegisterAction();
            if (string.IsNullOrEmpty(_actionId))
            {
                return false;
            }

            _interactionOverrides = Context.EntityContext?.ProducerManager?.InteractionOverrides;
            if (_interactionOverrides == null)
            {
                return false;
            }

            if (!base.Subscribe())
            {
                return false;
            }

            _present.Clear();
            Events.CollectWatched(_present);
            for (int i = 0; i < _present.Count; i++)
            {
                TryRegisterOverride(_present[i]);
            }

            _present.Clear();
            _watchesOwner = Description.TrackingKey.Read(Values) == "owner";
            SyncOwner();
            return true;
        }

        // PORTED_RVA: 0x47a4b58
        protected override void OnUpdate()
        {
            SyncOwner();
        }

        // PORTED_RVA: 0x47a4848
        private void SyncOwner()
        {
            if (!_watchesOwner)
            {
                return;
            }

            string ownerUid = ProducerOwnerBinding.ResolveOwnerUid(Context);
            CharacterModel owner = null;
            if (!string.IsNullOrEmpty(ownerUid))
            {
                LocationModel location = Context.Location;
                if (location != null)
                {
                    owner = location.Characters.GetItem(ownerUid);
                    if (owner != null && (owner.IsDead || owner.IsDisposed))
                    {
                        owner = null;
                    }
                }
            }

            if (owner == _owner)
            {
                return;
            }

            Remove(_owner);
            _owner = owner;
            if (_owner == null)
            {
                return;
            }

            var spawn = new SpawnedEntity
            {
                Uid = ownerUid,
                Location = Context.Location
            };
            var evt = new ProducerEntityEvent(ProducerEntityEventKind.Spawned, spawn, _owner, _owner.AvatarDescription?.Id, 0);
            TryRegisterOverride(evt);
        }

        // PORTED_RVA: 0x47a42c0
        private string RegisterAction()
        {
            var references = Context.EntityContext?.References;
            if (references != null)
            {
                ProducerObjectDescriptions.RegisterInteraction(references);
            }

            if (Description.Mode == ObjectActionMode.Instant)
            {
                return "producer_interaction_instant";
            }

            if (references == null)
            {
                return null;
            }

            string graphId = RuntimeProducer?.Description?.Id;
            string id = "producer_interaction." + graphId + "." + Description.Id;
            ProducerObjectDescriptions.RegisterHoldAction(references, id, Description.Duration, Description.AnimationId, Description.Sound);
            return id;
        }

        // PORTED_RVA: 0x47a5920
        protected override void Unsubscribe()
        {
            RemoveOverrides();
            _watchesOwner = false;
            _owner = null;
            base.Unsubscribe();
        }

        // PORTED_RVA: 0x47a5b08
        protected override void OnReset()
        {
            base.OnReset();
            _interactionOverrides = null;
            _actionId = null;
        }

        // PORTED_RVA: 0x47a5b70
        protected override void OnEntityEvent(ProducerEntityEvent entityEvent)
        {
            if (entityEvent.Kind == ProducerEntityEventKind.Spawned)
            {
                TryRegisterOverride(entityEvent);
            }
            else
            {
                Remove(entityEvent.Model);
            }
        }

        // PORTED_RVA: 0x47a45ec
        private void TryRegisterOverride(ProducerEntityEvent entityEvent)
        {
            LocationObjectModel target = entityEvent.Model;
            if (target == null)
            {
                return;
            }

            if (target is CharacterModel character && character.IsDead)
            {
                return;
            }

            if (_overriddenTargets.ContainsKey(target))
            {
                return;
            }

            if (_interactionOverrides.TryGet(target, out _))
            {
                return;
            }

            if (!Matches(entityEvent))
            {
                return;
            }

            Action used = null;
            // PORTED_RVA: 0x47a6060
            used = () => OnUsed(target, used, entityEvent);
            _overriddenTargets[target] = used;
            _interactionOverrides.Add(target, _actionId, used, Description.UseIcon);
        }

        // PORTED_RVA: 0x47a5bb4
        private void OnUsed(LocationObjectModel target, Action used, ProducerEntityEvent entityEvent)
        {
            if (TaskState != ProducerTaskState.Running)
            {
                return;
            }

            if (!_overriddenTargets.TryGetValue(target, out Action current) || current != used)
            {
                return;
            }

            Remove(target);
            if (Description.FacePlayer && target is CharacterModel character)
            {
                FacePlayer(character);
            }

            Report(entityEvent);
        }

        // PORTED_RVA: 0x47a5cec
        private void FacePlayer(CharacterModel character)
        {
            CharacterModel playerAvatar = Context.EntityContext?.Player?.Character;
            if (playerAvatar == null || playerAvatar.IsDead || playerAvatar.IsDisposed || character == null || character.IsDead || character.IsDisposed)
            {
                return;
            }

            Vector3 dir = playerAvatar.Position - character.Position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.0001f)
            {
                return;
            }

            character.SetRotation(dir.normalized.RotationVector());
        }

        // PORTED_RVA: 0x47a4b5c
        private void Remove(LocationObjectModel target)
        {
            if (target != null && _overriddenTargets.TryGetValue(target, out Action used))
            {
                _overriddenTargets.Remove(target);
                _interactionOverrides?.Remove(target, used);
            }
        }

        // PORTED_RVA: 0x47a5984
        private void RemoveOverrides()
        {
            if (_interactionOverrides != null)
            {
                foreach (KeyValuePair<LocationObjectModel, Action> pair in _overriddenTargets)
                {
                    _interactionOverrides.Remove(pair.Key, pair.Value);
                }
            }

            _overriddenTargets.Clear();
        }

        // PORTED_RVA: 0x47a5f80
        public override string GetRuntimeDisplayValue()
        {
            if (TaskState != ProducerTaskState.Running)
            {
                return null;
            }

            int count = _overriddenTargets.Count;
            return count < 1 ? "Ждёт подходящего спавна" : string.Format("Ждёт тапа на {0} целях", count);
        }
    }
}
