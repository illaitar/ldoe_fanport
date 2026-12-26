// PORTED_CLASS: Assets.Core.Models.Companions.CompanionCampInteractTask
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Extensions;
using LocalPackages.Producer.Runtime;
using LocalPackages.Producer.Tasks;
using UnityEngine;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionCampInteractTask : ProducerTask<CompanionCampInteractTaskDescription>
    {
        private enum Phase
        {
            Waiting = 0,
            Walking = 1,
            Acting = 2
        }

        private readonly CompanionCampFurniture _furniture = new CompanionCampFurniture();
        private readonly CompanionCampSpot _spot = new CompanionCampSpot();
        private CharacterModel _character;
        private CompanionCampPickTask _pick;
        private CompanionCampActivityDescription _activity;
        private ILocationAction _movement;
        private Phase _phase;
        private string _activityId;
        private int _pointIndex;
        private float _phaseUntil;
        private float _remaining;
        private float _slice;
        private bool _ownsBody;

        // PORTED_RVA: 0x44fd618
        public override bool NeedsTick => true;

        // PORTED_RVA: 0x44fd628
        private float Now => Context.Clock?.Now ?? 0f;

        // PORTED_RVA: 0x44fd750
        private string ActivityId => Context.Get<string>(CompanionBlackboard.CampActivityKey);

        // PORTED_RVA: 0x44fd828
        private bool MultiplePoints => _activity.PointCount > 1;

        // PORTED_RVA: 0x44fd548
        public CompanionCampInteractTask(CompanionCampInteractTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x44fd620
        protected override bool CanComplete() => false;

        // PORTED_RVA: 0x44fd848
        protected override void OnStart()
        {
            string trackingKey = Description.TrackingKey.Read(Values);
            _character = ProducerAvatars.Resolve(Context, trackingKey, Description.Id, "CampInteract");
            _pick = CompanionCampPickTask.Find(RuntimeProducer);
            if (!ProducerAvatars.IsAlive(_character) || !IsFurnitureActivity(ActivityId, out CompanionCampActivityDescription activity) || !TryBegin(activity))
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x44fdcf8
        protected override void OnUpdate()
        {
            if (!ProducerAvatars.IsAlive(_character))
            {
                Complete();
                return;
            }
            if (ActivityId != _activityId)
            {
                Switch();
                return;
            }
            if (_phase == Phase.Waiting)
            {
                return;
            }
            if (!_spot.IsUnchanged(Context.Location, _activity))
            {
                Complete();
                return;
            }
            if (_phase == Phase.Walking)
            {
                Walk();
                return;
            }
            if (Now < _phaseUntil)
            {
                return;
            }
            _remaining -= _slice;
            if (MultiplePoints && _remaining > 0f)
            {
                _character.CallAnimation("ActionStop", 0, null, -1);
                _pointIndex = (_pointIndex + 1) % _spot.Points.Count;
                BeginWalk();
                return;
            }
            Complete();
        }

        // PORTED_RVA: 0x44fd9a4
        private bool IsFurnitureActivity(string id, out CompanionCampActivityDescription activity)
        {
            activity = null;
            return _pick != null && _pick.Description.TryGetActivity(id, out activity) && activity.NeedsTarget;
        }

        // PORTED_RVA: 0x44fdee4
        private void Switch()
        {
            if (IsFurnitureActivity(ActivityId, out CompanionCampActivityDescription activity))
            {
                if (!TryBegin(activity))
                {
                    Complete();
                }
            }
            else
            {
                Release();
                _activityId = ActivityId;
            }
        }

        // PORTED_RVA: 0x44fda48
        private bool TryBegin(CompanionCampActivityDescription activity)
        {
            Release();
            _activityId = activity.Id;
            Vector3 campCenter = Context.Get(CompanionBlackboard.CampCenterKey, Vector3.zero);
            if (!_pick.TryTakeSpot(activity.Id, _spot)
                && !_furniture.TryFind(Context.Location, _character, activity, campCenter, _pick.Radius, _spot))
            {
                return false;
            }

            _activity = activity;
            _ownsBody = true;
            ProducerAvatars.CancelActions(_character, Context);
            _character.ClearUseTarget();
            _pointIndex = 0;
            _remaining = Mathf.Max(0.1f, activity.RollDuration());
            BeginWalk();
            return true;
        }

        // PORTED_RVA: 0x44fe18c
        private void BeginWalk()
        {
            _phase = Phase.Walking;
            _movement = null;
            _phaseUntil = Now + Mathf.Max(1f, Description.WalkTimeout.Read(Values));
        }

        // PORTED_RVA: 0x44fdf58
        private void Walk()
        {
            if (Now >= _phaseUntil)
            {
                Complete();
                return;
            }

            (Vector3 target, Vector3 look) = _spot.Points[_pointIndex];
            if (ProducerFurnitureSpots.Flat(_character.Position - target).sqrMagnitude <= CompanionCampFurniture.ReachedRadius * CompanionCampFurniture.ReachedRadius)
            {
                Act(look);
                return;
            }

            if (!ProducerAvatars.IsRunning(_movement) && ProducerAvatars.BlockedReason(_character) == null)
            {
                _movement = ProducerAvatarMovement.MoveTo(_character, Context, target, Description.SpeedModifier.Read(Values));
                if (_movement == null)
                {
                    Complete();
                }
            }
        }

        // PORTED_RVA: 0x44fe420
        private void Act(Vector3 look)
        {
            ProducerAvatars.CancelActions(_character, Context);
            _movement = null;

            Vector3 dir = ProducerFurnitureSpots.Flat(look - _character.Position);
            if (dir.sqrMagnitude > ProducerAvatarMovement.DirectionEpsilon)
            {
                _character.SetRotation(dir.normalized.RotationVector(), true);
            }

            _character.CallAnimation(_activity.Animation, _activity.AnimationIndex, null, -1);
            Context.Set(CompanionBlackboard.CampPoseKey, _activity.Id);
            Context.Set(CompanionBlackboard.CampSeatedKey, _activity.Seated);

            _slice = _remaining;
            if (MultiplePoints)
            {
                _slice = Mathf.Min(_slice, Mathf.Max(0.1f, _activity.PointDuration));
            }
            _phase = Phase.Acting;
            _phaseUntil = Now + _slice;
        }

        // PORTED_RVA: 0x44fe264
        private void Release()
        {
            if (_ownsBody)
            {
                ProducerAvatars.CancelActions(_character, Context);
            }
            _ownsBody = false;
            _movement = null;
            _activity = null;
            _phase = Phase.Waiting;
            _spot.Clear();
        }

        // PORTED_RVA: 0x44fe798
        protected override void OnStop()
        {
            Release();
        }

        // PORTED_RVA: 0x44fe79c
        protected override void OnComplete()
        {
            Release();
        }

        // PORTED_RVA: 0x44fe7a0
        protected override void OnReset()
        {
            Release();
            _character = null;
            _pick = null;
            _activityId = null;
        }

        // PORTED_RVA: 0x44fe7e0
        public override string GetRuntimeDisplayValue()
        {
            if (TaskState != ProducerTaskState.Running)
            {
                return null;
            }
            if (_phase == Phase.Acting)
            {
                return string.Format("Взаимодействует: {0:F1} с", Mathf.Max(0f, _phaseUntil - Now));
            }
            if (_phase == Phase.Walking)
            {
                return string.Format("Идёт к мебели: точка {0}/{1}", _pointIndex + 1, _spot.Points.Count);
            }
            return "Ждёт, пока граф уведёт к другому занятию";
        }
    }
}
