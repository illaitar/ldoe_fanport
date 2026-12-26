// PORTED_CLASS: LocalPackages.Producer.Tasks.AvatarAttackTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Client.Models.References;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    public class AvatarAttackTask : ProducerTask<AvatarAttackTaskDescription>
    {
        private const string NodeTypeName = "AvatarAttack";

        private CharacterModel _character;
        private ILocationAction _action;
        private ProducerBranchRun _strikeBranchRun;
        private bool _striking;
        private string _state;
        private float _standOffAngle;
        private ProducerMovementRetry _approach;
        private object _engaged;
        private bool _warnedMissingTrackingKey;

        // PORTED_RVA: 0x462aaac
        public override bool NeedsTick => true;

        // PORTED_RVA: 0x462aa4c
        public AvatarAttackTask(AvatarAttackTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x462aab4
        protected override void OnStart()
        {
            _warnedMissingTrackingKey = false;
            _character = ResolveAvatar();
            _action = null;
            _striking = false;
            _engaged = null;
            _state = null;
            _approach.Reset();
            _standOffAngle = ComputeStandOffAngle();
        }

        // PORTED_RVA: 0x462ab28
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

        // PORTED_RVA: 0x462ac38
        private float ComputeStandOffAngle()
        {
            string instanceKey = null;
            if (_character != null && Context.Location != null)
            {
                Context.Location.Characters.TryGetIndex(_character, out instanceKey);
            }

            return DeriveStandOffAngle(Description.Id, instanceKey);
        }

        // PORTED_RVA: 0x462aea0
        protected override bool CanComplete() => false;

        // PORTED_RVA: 0x462aea8
        protected override void OnUpdate()
        {
            if (Context.Location == null || !ProducerAvatars.IsAlive(_character))
            {
                ReleaseCharacter();
                _character = ResolveAvatar();
                if (_character == null)
                {
                    _state = "Ждёт: нет аватара";
                    return;
                }

                _standOffAngle = ComputeStandOffAngle();
            }

            if (_striking && !ProducerAvatars.IsRunning(_action) && !EndStrike())
            {
                return;
            }

            CharacterModel charTarget = ProducerAvatarPerception.TargetCharacter(Context, _character);
            if (ProducerAvatars.IsAlive(charTarget))
            {
                Engage(charTarget);
                return;
            }

            LocationObjectModel objTarget = ResolveObjectTarget();
            if (objTarget != null)
            {
                EngageObject(objTarget);
                return;
            }

            WaitForTarget();
        }

        // PORTED_RVA: 0x462b828
        private void WaitForTarget()
        {
            if (!Retarget(null))
            {
                return;
            }

            _state = "Ждёт: нет цели";
        }

        // PORTED_RVA: 0x462b890
        private bool Retarget(object target)
        {
            if (_engaged != target)
            {
                _engaged = target;
                if (_action != null)
                {
                    ProducerAvatars.CancelActionsExceptStrike(_character, Context);
                }

                _action = null;
                _approach.Reset();
                StopStrikeBranch();
                if (_striking)
                {
                    return EndStrike();
                }
            }

            return true;
        }

        // PORTED_RVA: 0x462b138
        private void Engage(CharacterModel target)
        {
            if (!Retarget(target))
            {
                return;
            }

            if (ProducerAvatars.IsRunning(_action))
            {
                return;
            }

            _action = null;
            string blocked = ProducerAvatars.BlockedReason(_character);
            if (blocked != null)
            {
                _state = blocked;
                return;
            }

            References references = Context.EntityContext?.References;
            if (references != null && InWeaponRange(references, target))
            {
                if (!BeginStrike())
                {
                    return;
                }

                _state = "Атакует";
                _approach.Reset();
                _action = Strike(references, target);
                _striking = _action != null;
                return;
            }

            _state = "Догоняет";
            if (!_approach.TryStart(Context, _character.Position))
            {
                return;
            }

            float standOff = Description.StandOff.Read(Values);
            _action = standOff <= 0f ? Chase(target) : ChaseOffset(target, standOff);
            if (_action == null)
            {
                _state = "Нет пути";
            }
        }

        // PORTED_RVA: 0x462b520
        private void EngageObject(LocationObjectModel target)
        {
            if (!Retarget(target))
            {
                return;
            }

            if (ProducerAvatars.IsRunning(_action))
            {
                return;
            }

            _action = null;
            string blocked = ProducerAvatars.BlockedReason(_character);
            if (blocked != null)
            {
                _state = blocked;
                return;
            }

            if (InObjectRange(_character.Position, target.Position, WeaponRange()))
            {
                if (!BeginStrike())
                {
                    return;
                }

                _state = "Ломает";
                _approach.Reset();
                _action = StrikeObject(target);
                _striking = _action != null;
                return;
            }

            _state = "Подходит";
            if (!_approach.TryStart(Context, _character.Position))
            {
                return;
            }

            float speed = Description.SpeedModifier.Read(Values);
            _action = ProducerAvatarMovement.MoveTo(_character, Context, target.Position, speed);
            if (_action == null)
            {
                _state = "Нет пути";
            }
        }

        // PORTED_RVA: 0x462c57c
        protected override void OnStop()
        {
            ReleaseCharacter();
        }

        // PORTED_RVA: 0x462c580
        protected override void OnComplete()
        {
            ReleaseCharacter();
        }

        // PORTED_RVA: 0x462c584
        protected override void OnReset()
        {
            ReleaseCharacter();
        }

        // PORTED_RVA: 0x462c588
        public override string GetRuntimeDisplayValue()
        {
            return TaskState == ProducerTaskState.Running ? _state : null;
        }

        // PORTED_RVA: 0x462b050
        private void ReleaseCharacter()
        {
            if (_character != null)
            {
                ProducerAvatars.CancelActionsExceptStrike(_character, Context);
            }

            _character = null;
            _action = null;
            _striking = false;
            _engaged = null;
            _state = null;
            _approach.Reset();
            StopStrikeBranch();
        }

        // PORTED_RVA: 0x462baec
        private bool BeginStrike()
        {
            return RunStrikeBranch(AvatarAttackTaskDescription.AttackBeginsFlowPort);
        }

        // PORTED_RVA: 0x462b0d4
        private bool EndStrike()
        {
            _striking = false;
            return RunStrikeBranch(AvatarAttackTaskDescription.AttackEndsFlowPort);
        }

        // PORTED_RVA: 0x462c5a4
        private bool RunStrikeBranch(FlowPort port)
        {
            StopStrikeBranch();
            _strikeBranchRun = StartBranch(port, LaunchScope, ObjectiveBinding);
            return TaskState == ProducerTaskState.Running && ProducerAvatars.IsAlive(_character);
        }

        // PORTED_RVA: 0x462b91c
        private void StopStrikeBranch()
        {
            if (_strikeBranchRun != null)
            {
                ProducerBranchRun run = _strikeBranchRun;
                _strikeBranchRun = null;
                StopBranch(run);
            }
        }

        // PORTED_RVA: 0x462b46c
        private LocationObjectModel ResolveObjectTarget()
        {
            return _character.CurrentTarget.Item is LocationObjectModel target && !target.IsDead
                ? target
                : null;
        }

        // PORTED_RVA: 0x462c1b8
        internal static bool InObjectRange(Vector3 source, Vector3 target, float weaponRange)
        {
            float dx = source.x - target.x;
            float dz = source.z - target.z;
            return dx * dx + dz * dz <= weaponRange * weaponRange;
        }

        // PORTED_RVA: 0x462c080
        private float WeaponRange()
        {
            References references = Context.EntityContext?.References;
            return references != null ? WeaponRange(references) : 0f;
        }

        // PORTED_RVA: 0x462c638
        private float WeaponRange(References references)
        {
            return references.WeaponStatAmounts["attack_range"].Generate(
                _character.Context.Player,
                _character.Weapon,
                _character.WeaponStack);
        }

        // PORTED_RVA: 0x462c1dc
        private ILocationAction StrikeObject(LocationObjectModel target)
        {
            References references = Context.EntityContext?.References;
            if (references == null || _character == null)
            {
                return null;
            }

            if (!references.LocationActions.TryGetValue(_character.Weapon.AttackAction, out LocationActionDescriptionBase actionDesc))
            {
                return null;
            }

            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(
                actionDesc.Type,
                new object[] { actionDesc, ProducerAvatars.BattleContextOf(Context), _character, target });
            Context.Location.Actions.AddAction(action);
            return action;
        }

        // PORTED_RVA: 0x462b960
        private bool InWeaponRange(References references, CharacterModel target)
        {
            Vector3 pos = _character.Position;
            Vector3 follow = target.GetPointToFollow(pos);
            float range = WeaponRange(references);
            float dx = pos.x - follow.x;
            float dz = pos.z - follow.z;
            float sqr = dx * dx + dz * dz;
            if (sqr <= range * range)
            {
                return true;
            }

            ActualProperty<Bounds> bounds = target.GetProperty<ActualProperty<Bounds>>("bounds");
            float dist = Mathf.Sqrt(sqr);
            float t = (dist - range) / dist;
            Vector3 point = new Vector3(follow.x + dx * t, 0f, follow.z + dz * t);
            return bounds.Value.Contains(point);
        }

        // PORTED_RVA: 0x462bb4c
        private ILocationAction Strike(References references, CharacterModel target)
        {
            if (references == null || _character == null)
            {
                return null;
            }

            if (!references.LocationActions.TryGetValue(_character.Weapon.AttackAction, out LocationActionDescriptionBase actionDesc))
            {
                return null;
            }

            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(
                actionDesc.Type,
                new object[] { actionDesc, ProducerAvatars.BattleContextOf(Context), _character, target });
            Context.Location.Actions.AddAction(action);
            return action;
        }

        // PORTED_RVA: 0x462be0c
        private ILocationAction Chase(CharacterModel target)
        {
            return ProducerAvatarMovement.Follow(
                _character,
                Context,
                target,
                Description.SpeedModifier.Read(Values),
                false);
        }

        // PORTED_RVA: 0x462bf0c
        private ILocationAction ChaseOffset(CharacterModel target, float standOff)
        {
            Vector3 point = StandOffPoint(_character.Position, target.Position, standOff, _standOffAngle);
            return ProducerAvatarMovement.MoveTo(
                _character,
                Context,
                point,
                Description.SpeedModifier.Read(Values));
        }

        // PORTED_RVA: 0x462c780
        internal static Vector3 StandOffPoint(Vector3 attackerPosition, Vector3 targetPosition, float standOff, float angleDegrees)
        {
            Vector3 delta = new Vector3(attackerPosition.x - targetPosition.x, 0f, attackerPosition.z - targetPosition.z);
            Vector3 dir = delta.sqrMagnitude >= 0.0001f ? delta.normalized : Vector3.forward;
            Vector3 rotated = Quaternion.Euler(0f, angleDegrees, 0f) * dir;
            return new Vector3(
                targetPosition.x + rotated.x * standOff,
                rotated.y * standOff,
                targetPosition.z + rotated.z * standOff);
        }

        // PORTED_RVA: 0x462adbc
        internal static float DeriveStandOffAngle(string descriptionId, string instanceKey)
        {
            int hash = (descriptionId ?? string.Empty).GetHashCode() ^ (instanceKey ?? string.Empty).GetHashCode();
            return Math.Abs(hash % 360);
        }
    }
}
