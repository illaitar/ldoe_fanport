// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.PlaceCharacterLocationAction
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class PlaceCharacterLocationAction : SimpleCharacterLocationActionBase<PlaceCharacterLocationActionDescription>
    {
        private bool _started;
        private double _elapsedTime;
        private int _framesSinceSpawn;
        private IState _cancelled;
        private IInventoryStack _equippedStack;
        private readonly string _quickSlotTag;
        private const float _maxCharacterYPosition = 1f;
        private const float _forwardDistance = 1f;
        private const int _framesToCompleteAfterSpawn = 10;

        // PORTED_RVA: 0x4585724, 0x45857c0
        public event Action StartPlace;

        // PORTED_RVA: 0x458585c, 0x45858f8
        public event Action StartPrepare;

        public bool Activated
        {
            // PORTED_RVA: 0x4585994
            get;
            // PORTED_RVA: 0x458599c
            private set;
        }

        public Vector3 PlacePosition
        {
            // PORTED_RVA: 0x45859a4
            get;
            // PORTED_RVA: 0x45859b0
            private set;
        }

        public Vector3 PlaceRotation
        {
            // PORTED_RVA: 0x45859bc
            get;
            // PORTED_RVA: 0x45859c8
            private set;
        }

        // PORTED_RVA: 0x45859d4
        public PlaceCharacterLocationAction(PlaceCharacterLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _quickSlotTag = Context.ManagerModelView.ActiveQuickSlotTag;
        }

        // PORTED_RVA: 0x4585a7c
        protected override void OnInit()
        {
            OwnerCharacter.States.Deactivate("default");
            OwnerCharacter.States.Deactivate("busy");
            OwnerCharacter.States.Deactivate("player_stealth");
            _cancelled = OwnerCharacter.States["cancel_action"];
            Attach();
        }

        // PORTED_RVA: 0x4585ea4
        protected override void OnStart()
        {
            if (OwnerCharacter.Position.y > _maxCharacterYPosition)
            {
                Complete();
                return;
            }

            _equippedStack = GetEquippedStack();
            PlacePosition = CalculatePosition();
            PlaceRotation = OwnerCharacter.Rotation;
            StartPrepare?.Invoke();
        }

        // PORTED_RVA: 0x458620c
        public override void Update(double deltaTime)
        {
            base.Update(deltaTime);
            if (!Activated)
            {
                if (!CheckStackEquipped())
                {
                    Complete();
                    return;
                }

                _elapsedTime += deltaTime;
                if (_elapsedTime > Description.PlaceDelay && !_started)
                {
                    _started = true;
                    StartPlace?.Invoke();
                }

                if (_elapsedTime <= Description.Delay)
                {
                    return;
                }

                Activated = true;
                SpawnCharacter();
                return;
            }

            _framesSinceSpawn++;
            if (_framesSinceSpawn >= _framesToCompleteAfterSpawn)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x4586374
        private void SpawnCharacter()
        {
            Characters.Characters characters = Context.LocationModel.Get<Characters.Characters>("characters");
            CharacterModel spawned = characters.AddAvatar(Description.Avatar, PlacePosition, Context.LocationModel, Context.Player, PlaceRotation.y, string.Empty);
            if (_equippedStack is IDurabilityInventoryStack durabilityStack)
            {
                int durability = durabilityStack.Durability;
                if (durability > 0)
                {
                    spawned.Stats["health"].SetAmount(durability);
                }
            }

            spawned.InitPosition();
            OwnerCharacter.TaggedEquip[_quickSlotTag].Clear();
            TryToSendAnalytics(spawned);
        }

        // PORTED_RVA: 0x4586670
        private void TryToSendAnalytics(CharacterModel spawned)
        {
            if (string.IsNullOrEmpty(Description.AnalyticsCategory))
            {
                return;
            }

            string category = Description.AnalyticsCategory;
            string action = Description.AnalyticsAction;
            string avatar = Description.Avatar;
            string locationId = Context.LocationsManager.GetCurrentLocationId();
            string poiId = Context.AnalyticsManager.GetPointOfInterestId(spawned);
            Dictionary<string, object> fields = new Dictionary<string, object>();
            fields.Add("sublabel_2", poiId ?? string.Empty);
            Context.AnalyticsManager.CustomTrack(true, true, category, action ?? string.Empty, avatar ?? string.Empty, 1, locationId ?? string.Empty, fields);
        }

        // PORTED_RVA: 0x4586358
        private bool CheckStackEquipped()
        {
            return _equippedStack == GetEquippedStack();
        }

        // PORTED_RVA: 0x4585f8c
        private IInventoryStack GetEquippedStack()
        {
            return OwnerCharacter.TaggedEquip[_quickSlotTag].Stack;
        }

        // PORTED_RVA: 0x4586764
        private void OnInterrupted(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x45867ac
        private void OnCharacterHit(CharacterModel character, int damage, Vector3 sourcePosition, WeaponDescription weaponDescription, int hitstate, string avatarid)
        {
            Complete();
        }

        // PORTED_RVA: 0x4586000
        private Vector3 CalculatePosition()
        {
            Vector3 pos = OwnerCharacter.Position + Quaternion.Euler(OwnerCharacter.Rotation) * (Vector3.forward * _forwardDistance);
            float y = Physics.Raycast(new Ray(new Vector3(pos.x, _maxCharacterYPosition, pos.z), Vector3.down.normalized), out RaycastHit hit, int.MaxValue, 16384)
                ? hit.point.y
                : 0f;
            return new Vector3(pos.x, y, pos.z);
        }

        // PORTED_RVA: 0x4585d08
        private void Attach()
        {
            _cancelled.Changed += OnInterrupted;
            OwnerCharacter.OnHit += OnCharacterHit;
        }

        // PORTED_RVA: 0x45867f4
        private void Detach()
        {
            _cancelled.Changed -= OnInterrupted;
            OwnerCharacter.OnHit -= OnCharacterHit;
        }

        // PORTED_RVA: 0x4586994
        protected override void Completed()
        {
            base.Completed();
            OwnerCharacter.States.Activate("default");
            Detach();
        }
    }
}
