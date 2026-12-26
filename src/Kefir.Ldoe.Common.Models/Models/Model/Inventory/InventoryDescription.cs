// PORTED_CLASS: Models.Model.Inventory.InventoryDescription
using System.Linq;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.String;
using Models.Maths;
using Models.Model.BattleBike;
using Models.Model.BoolModel;
using Models.Model.ClanRank;
using Models.Model.DescribedLong;
using Models.Model.InventoryItem;
using Models.Model.ItemsCollection;
using Models.Model.Long;
using Models.Model.SelectedClanRanks;
using Models.Model.Slot;
using Models.Model.State;
using Models.Model.Transform;

namespace Models.Model.Inventory
{
    public abstract class InventoryDescription : Typed, IInventoryDescription, ITyped, IIdentified
    {
        private readonly bool _take;
        private readonly bool _put;
        private readonly bool _use;
        private readonly bool _takeAll;
        private readonly bool _putAll;
        private readonly bool _onlySelf;
        private readonly bool _ignoreDistance;
        private readonly float _sqrDistance;
        private readonly bool _accessBinded;
        private readonly IStateDescription _lockedState;
        private readonly bool _clanLocked;
        private readonly bool _customRanks;
        private readonly string _customRanksField;
        private readonly IReadOnlyCollection<IClanRankDescription> _defaultRanks;
        private readonly IClanRankDescription _clanRank;
        private readonly string _infoAgentField;
        private readonly IItemsCollectionDescription _lockedCollection;
        private readonly bool _availableInUser;
        private readonly ILongDescription _lockedTs;

        // PORTED_RVA: 0x8ba42a4
        public bool Take => _take;

        // PORTED_RVA: 0x8ba42ac
        public bool Put => _put;

        // PORTED_RVA: 0x8ba42b4
        public bool Use => _use;

        // PORTED_RVA: 0x8ba42bc
        public bool TakeAll => _takeAll;

        // PORTED_RVA: 0x8ba42c4
        public bool PutAll => _putAll;

        // PORTED_RVA: 0x8ba42cc
        public bool OnlySelf => _onlySelf;

        // PORTED_RVA: 0x8ba42d4
        public bool IgnoreDistance => _ignoreDistance;

        // PORTED_RVA: 0x8ba42dc
        public float SqrDistance => _sqrDistance;

        // PORTED_RVA: 0x8ba42e4
        public bool AccessBinded => _accessBinded;

        // PORTED_RVA: 0x8ba42ec
        public IStateDescription LockedState => _lockedState;

        // PORTED_RVA: 0x8ba42f4
        public bool ClanLocked => _clanLocked;

        // PORTED_RVA: 0x8ba42fc
        public bool CustomRanks => _customRanks;

        // PORTED_RVA: 0x8ba4304
        public string CustomRanksField => _customRanksField;

        // PORTED_RVA: 0x8ba430c
        public IClanRankDescription ClanRank => _clanRank;

        // PORTED_RVA: 0x8ba4314
        public string InfoAgentField => _infoAgentField;

        // PORTED_RVA: 0x8ba431c
        public IItemsCollectionDescription LockedCollection => _lockedCollection;

        // PORTED_RVA: 0x8ba4324
        public bool AvailableInMetro { get; }

        // PORTED_RVA: 0x8ba432c
        public ILongDescription LockedTs => _lockedTs;

        // PORTED_RVA: 0x8ba4334
        public bool BikeLocked { get; }

        // PORTED_RVA: 0x8ba2c74
        protected InventoryDescription(IDescriptionReader reader)
            : base(reader.Id, reader.TryGetNode("type").AsString(""))
        {
            _take = reader.TryGetNode("take").AsBool(false);
            _put = reader.TryGetNode("put").AsBool(false);
            _use = reader.TryGetNode("use").AsBool(false);
            _takeAll = reader.TryGetNode("take_all").AsBool(false);
            _putAll = reader.TryGetNode("put_all").AsBool(false);
            _onlySelf = reader.TryGetNode("only_self").AsBool(false);
            _ignoreDistance = reader.TryGetNode("ignore_distance").AsBool(false);
            float distance = reader.TryGetNode("distance").AsFloat(0f);
            _sqrDistance = distance * distance;
            _accessBinded = reader.TryGetNode("access_binded").AsBool(false);
            _lockedState = reader.TryGetNode("locked_state").TryAsItem<IStateDescription>("states");
            _clanLocked = reader.TryGetNode("clan_locked").AsBool(false);
            if (_clanLocked)
            {
                _customRanks = reader.TryGetNode("custom_ranks").AsBool(false);
                if (_customRanks)
                {
                    _customRanksField = reader.GetNode("custom_ranks_field").AsString();
                    _defaultRanks = reader.TryGetNode("default_ranks").TryAsCollection<IClanRankDescription>("clan_ranks");
                }
                else
                {
                    _clanRank = reader.GetNode("clan_rank").AsItem<IClanRankDescription>("clan_ranks");
                }
            }

            _infoAgentField = reader.TryGetNode("info_agent_field").AsString(null);
            _lockedCollection = reader.TryGetNode("locked_collection").TryAsItem<IItemsCollectionDescription>("self_items_collections");
            _availableInUser = reader.TryGetNode("available_in_user").AsBool(false);
            AvailableInMetro = reader.TryGetNode("available_in_metro").AsBool(true);
            _lockedTs = reader.TryGetNode("locked_ts").TryAsItem<ILongDescription>("longs");
            BikeLocked = reader.TryGetNode("bike_locked").AsBool(false);
        }

        // PORTED_RVA: 0x8ba433c
        public bool CheckInteract(IEntity interactEntity, IEntity inventoryEntity, IInventory inventory)
        {
            IInventoryDescription description = inventory.Description;
            if (description.LockedState != null && !interactEntity.Get<IModels<IState>>("sts")[description.LockedState.Id].Value)
            {
                return false;
            }

            if (!description.AvailableInMetro && interactEntity.Get<IBoolModel>("is_metro").Value)
            {
                return false;
            }

            if (interactEntity != inventoryEntity)
            {
                if (description.OnlySelf)
                {
                    return false;
                }

                if (!description.IgnoreDistance && !CheckDistance(interactEntity, inventoryEntity, inventory))
                {
                    return false;
                }
            }

            if (description.AccessBinded)
            {
                string bindId = inventoryEntity.Get<IString>("bind_id").Value;
                long bindTs = inventoryEntity.Get<ILong>("bind_ts").Value;
                string bindPartyId = inventoryEntity.Get<IString>("bind_party_id").Value;
                string partyId = interactEntity.Get<IString>("party_id").Value;
                if (!string.IsNullOrEmpty(bindId)
                    && bindId != interactEntity.Id
                    && (string.IsNullOrEmpty(bindPartyId) || bindPartyId != partyId)
                    && interactEntity.Context.Timers.Now <= bindTs)
                {
                    return false;
                }
            }

            if (description.ClanLocked)
            {
                IClanRankDescription clanRank = interactEntity.Get<ISelectedModel<IClanRankDescription>>("clan_rank").Value;
                if (clanRank == null)
                {
                    return false;
                }

                if (description.CustomRanks)
                {
                    ISelectedClanRanks selectedRanks = inventoryEntity.Get<ISelectedClanRanks>(description.CustomRanksField);
                    if (!clanRank.ManageChests && !selectedRanks.Contains(clanRank))
                    {
                        return false;
                    }
                }
                else if (clanRank.Order > description.ClanRank.Order)
                {
                    return false;
                }
            }

            if (description.LockedCollection != null && !inventoryEntity.Get<IItemsCollections>("items_collections")[description.LockedCollection.Id].IsCompleted)
            {
                return false;
            }

            if (CheckLockedByTs(inventoryEntity, inventory))
            {
                return false;
            }

            if (description.BikeLocked && !interactEntity.Get<IBattleBike>("battle_bike").Unlocked)
            {
                return false;
            }

            return true;
        }

        // PORTED_RVA: 0x8ba58d4
        private bool CheckDistance(IEntity interactEntity, IEntity inventoryEntity, IInventory inventory)
        {
            Vector2D interactPosition = interactEntity.Get<ITransformModel>("t").Position;
            Vector2D inventoryPosition = inventoryEntity.Get<ITransformModel>("t").Position;
            return (interactPosition - inventoryPosition).SqrMagnitude <= inventory.Description.SqrDistance;
        }

        // PORTED_RVA: 0x8ba5c84
        public bool CheckLockedByTs(IEntity entity, IInventory inventory)
        {
            ILongDescription lockedTs = inventory.Description.LockedTs;
            if (lockedTs == null)
            {
                return false;
            }

            IDescribedLong value = entity.Get<IModels<IDescribedLong>>("longs")[lockedTs.Id];
            return value.Value < entity.Context.Timers.Now;
        }

        // PORTED_RVA: 0x8ba612c
        public bool CheckInventoryCanBeLocked()
        {
            return _lockedTs != null;
        }

        // PORTED_RVA: 0x8ba613c
        public int GetGearScore(IInventory inventory)
        {
            return (int)inventory.Keys
                .Select(key => inventory.GetSlotDescription(key))
                .Where(slotDescription => slotDescription.IsGearScore)
                .Select(slotDescription => SlotToItem(slotDescription, inventory))
                .Select(ItemToGearScore)
                .Average();
        }

        // PORTED_RVA: 0x8ba64d8
        private IInventoryItemDescription SlotToItem(ISlotDescription slotDescription, IInventory inventory)
        {
            if (inventory.IsEmpty(slotDescription.Id))
            {
                return null;
            }

            return inventory.GetSlot(slotDescription.Id).ItemDescription;
        }

        // PORTED_RVA: 0x8ba6748
        private int ItemToGearScore(IInventoryItemDescription itemDescription)
        {
            return itemDescription == null ? 0 : itemDescription.GearScore;
        }
    }
}
