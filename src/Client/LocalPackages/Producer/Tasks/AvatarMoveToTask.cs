// PORTED_CLASS: LocalPackages.Producer.Tasks.AvatarMoveToTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    public class AvatarMoveToTask : ProducerTask<AvatarMoveToTaskDescription>
    {
        private CharacterModel _character;
        private ILocationAction _action;
        private Vector3 _destination;
        private Vector3? _scatter;
        private float _arriveRadius;
        private bool _hasDestination;
        private string _state;

        // PORTED_RVA: 0x4630ccc
        public override bool NeedsTick => true;

        // PORTED_RVA: 0x4630c6c
        public AvatarMoveToTask(AvatarMoveToTaskDescription description, IProducerContext context) : base(description, context)
        {
        }

        // PORTED_RVA: 0x4630cd4
        protected override void OnStart()
        {
            string trackingKey = Description.TrackingKey.Read(Values);
            _character = ProducerAvatars.Resolve(Context, trackingKey, Description.Id, "AvatarMoveTo");
            _action = null;
            _state = null;
            _destination = default;
            _scatter = null;
            _arriveRadius = Description.ArriveRadius.Read(Values);
            _hasDestination = false;

            if (_character == null)
            {
                Complete(AvatarMoveToTaskDescription.BlockedFlowPort);
                return;
            }

            if (Description.ClearTarget.Read(Values))
            {
                _character.ClearTarget();
                _character.ClearUseTarget();
            }

            ProducerAvatars.CancelActions(_character, Context);

            if (Description.TeleportBeforeMove.Read(Values))
            {
                if (Description.HasRootInputBinding("teleport_position") && !Description.TeleportPosition.HasResolvedValue(Values))
                {
                    Release();
                    Complete(AvatarMoveToTaskDescription.BlockedFlowPort);
                    return;
                }

                Vector3 teleportPosition = Description.TeleportPosition.Read(Values);
                _character.SetPosition(teleportPosition, true, true, true);
            }
        }

        // PORTED_RVA: 0x46310b4
        protected override bool CanComplete()
        {
            return false;
        }

        // PORTED_RVA: 0x46310bc
        protected override void OnUpdate()
        {
            if (!ProducerAvatars.IsAlive(_character) || !TryResolveDestination(out _destination))
            {
                Release();
                Complete(AvatarMoveToTaskDescription.BlockedFlowPort);
                return;
            }

            if (!_scatter.HasValue)
            {
                _scatter = PickScatter(_destination);
                if (!_scatter.HasValue)
                {
                    Release();
                    Complete(AvatarMoveToTaskDescription.BlockedFlowPort);
                    return;
                }
            }

            _hasDestination = true;
            _destination += _scatter.Value;

            if (Arrived())
            {
                Release();
                Complete(AvatarMoveToTaskDescription.ArrivedFlowPort);
                return;
            }

            if (ProducerAvatars.IsRunning(_action))
            {
                return;
            }

            _action = null;
            string blockedReason = ProducerAvatars.BlockedReason(_character);
            if (blockedReason != null)
            {
                _state = blockedReason;
                return;
            }

            float speedModifier = Description.SpeedModifier.Read(Values);
            _action = ProducerAvatarMovement.MoveTo(_character, Context, _destination, speedModifier);
            if (_action == null)
            {
                if (Description.TeleportIfBlocked.Read(Values))
                {
                    _character.SetPosition(_destination, true, true, true);
                    Release();
                    Complete(AvatarMoveToTaskDescription.ArrivedFlowPort);
                }
                else
                {
                    Release();
                    Complete(AvatarMoveToTaskDescription.BlockedFlowPort);
                }
            }
            else
            {
                _state = null;
            }
        }

        // PORTED_RVA: 0x4631958
        protected override void OnStop()
        {
            Release();
        }

        // PORTED_RVA: 0x463195c
        protected override void OnComplete()
        {
            Release();
        }

        // PORTED_RVA: 0x4631960
        protected override void OnReset()
        {
            Release();
        }

        // PORTED_RVA: 0x4631964
        public override string GetRuntimeDisplayValue()
        {
            if (TaskState != ProducerTaskState.Running)
            {
                return null;
            }

            if (_state != null)
            {
                return _state;
            }

            if (!_hasDestination)
            {
                return "Нет точки назначения";
            }

            Vector3 pos = _character.Position;
            float dx = pos.x - _destination.x;
            float dz = pos.z - _destination.z;
            float distance = (float)Math.Sqrt(dx * dx + dz * dz);
            return string.Format("Идёт: осталось {0:F0} м", distance);
        }

        // PORTED_RVA: 0x4631900
        private bool Arrived()
        {
            Vector3 pos = _character.Position;
            float dx = pos.x - _destination.x;
            float dz = pos.z - _destination.z;
            return dx * dx + dz * dz <= _arriveRadius * _arriveRadius;
        }

        // PORTED_RVA: 0x4631a9c
        private static Vector3 Flat(Vector3 point)
        {
            return new Vector3(point.x, 0f, point.z);
        }

        // PORTED_RVA: 0x4631754
        private Vector3? PickScatter(Vector3 destination)
        {
            float radius = Description.ScatterRadius.Read(Values);
            if (radius <= 0f)
            {
                return Vector3.zero;
            }

            if (!ProducerAvatarMovement.TryPickPointAround(_character, Context, destination, radius, out Vector3 point))
            {
                return null;
            }

            return Flat(point - destination);
        }

        // PORTED_RVA: 0x463145c
        private bool TryResolveDestination(out Vector3 destination)
        {
            destination = Vector3.zero;

            if (Description.Destination == AvatarDestination.Player)
            {
                CharacterModel playerAvatar = Context.EntityContext?.Player?.Character;
                if (!ProducerAvatars.IsAlive(playerAvatar))
                {
                    return false;
                }

                destination = playerAvatar.Position;
                return true;
            }

            if (Description.Destination == AvatarDestination.Position)
            {
                Vector3 pos = Values.Read("position", Description.Position);
                destination = ProducerAvatars.PoiPosition(Context, pos, Description.PoiId);
                return true;
            }

            Vector3? spawnPosition = _character.SpawnPosition;
            if (!spawnPosition.HasValue)
            {
                return false;
            }

            destination = spawnPosition.Value;
            return true;
        }

        // PORTED_RVA: 0x4631050
        private void Release()
        {
            if (_character != null)
            {
                ProducerAvatars.CancelActions(_character, Context);
            }

            _character = null;
            _action = null;
            _state = null;
            _hasDestination = false;
        }
    }
}
