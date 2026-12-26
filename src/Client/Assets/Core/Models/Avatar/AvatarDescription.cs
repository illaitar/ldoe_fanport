// PORTED_CLASS: Assets.Core.Models.Avatar.AvatarDescription
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Resources.Description;
using Assets.Core.Models.Tool;
using Assets.Core.Models.Weapon;
using Client.Models.References;
using Client.Models.Resources.Behaviour;
using Extensions;
using UnityEngine.AI;

namespace Assets.Core.Models.Avatar
{
    public class AvatarDescription : Description.Description
    {
        // PORTED_RVA: 0x5f3a0dc
        public IBehaviourDescription Behaviour { get; }

        // PORTED_RVA: 0x5f3a0e4
        public WeaponDescription DefaultWeapon { get; }

        // PORTED_RVA: 0x5f3a0ec
        public ToolDescription DefaultTool { get; }

        // PORTED_RVA: 0x5f3a0f4
        public float MoveSpeed { get; }

        // PORTED_RVA: 0x5f3a0fc
        public Descriptions<IResourceDescription> StatDescriptions { get; }

        // PORTED_RVA: 0x5f3a104
        public IDictionary<string, IAmount> Stats { get; }

        // PORTED_RVA: 0x5f3a10c
        public IDictionary<string, List<IStatBehaviourDescription>> OverrideStatsBehaviours { get; }

        // PORTED_RVA: 0x5f3a114
        public IDictionary<string, IAmount> StatCriticals { get; }

        // PORTED_RVA: 0x5f3a11c
        public IDictionary<string, IAmount> StatDamage { get; }

        // PORTED_RVA: 0x5f3a124
        public string InventoryId { get; }

        // PORTED_RVA: 0x5f3a12c
        public string EquipId { get; }

        // PORTED_RVA: 0x5f3a134
        public HashSet<string> DisableDropEquip { get; }

        // PORTED_RVA: 0x5f3a13c
        public string DragBoxId { get; }

        // PORTED_RVA: 0x5f3a144
        public string DeadInventoryId { get; }

        // PORTED_RVA: 0x5f3a14c
        public List<AvatarInventoryItemDescription> EquipItems { get; }

        // PORTED_RVA: 0x5f3a154
        public List<AvatarInventoryItemDescription> InventoryItems { get; }

        // PORTED_RVA: 0x5f3a15c
        public IReward AttackReward { get; }

        // PORTED_RVA: 0x5f3a164
        public IReward TakeDamageReward { get; }

        // PORTED_RVA: 0x5f3a16c
        public IReward PlayerKillReward { get; }

        // PORTED_RVA: 0x5f3a174
        public bool AnyDeathIsPlayerKill { get; }

        // PORTED_RVA: 0x5f3a17c
        public IReward DeathReward { get; }

        // PORTED_RVA: 0x5f3a184
        public IReward CreationReward { get; }

        // PORTED_RVA: 0x5f3a18c
        public IReward PreCreationReward { get; }

        // PORTED_RVA: 0x5f3a194
        public IReward InitOnLocationReward { get; }

        // PORTED_RVA: 0x5f3a19c
        public HashSet<string> Tags { get; }

        // PORTED_RVA: 0x5f3a1a4
        public int AreaMask { get; }

        // PORTED_RVA: 0x5f3a1ac
        public bool IsRevive { get; }

        // PORTED_RVA: 0x5f3a1b4
        public string LocationObjectId { get; }

        // PORTED_RVA: 0x5f3a1bc
        public bool IsSupportNPC { get; }

        // PORTED_RVA: 0x5f3a1c4
        public float WaitDissolveTime { get; }

        // PORTED_RVA: 0x5f3a1cc
        public float DissolveTime { get; }

        // PORTED_RVA: 0x5f3a1d4
        public bool ForceDisappear { get; }

        // PORTED_RVA: 0x5f3a1dc
        public string SizeType { get; }

        // PORTED_RVA: 0x5f3a1e4
        public bool UseSkins { get; }

        // PORTED_RVA: 0x5f3a1ec
        public HashSet<string> BeforeDeathResolvers { get; }

        // PORTED_RVA: 0x5f3a1f4
        public string TraceDescriptionId { get; }

        // PORTED_RVA: 0x5f3a1fc
        public int TraceDescriptionIntId { get; }

        // PORTED_RVA: 0x5f3a204
        public AvatarDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Behaviour = BuildTypedDescription<IBehaviourDescription>("behaviour", descrNode.GetNode("behaviour"));
            DefaultWeapon = References.Instance.Weapons[descrNode.GetString("default_weapon", string.Empty)];
            DefaultTool = References.Instance.Tools[descrNode.GetString("default_tool", string.Empty)];
            MoveSpeed = descrNode.GetFloat("move_speed", 0f);
            AreaMask = ParseAreaMask(descrNode);
            StatDescriptions = CreateTypedDescriptions<IResourceDescription>(descrNode.TryGetNode("stat_descriptions"));

            Stats = new Dictionary<string, IAmount>();
            IDictionary<string, object> statsNode = descrNode.GetNode("stats");
            foreach (string key in statsNode.Keys)
            {
                Stats.Add(key, BuildTypedDescription<IAmount>(new object[] { statsNode.GetValue(key, 0) }));
            }

            OverrideStatsBehaviours = new Dictionary<string, List<IStatBehaviourDescription>>();
            IDictionary<string, object> overrideBehavioursNode = descrNode.TryGetNode("override_stats_behaviours");
            foreach (KeyValuePair<string, object> pair in overrideBehavioursNode)
            {
                List<IStatBehaviourDescription> list = new List<IStatBehaviourDescription>();
                foreach (object item in (IEnumerable)pair.Value)
                {
                    IDictionary<string, object> itemNode = (IDictionary<string, object>)item;
                    list.Add(BuildTypedDescription<IStatBehaviourDescription>(itemNode));
                }
                OverrideStatsBehaviours[pair.Key] = list;
            }

            StatCriticals = new Dictionary<string, IAmount>();
            IDictionary<string, object> statCriticalsNode = descrNode.TryGetNode("stat_criticals");
            foreach (string key in statCriticalsNode.Keys)
            {
                StatCriticals.Add(key, BuildTypedDescription<IAmount>(new object[] { statCriticalsNode.GetValue(key, 0) }));
            }

            StatDamage = new Dictionary<string, IAmount>();
            IDictionary<string, object> statDamageNode = descrNode.TryGetNode("stat_damage");
            foreach (string key in statDamageNode.Keys)
            {
                StatDamage.Add(key, BuildTypedDescription<IAmount>(new object[] { statDamageNode.GetValue(key, 0) }));
            }

            InventoryId = descrNode.GetString("inventory", string.Empty);
            EquipId = descrNode.GetString("equip", string.Empty);
            DragBoxId = descrNode.GetString("drag_box", string.Empty);
            DeadInventoryId = descrNode.GetString("dead_inventory", string.Empty);
            DisableDropEquip = new HashSet<string>(descrNode.GetStringList("disable_drop_equip"));
            EquipItems = new List<AvatarInventoryItemDescription>(
                descrNode.GetObjectList("equip_items").Select(equipItem => new AvatarInventoryItemDescription((IList<object>)equipItem)));
            InventoryItems = new List<AvatarInventoryItemDescription>(
                descrNode.GetObjectList("inventory_items").Select(inventoryItem => new AvatarInventoryItemDescription((IList<object>)inventoryItem)));
            AttackReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("attack_reward"));
            TakeDamageReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("take_damage_reward"));
            PlayerKillReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("kill_reward"));
            AnyDeathIsPlayerKill = descrNode.GetBool("any_death_is_player_kill", false);
            DeathReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("death_reward"));
            CreationReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("creation_reward"));
            PreCreationReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("pre_creation_reward"));
            InitOnLocationReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("init_on_location_reward"));
            Tags = new HashSet<string>(descrNode.GetStringList("tags"));
            IsRevive = descrNode.GetBool("is_revive", false);
            LocationObjectId = descrNode.GetString("location_object_id", "default");
            IsSupportNPC = descrNode.GetBool("is_support_npc", false);
            WaitDissolveTime = descrNode.GetFloat("wait_dissolve_time", 5f);
            DissolveTime = descrNode.GetFloat("dissolve_time", 2f);
            ForceDisappear = descrNode.GetBool("force_disappear", false);
            SizeType = descrNode.GetString("size_type", "small");
            UseSkins = descrNode.GetBool("use_skins", false);
            BeforeDeathResolvers = descrNode.GetHashSetString("before_death_resolvers");
            TraceDescriptionId = descrNode.GetString("trace_description_id", "default");
            TraceDescriptionIntId = HashCode.Combine(TraceDescriptionId);
        }

        // PORTED_RVA: 0x5f3c2d4
        private int ParseAreaMask(IDictionary<string, object> descrNode)
        {
            if (!descrNode.ContainsKey("nav_mesh_areas"))
            {
                return 21;
            }
            int mask = 0;
            foreach (string areaName in descrNode.GetStringList("nav_mesh_areas"))
            {
                int area = NavMesh.GetAreaFromName(areaName);
                if (area >= 0)
                {
                    mask |= 1 << area;
                }
            }
            return mask != 0 ? mask : 21;
        }
    }
}
