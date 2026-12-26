// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.PlaceMineLocationAction
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Assets.Core.Models.Weapon;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class PlaceMineLocationAction : SimpleCharacterLocationActionBase<PlaceMineLocationActionDescription>
    {
        private bool _started;
        private double _elapsedTime;
        private IState _cancelled;
        private IInventoryStack _mineStack;
        private readonly string _quickSlotTag;
        private const string AnalyticsCategory = "weapon";
        private const string AnalyticsAction = "trap";
        private const float _maxCharcterYPosition = 1f;

        // PORTED_RVA: 0x4586ff0, 0x458708c
        public event Action StartPlace;

        // PORTED_RVA: 0x4587128, 0x45871c4
        public event Action StartPrepare;

        public bool Activated
        {
            // PORTED_RVA: 0x4587260
            get;
            // PORTED_RVA: 0x4587268
            private set;
        }

        public LyingObjectModel MineObjectModel
        {
            // PORTED_RVA: 0x4587270
            get;
            // PORTED_RVA: 0x4587278
            private set;
        }

        // PORTED_RVA: 0x4587280
        public PlaceMineLocationAction(PlaceMineLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _quickSlotTag = Context.ManagerModelView.ActiveQuickSlotTag;
        }

        // PORTED_RVA: 0x4587328
        protected override void OnInit()
        {
            OwnerCharacter.States.Deactivate("default");
            OwnerCharacter.States.Deactivate("busy");
            OwnerCharacter.States.Deactivate("player_stealth");
            _cancelled = OwnerCharacter.States["cancel_action"];
            Attach();
        }

        // PORTED_RVA: 0x45877dc
        protected override void OnStart()
        {
            if (OwnerCharacter.Position.y > _maxCharcterYPosition)
            {
                Complete();
            }

            _mineStack = GetMineStack();
            LocationObjectDescription objectDescription = Context.References.LocationObjectDescriptions[Description.MineObjectId];
            string uniqueIndex = Context.LocationModel.LocationObjects.GetNewUniqueIndex();
            MineObjectModel = new LyingObjectModel(uniqueIndex, OwnerCharacter.Context, objectDescription, EmptyRaw.Default);
            MineObjectModel.GetProperty<Vector3Property>("position").Value = CalculateMinePosition();
            MineObjectModel.GetProperty<Vector3Property>("rotation").Value = OwnerCharacter.Rotation;
            MineObjectModel.Description.Components.Get<TempObjectComponentDescription>("temp").SetTemplate(Context.LocationModel, MineObjectModel);
            Context.LocationModel.LocationObjects.AddItem(MineObjectModel, MineObjectModel.UId);
            StartPrepare?.Invoke();
        }

        // PORTED_RVA: 0x4587e18
        public override void Update(double deltaTime)
        {
            base.Update(deltaTime);
            if (!CheckMineEquip())
            {
                Complete();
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
            TakeFromInventory();
            Complete();
        }

        // PORTED_RVA: 0x4587f64
        private void TakeFromInventory()
        {
            TagInventoryCell cell = OwnerCharacter.TaggedEquip[_quickSlotTag];
            if (cell.Stack.GetAmount() > 1)
            {
                cell.Stack.ChangeAmount(-1);
                return;
            }

            cell.Clear();
        }

        // PORTED_RVA: 0x4587f48
        private bool CheckMineEquip()
        {
            return _mineStack == GetMineStack();
        }

        // PORTED_RVA: 0x4587b98
        private IInventoryStack GetMineStack()
        {
            return OwnerCharacter.TaggedEquip[_quickSlotTag].Stack;
        }

        // PORTED_RVA: 0x45880d8
        private void OnInterrupted(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x4588120
        private void OnCharacterHit(CharacterModel character, int damage, Vector3 sourcePosition, WeaponDescription weaponDescription, int hitstate, string avatarid)
        {
            Complete();
        }

        // PORTED_RVA: 0x4588168
        private void OnMineObjectModelRemoved(Models.SerializableModels.IndexedCollection<LocationObjectModel, Models.Entity.EntityContext> collection, LocationObjectModel item)
        {
            if (MineObjectModel == item)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x4587c0c
        private Vector3 CalculateMinePosition()
        {
            Vector3 pos = OwnerCharacter.Position + Quaternion.Euler(OwnerCharacter.Rotation) * (Vector3.forward * 0.75f);
            float y = Physics.Raycast(new Ray(new Vector3(pos.x, _maxCharcterYPosition, pos.z), Vector3.down.normalized), out RaycastHit hit, int.MaxValue, 16384)
                ? hit.point.y
                : 0f;
            return new Vector3(pos.x, y, pos.z);
        }

        // PORTED_RVA: 0x45875b4
        private void Attach()
        {
            Context.LocationModel.LocationObjects.Removed += OnMineObjectModelRemoved;
            _cancelled.Changed += OnInterrupted;
            OwnerCharacter.OnHit += OnCharacterHit;
        }

        // PORTED_RVA: 0x45881cc
        private void Detach()
        {
            Context.LocationModel.LocationObjects.Removed -= OnMineObjectModelRemoved;
            _cancelled.Changed -= OnInterrupted;
            OwnerCharacter.OnHit -= OnCharacterHit;
        }

        // PORTED_RVA: 0x45883f8
        protected override void Completed()
        {
            base.Completed();
            OwnerCharacter.States.Activate("default");
            Detach();
            if (!Activated)
            {
                if (MineObjectModel != null)
                {
                    if (Context.LocationModel.LocationObjects.TryGetIndex(MineObjectModel, out string index))
                    {
                        Context.LocationModel.LocationObjects.RemoveItem(index);
                    }
                }

                return;
            }

            MineObjectModel.Description.Components.Get<TempObjectComponentDescription>("temp").SetActive(Context.LocationModel, MineObjectModel);
            MineObjectModel.Description.Components.Get<ITriggerComponentDescription>("activated").SetTrigger(Context.LocationModel, MineObjectModel, true);
            if (!string.IsNullOrEmpty(Description.RewardId))
            {
                Context.References.Rewards[Description.RewardId].Reward.Award(Context.Player, Context.StandardArguments);
            }

            if (Description.SendAnalytics)
            {
                Context.AnalyticsManager.CustomTrack(true, true, AnalyticsCategory, AnalyticsAction, Description.MineObjectId, 1, Context.LocationModel.Id);
            }

            if (!string.IsNullOrEmpty(Description.PlayerOwnerTrigger))
            {
                MineObjectModel.Description.Components.Get<ITriggerComponentDescription>(Description.PlayerOwnerTrigger).SetTrigger(Context.LocationModel, MineObjectModel, Context.Player.Character == OwnerCharacter);
            }
        }
    }
}
