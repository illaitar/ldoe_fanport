// PORTED_CLASS: LocalPackages.Producer.Tasks.AvatarFleeTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Location;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Client.Models.Location;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    public class AvatarFleeTask : ProducerTask<AvatarFleeTaskDescription>
    {
        private const float FallbackDistance = 3f;
        private const float EdgeMargin = 3f;
        private const int FanAttempts = 7;
        private const string MovePathActionId = "move_path";
        private CharacterModel _character;
        private ILocationAction _action;
        private float _duration;
        private float _startedAt;
        private string _state;
        private ProducerMovementRetry _retry;

        // PORTED_RVA: 0x462e6dc
        public override bool NeedsTick => true;

        // PORTED_RVA: 0x462e9e0
        private float Elapsed => (Context.Clock?.Now ?? 0f) - _startedAt;

        // PORTED_RVA: 0x462e67c
        public AvatarFleeTask(AvatarFleeTaskDescription description, IProducerContext context) : base(description, context)
        {
        }

        // PORTED_RVA: 0x462e6e4
        protected override void OnStart()
        {
            string trackingKey = Description.TrackingKey.Read(Values);
            _character = ProducerAvatars.Resolve(Context, trackingKey, Description.Id, "AvatarFlee");
            _duration = Description.Duration.Read(Values);
            _startedAt = Context.Clock?.Now ?? 0f;
            _action = null;
            _state = null;
            _retry.Reset();

            if (_character == null)
            {
                Complete();
                return;
            }

            _character.ClearTarget();
            ProducerAvatars.CancelActions(_character, Context);
        }

        // PORTED_RVA: 0x462e990
        protected override bool CanComplete()
        {
            if (!ProducerAvatars.IsAlive(_character))
            {
                return true;
            }

            if (_duration <= 0f)
            {
                return false;
            }

            return Elapsed >= _duration;
        }

        // PORTED_RVA: 0x462eb0c
        protected override void OnUpdate()
        {
            if (!ProducerAvatars.IsRunning(_action))
            {
                _action = null;
                RunAway();
            }
        }

        // PORTED_RVA: 0x462ebb4
        private void RunAway()
        {
            string blockedReason = ProducerAvatars.BlockedReason(_character);
            if (blockedReason != null)
            {
                _state = blockedReason;
                return;
            }

            if (!_retry.TryStart(Context, _character.Position))
            {
                return;
            }

            LocationModel location = Context.Location;
            var references = Context.EntityContext?.References;
            if (location == null || references == null)
            {
                return;
            }

            if (!references.Locations.TryGetValue(location.Id, out LocationDescription locationDescription))
            {
                return;
            }

            Vector3 source = _character.Position;
            Vector3 away = AwayDirection(source);

            for (int i = 0; i < FanAttempts; i++)
            {
                Vector3 dir = ProducerAvatarMovement.Fan(away, i);
                Vector3 target = EdgePoint(source, dir, locationDescription);
                if (ProducerAvatarMovement.TryBuildPath(_character, source, target, FallbackDistance, out Vector3[] corners))
                {
                    _character.GetProperty<IPrimitiveProperty<Vector3[]>>("path").Value = corners;
                    var actionDesc = references.LocationActions.Get<MovePathLocationActionDescription>(MovePathActionId);
                    var battleContext = ProducerAvatars.BattleContextOf(Context);
                    float speedModifier = Description.SpeedModifier.Read(Values);
                    var action = new AIMovePathLocationAction(actionDesc, battleContext, _character, null, speedModifier, false, false, null);
                    location.Actions.AddAction(action);
                    _action = action;
                    _state = null;
                    _retry.Reset();
                    return;
                }
            }

            _state = "Нет пути";
        }

        // PORTED_RVA: 0x462f0fc
        protected override void OnStop()
        {
            ReleaseCharacter();
        }

        // PORTED_RVA: 0x462f100
        private void ReleaseCharacter()
        {
            if (_character != null)
            {
                ProducerAvatars.CancelActions(_character, Context);
            }

            _character = null;
            _action = null;
            _state = null;
            _retry.Reset();
        }

        // PORTED_RVA: 0x462f168
        protected override void OnComplete()
        {
            ReleaseCharacter();
        }

        // PORTED_RVA: 0x462f16c
        protected override void OnReset()
        {
            ReleaseCharacter();
        }

        // PORTED_RVA: 0x462f170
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

            if (_duration > 0f)
            {
                float elapsed = Math.Min(Elapsed, _duration);
                return FormattableString.Invariant($"Убегает: {elapsed:F1} с / {_duration:F1} с");
            }

            return "Убегает";
        }

        // PORTED_RVA: 0x462f2fc
        private Vector3 AwayDirection(Vector3 source)
        {
            CharacterModel playerAvatar = Context.EntityContext?.Player?.Character;
            Vector3 away = playerAvatar != null ? source - playerAvatar.Position : Vector3.zero;
            away.y = 0f;

            if (away.sqrMagnitude < ProducerAvatarMovement.DirectionEpsilon)
            {
                away = new Vector3(UnityEngine.Random.value - 0.5f, 0f, UnityEngine.Random.value - 0.5f);
            }

            if (away.sqrMagnitude < ProducerAvatarMovement.DirectionEpsilon)
            {
                away = Vector3.forward;
            }

            return away.normalized;
        }

        // PORTED_RVA: 0x462f5d4
        private static Vector3 EdgePoint(Vector3 source, Vector3 direction, ILocationBorders locationDescription)
        {
            float minX = locationDescription.MinBorderX + EdgeMargin;
            float maxX = locationDescription.MaxBorderX - EdgeMargin;
            float minZ = locationDescription.MinBorderZ + EdgeMargin;
            float maxZ = locationDescription.MaxBorderZ - EdgeMargin;

            float distance = ProducerAvatarMovement.ClipAxis(float.MaxValue, source.x, direction.x, minX, maxX);
            distance = ProducerAvatarMovement.ClipAxis(distance, source.z, direction.z, minZ, maxZ);

            if (distance <= FallbackDistance || distance >= float.MaxValue)
            {
                distance = FallbackDistance;
            }

            float x = Mathf.Clamp(source.x + direction.x * distance, minX, maxX);
            float z = Mathf.Clamp(source.z + direction.z * distance, minZ, maxZ);
            return new Vector3(x, 0f, z);
        }
    }
}
