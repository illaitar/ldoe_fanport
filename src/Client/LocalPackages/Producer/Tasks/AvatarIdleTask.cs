// PORTED_CLASS: LocalPackages.Producer.Tasks.AvatarIdleTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    public class AvatarIdleTask : ProducerTask<AvatarIdleTaskDescription>
    {
        private const string NodeTypeName = "AvatarIdle";
        private CharacterModel _character;
        private ILocationAction _action;
        private Vector3 _anchor;
        private float _pauseUntil;
        private int _pointIndex;
        private string _state;
        private bool _warnedMissingTrackingKey;

        // PORTED_RVA: 0x4630378
        public override bool NeedsTick => true;

        // PORTED_RVA: 0x4630318
        public AvatarIdleTask(AvatarIdleTaskDescription description, IProducerContext context) : base(description, context)
        {
        }

        // PORTED_RVA: 0x4630380
        protected override void OnStart()
        {
            _warnedMissingTrackingKey = false;
            _character = ResolveAvatar();
            _action = null;
            _state = null;
            _pauseUntil = 0f;
            if (_character != null)
            {
                Acquire();
            }
        }

        // PORTED_RVA: 0x4630554
        protected override bool CanComplete()
        {
            return false;
        }

        // PORTED_RVA: 0x463055c
        protected override void OnUpdate()
        {
            if (!ProducerAvatars.IsAlive(_character))
            {
                _character = ResolveAvatar();
                if (_character == null)
                {
                    _action = null;
                    _state = "Ждёт: нет аватара";
                    return;
                }

                Acquire();
            }

            if (Description.Mode == AvatarIdleMode.Hold)
            {
                _state = "Стоит";
                return;
            }

            Walk();
        }

        // PORTED_RVA: 0x46309b0
        protected override void OnStop()
        {
            Release();
        }

        // PORTED_RVA: 0x4630a10
        protected override void OnComplete()
        {
            Release();
        }

        // PORTED_RVA: 0x4630a14
        protected override void OnReset()
        {
            Release();
            _pointIndex = 0;
            _warnedMissingTrackingKey = false;
        }

        // PORTED_RVA: 0x46303f4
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

        // PORTED_RVA: 0x4630a30
        public override string GetRuntimeDisplayValue()
        {
            return TaskState == ProducerTaskState.Running ? _state : null;
        }

        // PORTED_RVA: 0x463064c
        private void Walk()
        {
            if (ProducerAvatars.IsRunning(_action))
            {
                _state = "Идёт";
                return;
            }

            _action = null;
            float now = Context.Clock?.Now ?? 0f;
            if (now < _pauseUntil)
            {
                _state = "Пауза";
                return;
            }

            string blockedReason = ProducerAvatars.BlockedReason(_character);
            if (blockedReason != null)
            {
                _state = blockedReason;
                return;
            }

            if (!TryNextPoint(out Vector3 point))
            {
                _state = "Некуда идти";
                return;
            }

            float speedModifier = Description.SpeedModifier.Read(Values);
            _action = ProducerAvatarMovement.MoveTo(_character, Context, point, speedModifier);
            float pause = Description.Pause.Read(Values);
            _pauseUntil = now + pause;
            _state = _action != null ? "Идёт" : "Нет пути";
        }

        // PORTED_RVA: 0x4630a4c
        private bool TryNextPoint(out Vector3 point)
        {
            point = Vector3.zero;
            if (Description.Mode == AvatarIdleMode.Points)
            {
                if (Description.Points == null || Description.Points.Count == 0)
                {
                    return false;
                }

                if (_pointIndex >= Description.Points.Count)
                {
                    _pointIndex = 0;
                }

                point = Description.Points[_pointIndex];
                _pointIndex++;
                return true;
            }

            float wanderRadius = Description.WanderRadius.Read(Values);
            return ProducerAvatarMovement.TryPickPointAround(_character, Context, _anchor, wanderRadius, out point);
        }

        // PORTED_RVA: 0x4630504
        private void Acquire()
        {
            _action = null;
            _anchor = _character.Position;
            ProducerAvatars.CancelActions(_character, Context);
        }

        // PORTED_RVA: 0x46309b4
        private void Release()
        {
            if (_character != null)
            {
                ProducerAvatars.CancelActions(_character, Context);
            }

            _character = null;
            _action = null;
            _state = null;
        }
    }
}
