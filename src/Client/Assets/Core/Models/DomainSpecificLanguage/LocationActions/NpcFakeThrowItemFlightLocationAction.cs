// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.NpcFakeThrowItemFlightLocationAction
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Property;
using Assets.Core.Models.ThrowableItems;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using Core.Models.LocationActions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class NpcFakeThrowItemFlightLocationAction : LocationObjectAction<NpcFakeThrowItemFlightLocationActionDescription>
    {
        private HashSet<CharacterModel> _damagedCharacters;
        private double _elapsedTime;
        private float _flightTime;
        private float _elapsedFlightTime;
        private Vector3 _initialVelocity;

        // PORTED_RVA: 0x4578eb0
        public event Action ItemLaunched;

        // PORTED_RVA: 0x4578fe8
        public event Action ItemLanded;

        public ThrowableItem Item
        {
            // PORTED_RVA: 0x4579120
            get;
        }

        public NpcMultipleFakeThrowItemsLocationActionDescription ParentDescription
        {
            // PORTED_RVA: 0x4579128
            get;
            // PORTED_RVA: 0x4579130
            private set;
        }

        public CharacterModel Thrower
        {
            // PORTED_RVA: 0x4579138
            get;
            // PORTED_RVA: 0x4579140
            private set;
        }

        public string PoolItemId
        {
            // PORTED_RVA: 0x4579148
            get;
            // PORTED_RVA: 0x4579150
            private set;
        }

        public Vector3 TargetPosition
        {
            // PORTED_RVA: 0x4579158
            get;
            // PORTED_RVA: 0x4579164
            private set;
        }

        public Vector3 StartPosition
        {
            // PORTED_RVA: 0x4579170
            get;
            // PORTED_RVA: 0x457917c
            private set;
        }

        public Vector3 CurrentPosition
        {
            // PORTED_RVA: 0x4579188
            get;
            // PORTED_RVA: 0x4579194
            private set;
        }

        public Vector3 CurrentVelocity
        {
            // PORTED_RVA: 0x45791a0
            get;
            // PORTED_RVA: 0x45791ac
            private set;
        }

        public bool IsLaunched
        {
            // PORTED_RVA: 0x45791b8
            get;
            // PORTED_RVA: 0x45791c0
            private set;
        }

        // PORTED_RVA: 0x45791c8
        public NpcFakeThrowItemFlightLocationAction(NpcFakeThrowItemFlightLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Item = (ThrowableItem)owner;
        }

        // PORTED_RVA: 0x45792c4
        public void Bind(NpcMultipleFakeThrowItemsLocationActionDescription parentDescription, CharacterModel thrower, Vector3 targetPosition, string poolItemId, HashSet<CharacterModel> damagedCharacters)
        {
            ParentDescription = parentDescription;
            Thrower = thrower;
            TargetPosition = targetPosition;
            PoolItemId = poolItemId;
            _damagedCharacters = damagedCharacters;
            CurrentPosition = targetPosition;
        }

        // PORTED_RVA: 0x4579354
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4579358
        protected override void OnStart()
        {
            _elapsedTime = 0.0;
        }

        // PORTED_RVA: 0x4579360
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            if (!IsLaunched)
            {
                if (_elapsedTime >= ParentDescription.PrepareThrowTime)
                {
                    Launch();
                }
            }
            else if (UpdateFlight(deltaTime))
            {
                Land();
            }

            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x4579648
        public bool TryCancel()
        {
            if (!IsLaunched)
            {
                Complete();
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x45796a4
        public Vector3 GetStartPosition()
        {
            double shiftX = ParentDescription.ShiftX.Generate(Thrower, Thrower.Context.Arguments);
            double shiftZ = ParentDescription.ShiftZ.Generate(Thrower, Thrower.Context.Arguments);
            Vector3 offset = Quaternion.Euler(Thrower.Rotation) * new Vector3((float)shiftX, 0f, (float)shiftZ);
            return Thrower.Position + offset + Vector3.up * ParentDescription.AdditionalHeight;
        }

        // PORTED_RVA: 0x4579928
        public float CalcFlightTime(Vector3 startPosition, Vector3 finishPosition)
        {
            float flightTime = ParentDescription.FlightTime;
            if (flightTime <= 0f)
            {
                flightTime = AttackHelper.CalculateFlightTime(startPosition, finishPosition) / ParentDescription.SpeedCoeff;
            }

            return flightTime;
        }

        // PORTED_RVA: 0x457940c
        private void Launch()
        {
            StartPosition = GetStartPosition();
            _flightTime = CalcFlightTime(StartPosition, TargetPosition);
            _elapsedFlightTime = 0f;
            _initialVelocity = AttackHelper.CalculateVelocity(StartPosition, TargetPosition, _flightTime, 9.81f);
            CurrentPosition = StartPosition;
            CurrentVelocity = _initialVelocity;
            IsLaunched = true;
            SetItemPosition(StartPosition);
            ItemLaunched?.Invoke();
        }

        // PORTED_RVA: 0x45794b4
        private bool UpdateFlight(double deltaTime)
        {
            _elapsedFlightTime = Math.Min(_elapsedFlightTime + (float)deltaTime, _flightTime);
            CurrentPosition = AttackHelper.CalculateFlightPosition(StartPosition, _initialVelocity, _elapsedFlightTime, 9.81f);
            CurrentVelocity = _initialVelocity + Vector3.down * (9.81f * _elapsedFlightTime);
            SetItemPosition(CurrentPosition);
            return _elapsedFlightTime >= _flightTime;
        }

        // PORTED_RVA: 0x45795b0
        private void Land()
        {
            CurrentPosition = TargetPosition;
            SetItemPosition(TargetPosition);
            DamageArea();
            Item.CallUse(Thrower);
            ItemLanded?.Invoke();
            Complete();
        }

        // PORTED_RVA: 0x457997c
        private void SetItemPosition(Vector3 position)
        {
            Item.GetProperty<Vector3Property>("position").Value = position;
        }

        // PORTED_RVA: 0x4579a1c
        private void DamageArea()
        {
            WeaponDescription weaponDescription = _context.References.Weapons[Item.LocationObjectId];
            foreach (CharacterModel targetCharacter in GetCharactersForDamage())
            {
                if (ParentDescription.DamageForEachProjectile || _damagedCharacters.Add(targetCharacter))
                {
                    DamageTarget(targetCharacter, weaponDescription);
                }
            }
        }

        // PORTED_RVA: 0x4579d6c
        private IEnumerable<CharacterModel> GetCharactersForDamage()
        {
            foreach (CharacterModel character in ParentDescription.DamageAvatarsFilter.GetFilteredOutCharacters(AttackHelper.GetAllCharacters(_context.LocationModel)))
            {
                if (!character.IsDead && (TargetPosition - character.Position).sqrMagnitude <= ParentDescription.SqrDamageRadius)
                {
                    yield return character;
                }
            }
        }

        // PORTED_RVA: 0x4579dec
        private void DamageTarget(CharacterModel targetCharacter, WeaponDescription weaponDescription)
        {
            CharacterModel owner = Item.GetProperty<CharacterModel>("owner");
            int rawDamage = (int)weaponDescription.GetStat("collision_damage", _context.Player);
            int damage = AttackHelper.ApplyArmorReduction(rawDamage, targetCharacter, weaponDescription);

            global::Assets.Core.Models.Arguments.Arguments arguments = global::Assets.Core.Models.Arguments.Arguments.GetFromPool();
            arguments.AddDouble("damage", damage);
            arguments.AddEntity("player", _context.Player);
            arguments.AddEntity("location", _context.LocationModel);
            arguments.AddEntity("target", targetCharacter);
            arguments.AddDouble("cleanliness_penalty", 0.0);

            weaponDescription.TargetReward.Award(targetCharacter, arguments);
            targetCharacter.AvatarDescription.TakeDamageReward.Award(targetCharacter, arguments);

            int realDamage = targetCharacter.Hit(damage, owner.Position, BaseElementalAttackDescription.Instance, weaponDescription, 0, owner);
            arguments.AddDouble("real_damage", realDamage);

            weaponDescription.SelfReward.Award(_context.Player.Character, arguments);
            targetCharacter.ChangeArmorDurability(-(int)weaponDescription.TargetDurabilityPrice.Generate(_context.Player, arguments), true);

            if (targetCharacter.Id != _context.Player.Character.Id)
            {
                _context.AnalyticsManager.LocationsAnalyticsAggregatorController.TrackPlayerCustomDamageAndDealDamage("throwing_weapon", damage);
            }

            arguments.Release();
        }

        // PORTED_RVA: 0x457a3c0
        protected override void Completed()
        {
        }

        // PORTED_RVA: 0x457a3c4
        protected override void Disposed()
        {
        }
    }
}
