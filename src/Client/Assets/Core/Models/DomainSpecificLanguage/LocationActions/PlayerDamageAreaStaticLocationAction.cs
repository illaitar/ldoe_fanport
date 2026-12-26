// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.PlayerDamageAreaStaticLocationAction
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class PlayerDamageAreaStaticLocationAction : TickLocationAction<PlayerDamageAreaStaticLocationActionDescription>
    {
        protected readonly CharacterModel PlayerCharacter;
        private readonly Vector3 _projectedOntoSurfacePosition;
        private bool _startTick;
        private double _fallingOntoSurfaceSpeed;

        // PORTED_RVA: 0x458ac84, 0x458ad20
        public event Action OnDamage;

        public CharacterModel CharacterOwner
        {
            // PORTED_RVA: 0x458adbc
            get;
        }

        public Vector3 Position
        {
            // PORTED_RVA: 0x458adc4
            get;
            // PORTED_RVA: 0x458add0
            private set;
        }

        public TimeSpan FallingDuration
        {
            // PORTED_RVA: 0x458addc
            get;
        }

        // PORTED_RVA: 0x458ade4
        public PlayerDamageAreaStaticLocationAction(PlayerDamageAreaStaticLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, description.InverseTargetAndOwner ? target : owner, description.InverseTargetAndOwner ? owner : target)
        {
            CharacterOwner = (CharacterModel)Owner;
            PlayerCharacter = context.Player.Character;
            (Vector3 startPos, Vector3 projectedPos) = GetAreaFallingTrajectory(CharacterOwner);
            Position = startPos;
            _projectedOntoSurfacePosition = projectedPos;
            float dist = Vector3.Distance(startPos, projectedPos);
            FallingDuration = TimeSpan.FromSeconds(Mathf.Sqrt((dist + dist) / 9.81f));
        }

        // PORTED_RVA: 0x458afe0
        private ValueTuple<Vector3, Vector3> GetAreaFallingTrajectory(ILocationObject origin)
        {
            Vector3 position = origin.GetProperty<Vector3Property>("position").Value;
            Vector3 rotation = origin.GetProperty<Vector3Property>("rotation").Value;
            Vector3 startPosition = position + Quaternion.Euler(rotation) * Vector3.forward * Description.ShotLenght;
            Vector3 projectedPosition = ProjectOntoNearestSurface(startPosition);
            return (startPosition, projectedPosition);
        }

        // PORTED_RVA: 0x458b2c4
        private Vector3 ProjectOntoNearestSurface(Vector3 position)
        {
            int mask = LayerMask.GetMask(Description.ObstacleMask);
            if (Physics.Raycast(position, Vector3.down, out RaycastHit hitInfo, 20f, mask))
            {
                return hitInfo.point;
            }

            return position;
        }

        // PORTED_RVA: 0x458b400
        protected override void OnInit()
        {
            Description.StartReward.Award(CharacterOwner, CharacterOwner.Context.Arguments);
        }

        // PORTED_RVA: 0x458b4dc
        public override void Update(double deltaTime)
        {
            UpdatePosition(deltaTime);
            base.Update(deltaTime);
        }

        // PORTED_RVA: 0x458b540
        private void UpdatePosition(double deltaTime)
        {
            _fallingOntoSurfaceSpeed += 9.81f * deltaTime;
            Position = Vector3.MoveTowards(Position, _projectedOntoSurfacePosition, (float)(_fallingOntoSurfaceSpeed * deltaTime));
        }

        // PORTED_RVA: 0x458b65c
        protected override void Tick()
        {
            if (CheckDistance())
            {
                int value = (int)Description.Damage.Generate(_context.Player);
                DamagePlayer(value);
            }

            HealOwner();
        }

        // PORTED_RVA: 0x458bbd0
        protected override bool CheckComplete()
        {
            return _elapsedTime > Description.Time;
        }

        // PORTED_RVA: 0x458b810
        protected void DamagePlayer(int value)
        {
            string sourceLabel = CharacterOwner?.AvatarDescription?.Id;
            PlayerCharacter.Hit(value, PlayerCharacter.Position, BaseElementalAttackDescription.Instance, null, 0, null, HitSource.None, false, null, sourceLabel);
            foreach (string impactId in Description.Impacts)
            {
                _context.References.CharacterImpacts.Impacts[impactId].Apply(PlayerCharacter, CharacterOwner, 1.0);
            }

            OnDamage?.Invoke();
        }

        // PORTED_RVA: 0x458baac
        private void HealOwner()
        {
            if (CheckOwnerDistance())
            {
                int healAmount = (int)Description.Heal.Generate(_context.Player);
                if (healAmount > 0 && !CharacterOwner.IsDead)
                {
                    CharacterOwner.Heal(healAmount);
                }
            }
        }

        // PORTED_RVA: 0x458b770
        protected bool CheckDistance()
        {
            return (Position - PlayerCharacter.Position).sqrMagnitude <= Description.Distance;
        }

        // PORTED_RVA: 0x458ba0c
        private bool CheckOwnerDistance()
        {
            if (CharacterOwner == null)
            {
                return false;
            }

            return (Position - CharacterOwner.Position).sqrMagnitude <= Description.Distance;
        }
    }
}
