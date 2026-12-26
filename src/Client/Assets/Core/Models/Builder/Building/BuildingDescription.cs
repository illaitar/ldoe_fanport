// PORTED_CLASS: Assets.Core.Models.Builder.Building.BuildingDescription
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building.BuildingCommunications.Description;
using Assets.Core.Models.Builder.Building.ServerIntegration;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Resources.Description;
using Assets.Core.Models.Tuple;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class BuildingDescription : TypedDescription, IBuildingDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly KeyValuePair<string, object>[] _defaultInitNodeEntries;

        // PORTED_RVA: 0x5ee6038
        public string CountTag { get; }

        // PORTED_RVA: 0x5ee6040
        public IAmount Health { get; }

        // PORTED_RVA: 0x5ee6048
        public float Radius { get; }

        // PORTED_RVA: 0x5ee6050
        public float Power { get; }

        // PORTED_RVA: 0x5ee6058
        public IPrice BuildPrice { get; }

        // PORTED_RVA: 0x5ee6060
        public IRequirement BuildRequirement { get; }

        // PORTED_RVA: 0x5ee6068
        public IRequirement RemoveRequirement { get; }

        // PORTED_RVA: 0x5ee6070
        public IRequirement DisassembleRequirement { get; }

        // PORTED_RVA: 0x5ee6078
        public IRequirement MaxBuildingsOnLocationRequirement { get; }

        // PORTED_RVA: 0x5ee6080
        public IRequirement RoomRequirement { get; }

        // PORTED_RVA: 0x5ee6088
        public IRequirement MoveRequirement { get; }

        // PORTED_RVA: 0x5ee6090
        public IReward BuildReward { get; }

        // PORTED_RVA: 0x5ee6098
        public IReward BrokeReward { get; }

        // PORTED_RVA: 0x5ee60a0
        public IReward RemoveReward { get; }

        // PORTED_RVA: 0x5ee60a8
        public IReward SiegeReward { get; }

        // PORTED_RVA: 0x5ee60b0
        public bool ReturnStackOnRemove { get; }

        // PORTED_RVA: 0x5ee60b8
        public DestructToolsDescription DestructTools { get; }

        // PORTED_RVA: 0x5ee60c0
        public Dictionary<string, CustomTuple<float, float>> SiegeTimeOffsets { get; }

        // PORTED_RVA: 0x5ee60c8
        public HashSet<string> DamageAvatars { get; }

        // PORTED_RVA: 0x5ee60d0
        public IRequirement DamageRequirement { get; }

        // PORTED_RVA: 0x5ee60d8
        public IRequirement AggroRequirement { get; }

        // PORTED_RVA: 0x5ee60e0
        public IServerBuildingAdapter ServerBuildingAdapter { get; }

        // PORTED_RVA: 0x5ee60e8
        public ICommunicationsBuildingDescription CommunicationsDescription { get; }

        // PORTED_RVA: 0x5ee60f0
        public string UpgraderId { get; }

        // PORTED_RVA: 0x5ee60f8
        public Descriptions<IResourceDescription> Resources { get; }

        // PORTED_RVA: 0x5ee6100
        public string InfoDialogId { get; }

        // PORTED_RVA: 0x5ee6108
        public BuildingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ServerBuildingAdapter = VoidServerAdapter.Instance;
            CountTag = descrNode.GetString("count_tag", Id);
            Health = BuildTypedDescription<IAmount>(descrNode.GetValue("health", (object)0));
            Radius = descrNode.GetFloat("radius", 1f);
            Power = descrNode.GetFloat("power", 0f);
            BuildPrice = BuildTypedDescription<IPrice>(descrNode.TryGetNode("build_price"));
            BuildRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("build_requirement"));
            RemoveRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("remove_requirement"));
            DisassembleRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("disassemble_requirement"));
            MaxBuildingsOnLocationRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("max_buildings_on_location_requirement", Consts.FalseRequirementNode));
            RoomRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("room_requirement"));
            MoveRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("move_requirement"));
            BuildReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("build_reward"));
            BrokeReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("broke_reward"));
            RemoveReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("remove_reward"));
            SiegeReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("siege_reward"));
            ReturnStackOnRemove = descrNode.GetBool("return_stack_on_remove", true);
            UpgraderId = descrNode.GetString("upgrader_id", string.Empty);
            InfoDialogId = descrNode.GetString("info_dialog_id", string.Empty);
            DestructTools = new DestructToolsDescription(descrNode.GetValue("destruct_tools", null));
            SiegeTimeOffsets = new Descriptions<CustomTuple<float, float>>();
            IDictionary<string, object> siegeOffsetsNode = descrNode.TryGetNode("siege_time_offsets");
            foreach (string key in siegeOffsetsNode.Keys)
            {
                List<float> list = siegeOffsetsNode.GetFloatList(key);
                SiegeTimeOffsets[key] = new CustomTuple<float, float>(list[0], list[1]);
            }

            DamageAvatars = descrNode.GetHashSetString("damage_avatars");
            DamageRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("damage_requirement"), Consts.FalseRequirementNode);
            AggroRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("aggro_requirement", Consts.TrueRequirementNode));
            CommunicationsDescription = BuildCommunicationsDescription(descrNode.TryGetNode("communications"));
            IDictionary<string, object> serverAdapterNode = descrNode.TryGetNode("server_adapter");
            if (serverAdapterNode.Count != 0)
            {
                ServerBuildingAdapter = BuildServerAdapter(serverAdapterNode);
            }

            _defaultInitNodeEntries = RawNodeSnapshot.Snapshot(descrNode.TryGetNode("default_init_node"));
            Resources = CreateTypedDescriptions<IResourceDescription>(descrNode.TryGetNode("resources"));
        }

        // PORTED_RVA: 0x5ee7460
        private ICommunicationsBuildingDescription BuildCommunicationsDescription(IDictionary<string, object> communicationsNode)
        {
            if (communicationsNode.Count != 0)
            {
                return new CommunicationsBuildingDescription(communicationsNode);
            }

            return VoidCommunicationsBuildingDescription.Instance;
        }

        // PORTED_RVA: 0x5ee7544
        private IServerBuildingAdapter BuildServerAdapter(IDictionary<string, object> serverIntegratorNode)
        {
            if (serverIntegratorNode.GetString("type", string.Empty) == "simple")
            {
                return new ServerBuildingAdapter(serverIntegratorNode);
            }

            return VoidServerAdapter.Instance;
        }

        // PORTED_RVA: 0x5ee78a4
        public string GetNotEnoughStackId(GameManager manager)
        {
            InventoryStacksPrice inventoryStacksPrice = (InventoryStacksPrice)BuildPrice;
            IEnumerable<CommonInventoriesContext> inventories = inventoryStacksPrice.GetInventories(manager.Player);
            foreach (KeyValuePair<string, IntPrivate> pair in inventoryStacksPrice.Stacks)
            {
                int needAmount = pair.Value.GetValue();
                int count = 0;
                foreach (CommonInventoriesContext inventoryContext in inventories)
                {
                    count += inventoryContext.Inventories.GetStackAmount(pair.Key);
                }

                if (count < needAmount)
                {
                    return pair.Key;
                }
            }

            return string.Empty;
        }

        // PORTED_RVA: 0x5ee7f2c
        public IDictionary<string, object> GetDefaultInitNode()
        {
            int count = _defaultInitNodeEntries != null ? _defaultInitNodeEntries.Length : 0;
            Dictionary<string, object> result = count > 0
                ? new Dictionary<string, object>(count, StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            if (_defaultInitNodeEntries != null && _defaultInitNodeEntries.Length > 0)
            {
                for (int i = 0; i < _defaultInitNodeEntries.Length; i++)
                {
                    KeyValuePair<string, object> entry = _defaultInitNodeEntries[i];
                    result[entry.Key] = entry.Value;
                }
            }

            return result;
        }
    }
}
