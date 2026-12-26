// PORTED_CLASS: LocalPackages.Producer.Tasks.AvatarFollowTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.NPC.SupportModel;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    public class AvatarFollowTask : ProducerTask<AvatarFollowTaskDescription>
    {
        private const string NodeTypeName = "AvatarFollow";
        private CharacterModel _character;
        private ILocationAction _action;
        private string _state;
        private ProducerMovementRetry _approach;
        private bool _warnedMissingTrackingKey;

        // PORTED_RVA: 0x462f910
        public override bool NeedsTick => true;

        // PORTED_RVA: 0x462f8b0
        public AvatarFollowTask(AvatarFollowTaskDescription description, IProducerContext context) : base(description, context)
        {
        }

        // PORTED_RVA: 0x462f918
        protected override void OnStart()
        {
            _warnedMissingTrackingKey = false;
            _character = ResolveAvatar();
            _action = null;
            _state = null;
            if (_character != null)
            {
                Acquire();
            }
        }

        // PORTED_RVA: 0x462f9a0
        private CharacterModel ResolveAvatar()
        {
            string trackingKey = Description.TrackingKey.Read(Values);
            if (string.IsNullOrEmpty(trackingKey))
            {
                if (!_warnedMissingTrackingKey)
                {
                    _warnedMissingTrackingKey = true;
                }

                return null;
            }

            return ProducerAvatars.Resolve(Context, trackingKey, Description.Id, NodeTypeName);
        }

        // PORTED_RVA: 0x462fab0
        private void Acquire()
        {
            _action = null;
            ProducerAvatars.CancelActionsExceptStrike(_character, Context);
        }

        // PORTED_RVA: 0x462fadc
        protected override bool CanComplete()
        {
            return false;
        }

        // PORTED_RVA: 0x462fae4
        protected override void OnUpdate()
        {
            if (!ProducerAvatars.IsAlive(_character))
            {
                _character = ResolveAvatar();
                _action = null;
                if (_character == null)
                {
                    _state = "Ждёт: нет аватара";
                    return;
                }

                Acquire();
            }

            Follow();
        }

        // PORTED_RVA: 0x462fb94
        private void Follow()
        {
            CharacterModel playerAvatar = Context.EntityContext?.Player?.Character;
            if (!ProducerAvatars.IsAlive(playerAvatar) || playerAvatar == _character)
            {
                if (_action != null)
                {
                    StopMoving();
                }

                _state = "Ждёт: нет игрока";
                return;
            }

            Vector3 playerPos = playerAvatar.Position;
            Vector3 charPos = _character.Position;
            float dx = playerPos.x - charPos.x;
            float dz = playerPos.z - charPos.z;
            float distance = (float)Math.Sqrt(dx * dx + dz * dz);

            float followDistance = Description.FollowDistance.Read(Values);
            float teleportDistance = Description.TeleportDistance.Read(Values);

            if (teleportDistance <= 0f || distance <= teleportDistance)
            {
                if (ProducerAvatars.IsRunning(_action))
                {
                    if (distance > followDistance * 0.5f)
                    {
                        _state = "Идёт за игроком";
                        return;
                    }

                    StopMoving();
                }

                _action = null;
                if (distance <= followDistance)
                {
                    _approach.Reset();
                    _state = "Рядом с игроком";
                    return;
                }

                string blockedReason = ProducerAvatars.BlockedReason(_character);
                if (blockedReason != null)
                {
                    _state = blockedReason;
                    return;
                }

                _state = "Идёт за игроком";
                if (!_approach.TryStart(Context, _character.Position))
                {
                    return;
                }

                float speedModifier = Description.SpeedModifier.Read(Values);
                _action = ProducerAvatarMovement.Follow(_character, Context, playerAvatar, speedModifier, true);
                if (_action == null)
                {
                    _state = "Нет пути";
                }
            }
            else
            {
                StopMoving();
                Vector3 teleportPoint = GetTeleportPoint(playerAvatar, teleportDistance);
                _character.SetPosition(teleportPoint, true, true, true);
                _state = "Телепорт к игроку";
            }
        }

        // PORTED_RVA: 0x46300a4
        protected override void OnStop()
        {
            Release();
        }

        // PORTED_RVA: 0x46300a8
        private void Release()
        {
            if (_character != null)
            {
                ProducerAvatars.CancelActionsExceptStrike(_character, Context);
            }

            _character = null;
            _action = null;
            _state = null;
            _approach.Reset();
        }

        // PORTED_RVA: 0x46300ec
        protected override void OnComplete()
        {
            Release();
        }

        // PORTED_RVA: 0x46300f0
        protected override void OnReset()
        {
            Release();
            _warnedMissingTrackingKey = false;
        }

        // PORTED_RVA: 0x4630108
        public override string GetRuntimeDisplayValue()
        {
            return TaskState == ProducerTaskState.Running ? _state : null;
        }

        // PORTED_RVA: 0x4630124
        private void StopMoving()
        {
            if (_character != null)
            {
                ProducerAvatars.CancelActions(_character, Context);
            }

            ResetMovement();
        }

        // PORTED_RVA: 0x463014c
        private Vector3 GetTeleportPoint(CharacterModel player, float teleportDistance)
        {
            var location = Context.Location;
            float distance = Math.Max(0f, teleportDistance - 5f);
            return OffScreenNearPlayerPoint.GetPoint(location, player.Position, _character.Position, distance, _character.AvatarDescription.AreaMask);
        }

        // PORTED_RVA: 0x46302e4
        private void ResetMovement()
        {
            _action = null;
            _state = null;
            _approach.Reset();
        }
    }
}
