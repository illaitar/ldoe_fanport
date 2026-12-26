// PORTED_CLASS: LocalPackages.Producer.Tasks.AvatarDetectTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Companions;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    public class AvatarDetectTask : ProducerTask<AvatarDetectTaskDescription>
    {
        private const string NodeTypeName = "AvatarDetect";
        private string _state;
        private float _distance = -1f;
        private bool _requireReachable;
        private CharacterModel _detectionCharacter;
        private Predicate<CharacterModel> _reachableFilter;
        private CompanionTargetReachability _reachability;

        // PORTED_RVA: 0x462cb88
        public override bool IsInstant => true;

        // PORTED_RVA: 0x462cb20
        public AvatarDetectTask(AvatarDetectTaskDescription description, IProducerContext context) : base(description, context)
        {
        }

        // PORTED_RVA: 0x462cb90
        public override string GetRuntimeDisplayValue()
        {
            if (_state == null || _distance < 0f)
            {
                return _state;
            }

            return FormattableString.Invariant($"{_state} в {_distance:0.#} м");
        }

        // PORTED_RVA: 0x462ccc8
        protected override void OnReset()
        {
            _state = null;
            _distance = -1f;
        }

        // PORTED_RVA: 0x462ccf0
        private void SetState(string state)
        {
            _state = state;
            _distance = -1f;
        }

        // PORTED_RVA: 0x462cd14
        protected override void OnStart()
        {
            string trackingKey = Description.TrackingKey.Read(Values);
            CharacterModel character = ProducerAvatars.Resolve(Context, trackingKey, Description.Id, NodeTypeName);
            if (character == null)
            {
                SetState("Нет аватара");
                Complete(AvatarDetectTaskDescription.NoneFlowPort);
                return;
            }

            Vector3 origin = Origin(character);
            CompanionService companions = Context.EntityContext?.Player?.Companions;
            _detectionCharacter = character;
            _requireReachable = Description.TargetKind == AvatarDetectTargetKind.Character && CompanionAggression.IsPartyCompanion(character, companions);

            bool found = LocksTarget(character, origin) || Retaliates(character, origin);
            if (!found)
            {
                found = Description.TargetKind == AvatarDetectTargetKind.LocationObject
                    ? KeepsObject(character, origin)
                    : KeepsCharacter(character, origin);
            }

            if (!found)
            {
                found = Description.TargetKind == AvatarDetectTargetKind.LocationObject
                    ? FindsObject(character, origin)
                    : FindsCharacter(character, origin);
            }

            if (!found)
            {
                SetState("Никого");
                Complete(AvatarDetectTaskDescription.NoneFlowPort);
                return;
            }

            Complete(AvatarDetectTaskDescription.FoundFlowPort);
        }

        // PORTED_RVA: 0x462d0dc
        private Vector3 Origin(CharacterModel character)
        {
            if (Description.Around == AvatarDetectAround.Player)
            {
                CharacterModel playerAvatar = Context.EntityContext?.Player?.Character;
                if (ProducerAvatars.IsAlive(playerAvatar))
                {
                    return playerAvatar.Position;
                }
            }

            return character.Position;
        }

        // PORTED_RVA: 0x462d270
        private bool LocksTarget(CharacterModel character, Vector3 origin)
        {
            if (Description.TargetKind != AvatarDetectTargetKind.Character || !Description.LockTarget.Read(Values))
            {
                return false;
            }

            CharacterModel target = ProducerAvatarPerception.LockTarget(Context);
            if (target == null || !Matches(character, target))
            {
                return false;
            }

            float loseRadius = Description.LoseRadius.Read(Values);
            if (!ProducerAvatarPerception.Within(origin, target.Position, loseRadius))
            {
                return false;
            }

            if (ProducerAvatarPerception.TargetCharacter(Context, character) != target
                && !ProducerAvatarPerception.TryAssignCharacter(Context, character, target))
            {
                return false;
            }

            SetState("Лок таргет", origin, target.Position);
            return true;
        }

        // PORTED_RVA: 0x462d49c
        private bool Retaliates(CharacterModel character, Vector3 origin)
        {
            if (Description.TargetKind == AvatarDetectTargetKind.LocationObject || !Description.Retaliate.Read(Values))
            {
                return false;
            }

            CharacterModel aggressor = CompanionAggression.GetLastHitAggressionCharacter(character);
            if (aggressor == null)
            {
                return false;
            }

            if (!ProducerAvatars.IsAlive(aggressor))
            {
                character.ClearLastHitCharacter();
                return false;
            }

            if (Description.TargetKind == AvatarDetectTargetKind.Player && ProducerAvatarPerception.IsPlayerSide(aggressor))
            {
                aggressor = Context.EntityContext?.Player?.Character;
            }

            if (!ProducerAvatars.IsAlive(aggressor) || !Matches(character, aggressor))
            {
                return false;
            }

            float loseRadius = Description.LoseRadius.Read(Values);
            if (!ProducerAvatarPerception.Within(origin, aggressor.Position, loseRadius))
            {
                return false;
            }

            character.ClearLastHitCharacter();
            if (!ProducerAvatarPerception.TryAssignCharacter(Context, character, aggressor))
            {
                return false;
            }

            SetState("Отвечает на удар");
            return true;
        }

        // PORTED_RVA: 0x462d75c
        private bool KeepsCharacter(CharacterModel character, Vector3 origin)
        {
            CharacterModel target = ProducerAvatarPerception.TargetCharacter(Context, character);
            if (target == null)
            {
                return false;
            }

            if (ProducerAvatars.IsAlive(target))
            {
                if (Matches(character, target))
                {
                    float loseRadius = Description.LoseRadius.Read(Values);
                    if (ProducerAvatarPerception.Within(origin, target.Position, loseRadius))
                    {
                        SetState("Держит цель", origin, target.Position);
                        return true;
                    }
                }
                else if (_requireReachable)
                {
                    return false;
                }
            }

            character.ClearTarget();
            return false;
        }

        // PORTED_RVA: 0x462d90c
        private bool KeepsObject(CharacterModel character, Vector3 origin)
        {
            if (ProducerAvatarPerception.TargetCharacter(Context, character) != null)
            {
                return false;
            }

            if (character.CurrentTarget.Item is LocationObjectModel target)
            {
                if (!target.IsDead
                    && ProducerAvatarPerception.HasAnyId(Context, target, Description.ObjectIds)
                    && ProducerAvatarPerception.Within(origin, target.Position, Description.LoseRadius.Read(Values)))
                {
                    SetState("Держит цель", origin, target.Position);
                    return true;
                }

                character.ClearUseTarget();
            }

            return false;
        }

        // PORTED_RVA: 0x462db3c
        private bool FindsCharacter(CharacterModel character, Vector3 origin)
        {
            float detectRadius = Description.DetectRadius.Read(Values);
            float viewAngle = ViewAngle();

            if (Description.TargetKind == AvatarDetectTargetKind.Player)
            {
                CharacterModel playerAvatar = Context.EntityContext?.Player?.Character;
                if (playerAvatar == character || !ProducerAvatars.IsAlive(playerAvatar))
                {
                    return false;
                }

                if (!ProducerAvatarPerception.InSight(origin, character.Rotation.y, playerAvatar.Position, detectRadius, viewAngle))
                {
                    return false;
                }

                if (!ProducerAvatarPerception.TryAssignCharacter(Context, character, playerAvatar))
                {
                    return false;
                }

                SetState("Заметил цель", origin, playerAvatar.Position);
                return true;
            }

            bool hostileOnly = Description.HostileOnly.Read(Values);
            Predicate<CharacterModel> filter = _requireReachable
                ? (_reachableFilter ??= CanSelectReachable)
                : null;

            CharacterModel found = ProducerAvatarPerception.FindCharacter(
                Context,
                character,
                origin,
                character.Rotation.y,
                Description.Tags,
                detectRadius,
                viewAngle,
                hostileOnly,
                filter);

            if (found == null || !ProducerAvatarPerception.TryAssignCharacter(Context, character, found))
            {
                return false;
            }

            SetState("Заметил цель", origin, found.Position);
            return true;
        }

        // PORTED_RVA: 0x462df40
        private bool FindsObject(CharacterModel character, Vector3 origin)
        {
            float detectRadius = Description.DetectRadius.Read(Values);
            float viewAngle = ViewAngle();
            LocationObjectModel found = ProducerAvatarPerception.FindLocationObject(
                Context,
                origin,
                character.Rotation.y,
                Description.ObjectIds,
                detectRadius,
                viewAngle);

            if (found != null)
            {
                ProducerAvatarPerception.AssignLocationObject(character, found);
                SetState("Заметил цель", origin, found.Position);
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x462e0d4
        private bool Matches(CharacterModel character, CharacterModel target)
        {
            if (target == character || !CanReachTarget(character, target))
            {
                return false;
            }

            if (Description.TargetKind == AvatarDetectTargetKind.Player)
            {
                return target == Context.EntityContext?.Player?.Character;
            }

            if (Description.Tags.Count > 0 && !ProducerAvatarPerception.HasAnyTag(Context, target, Description.Tags))
            {
                return false;
            }

            return !Description.HostileOnly.Read(Values) || ProducerAvatars.IsHostileToPlayer(Context, target);
        }

        // PORTED_RVA: 0x462e350
        private void SetState(string verb, Vector3 origin, Vector3 point)
        {
            _state = verb;
            float dx = point.x - origin.x;
            float dz = point.z - origin.z;
            _distance = (float)Math.Sqrt(dx * dx + dz * dz);
        }

        // PORTED_RVA: 0x462e3e4
        private float ViewAngle()
        {
            return Description.Around == AvatarDetectAround.Self ? Description.ViewAngle.Read(Values) : 360f;
        }

        // PORTED_RVA: 0x462e498
        private bool CanReachTarget(CharacterModel character, CharacterModel target)
        {
            if (!_requireReachable)
            {
                return true;
            }

            _reachability ??= new CompanionTargetReachability();
            float now = Context.Clock?.Now ?? Time.time;
            return _reachability.CanReach(character, target, now);
        }

        // PORTED_RVA: 0x462e66c
        private bool CanSelectReachable(CharacterModel target)
        {
            return CanReachTarget(_detectionCharacter, target);
        }
    }
}
