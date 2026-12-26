// PORTED_CLASS: Assets.Core.Models.Avatar.View.AvatarViewDescription
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Avatar.View
{
    public class AvatarViewDescription : Description.Description
    {
        private Dictionary<string, IRequirement> _animators = new Dictionary<string, IRequirement>();
        public readonly GenderPrefabs Prefab;
        public readonly List<GenderPrefabs> PrefabsLocation;
        public readonly GenderPrefabs PrefabAddressable;
        public readonly List<GenderPrefabs> PrefabsLocationAddressable;
        public readonly List<string> Emotions;
        public readonly string Name;
        public readonly string DeathSound;
        public readonly Dictionary<string, List<string>> GetDamage;
        public readonly string LootSound;
        public readonly List<string> AgressionSound;
        public readonly List<float> AgressionSoundTime;
        public readonly bool IsRandomName;
        public readonly bool IsBot;
        public readonly bool HideName;
        public readonly bool IsAnimal;
        public readonly bool HideHpLossNotificationsHud;
        public readonly bool HideHpGainNotificationsHud;
        public readonly List<int> MovementMode;
        private static readonly List<object> DefaultExtensionControllers;

        // PORTED_RVA: 0x5f3ce78
        public bool IsRare { get; }

        // PORTED_RVA: 0x5f3ce80
        public List<string> Phrases { get; }

        // PORTED_RVA: 0x5f3ce88
        public string DeathAnimations { get; }

        // PORTED_RVA: 0x5f3ce90
        public string UseControllerTag { get; }

        // PORTED_RVA: 0x5f3ce98
        public string AttackControllerTag { get; }

        // PORTED_RVA: 0x5f3cea0
        public string DeathControllerTag { get; }

        // PORTED_RVA: 0x5f3cea8
        public string LootIcon { get; }

        // PORTED_RVA: 0x5f3ceb0
        public Color ColorHp { get; }

        // PORTED_RVA: 0x5f3cebc
        public Color ColorHpBar { get; }

        // PORTED_RVA: 0x5f3cec8
        public IRequirement UseBattlerHpBarRequirement { get; }

        // PORTED_RVA: 0x5f3ced0
        public IRequirement RagdollIgnoreObstaclesRequirement { get; }

        // PORTED_RVA: 0x5f3ced8
        public bool AlwaysShowBattlerHpBar { get; }

        // PORTED_RVA: 0x5f3cee0
        public float BattlerHpBarOffset { get; }

        // PORTED_RVA: 0x5f3cee8
        public int WallDamage { get; }

        // PORTED_RVA: 0x5f3cef0
        public List<int> TargetBodyParts { get; }

        // PORTED_RVA: 0x5f3cef8
        public bool UseHitTransformAsDefaultBodyPart { get; }

        // PORTED_RVA: 0x5f3cf00
        public bool Breath { get; }

        // PORTED_RVA: 0x5f3cf08
        public bool UseAfterDeath { get; }

        // PORTED_RVA: 0x5f3cf10
        public bool Shake { get; }

        // PORTED_RVA: 0x5f3cf18
        public string StepSounds { get; }

        // PORTED_RVA: 0x5f3cf20
        public Dictionary<string, MorphDescriptionView> TriggerSkins { get; }

        // PORTED_RVA: 0x5f3cf28
        public IDictionary<string, object> ParamNode { get; }

        // PORTED_RVA: 0x5f3cf30
        public bool FollowDeathPoint { get; }

        // PORTED_RVA: 0x5f3cf38
        public string CharacterControllerGeneratorId { get; }

        // PORTED_RVA: 0x5f3cf40
        public List<ExtensionControllerDescription> ExtensionControllers { get; }

        // PORTED_RVA: 0x5f3cf48
        public HashSet<string> FriendIconLocations { get; }

        // PORTED_RVA: 0x5f3cf50
        public ILabel CustomMapIcon { get; }

        // PORTED_RVA: 0x5f3cf58
        public string RedEyesAddressable { get; }

        // PORTED_RVA: 0x5f3cf60
        public IRequirement LeaveTrails { get; }

        // PORTED_RVA: 0x5f3cf68
        public bool Use2DMoveBlendAnimation { get; }

        // PORTED_RVA: 0x5f3f8d0
        static AvatarViewDescription()
        {
            DefaultExtensionControllers = new List<object>
            {
                "simple_attitude",
                "hidden",
                "hidden_icon"
            };
        }

        // PORTED_RVA: 0x5f3cf70
        public AvatarViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Name = descrNode.GetString("name", string.Empty);
            Prefab = new GenderPrefabs(descrNode.TryGetNode("prefab"));
            PrefabAddressable = new GenderPrefabs(descrNode.TryGetNode("prefabs_addressables"));
            PrefabsLocation = new List<GenderPrefabs>();
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("prefabs_location"))
            {
                PrefabsLocation.Add(new GenderPrefabs(node));
            }
            PrefabsLocationAddressable = new List<GenderPrefabs>();
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("prefabs_location_addressables"))
            {
                PrefabsLocationAddressable.Add(new GenderPrefabs(node));
            }
            Emotions = descrNode.GetStringList("emotions");
            DeathAnimations = descrNode.GetString("death_animations", string.Empty);
            DeathSound = descrNode.GetString("death_sound", string.Empty);
            StepSounds = descrNode.GetString("step_sound_location", "regular_character");
            GetDamage = new Dictionary<string, List<string>>();
            IDictionary<string, object> getDamageNode = descrNode.TryGetNode("get_damage");
            GetDamage["man"] = getDamageNode.GetStringList("man");
            GetDamage["woman"] = getDamageNode.GetStringList("woman");
            LootSound = descrNode.GetString("loot_sound", string.Empty);
            LootIcon = descrNode.GetString("loot_icon", string.Empty);
            UseControllerTag = descrNode.GetString("use_controller_tag", string.Empty);
            AttackControllerTag = descrNode.GetString("attack_controller_tag", string.Empty);
            DeathControllerTag = descrNode.GetString("death_controller_tag", "character");
            AgressionSound = descrNode.GetStringList("aggression_sound");
            AgressionSoundTime = descrNode.GetFloatList("aggression_sound_time");
            IsRandomName = descrNode.GetBool("is_random_name", false);
            IsBot = descrNode.GetBool("is_bot", false);
            Shake = descrNode.GetBool("shake", false);
            HideName = descrNode.GetBool("hide_name", false);
            IsAnimal = descrNode.GetBool("is_animal", false);
            IsRare = descrNode.GetBool("is_rare", false);
            MovementMode = descrNode.GetIntList("movement_mode");
            WallDamage = descrNode.GetInt("wall_damage", 0);
            UseBattlerHpBarRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("use_battler_hp_bar_requirement", Consts.FalseRequirementNode));
            RagdollIgnoreObstaclesRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("ragdoll_ignore_obstacles_requirement", Consts.FalseRequirementNode));
            AlwaysShowBattlerHpBar = descrNode.GetBool("always_show_battler_hp_bar", false);
            BattlerHpBarOffset = descrNode.GetFloat("battler_hp_bar_offset", 1.95f);
            List<int> colorHpBar = descrNode.GetIntList("color_hp_bar");
            HideHpLossNotificationsHud = descrNode.GetBool("hide_hp_loss_notifications_hud", false);
            HideHpGainNotificationsHud = descrNode.GetBool("hide_hp_gain_notifications_hud", false);
            if (colorHpBar.Count > 3)
            {
                ColorHpBar = new Color(colorHpBar[0] / 255f, colorHpBar[1] / 255f, colorHpBar[2] / 255f, 1f);
                ColorHp = new Color(colorHpBar[0] / 255f, colorHpBar[1] / 255f, colorHpBar[2] / 255f, colorHpBar[3] / 255f);
            }
            Phrases = descrNode.ContainsKey("phrases") ? descrNode.GetStringList("phrases") : new List<string>();
            TargetBodyParts = descrNode.GetIntList("target_body_parts");
            UseHitTransformAsDefaultBodyPart = descrNode.GetBool("use_hit_transform_as_default_body_part", false);
            Breath = descrNode.GetBool("breath", false);
            UseAfterDeath = descrNode.GetBool("use_after_death", true);
            TriggerSkins = new Dictionary<string, MorphDescriptionView>();
            foreach (KeyValuePair<string, object> pair in descrNode.TryGetNode("morph"))
            {
                TriggerSkins.Add(pair.Key, new MorphDescriptionView((IDictionary<string, object>)pair.Value));
            }
            FollowDeathPoint = descrNode.GetBool("follow_death_point", true);
            ExtensionControllers = new List<ExtensionControllerDescription>();
            FillExtensions(descrNode);
            ParamNode = RawNodeDetacher.DetachRawNode(descrNode.TryGetNode("params"));
            CharacterControllerGeneratorId = descrNode.GetString("character_controller_generator", "human");
            FriendIconLocations = descrNode.GetHashSetString("friend_icon_locations");
            CustomMapIcon = BuildTypedDescription<ILabel>(new object[] { descrNode.GetValue<object>("custom_minimap_icon") });
            RedEyesAddressable = descrNode.GetString("red_eyes_addressable", "prefab_RedEyeTrails");
            if (descrNode.ContainsKey("animator"))
            {
                IList<IDictionary<string, object>> animatorNodes = descrNode.GetNodeList("animator");
                _animators = new Dictionary<string, IRequirement>(animatorNodes.Count);
                foreach (IDictionary<string, object> animatorNode in animatorNodes)
                {
                    string addressable = animatorNode.GetString("addressable", string.Empty);
                    IDictionary<string, object> reqNode = animatorNode.TryGetNode("requirement");
                    _animators.Add(addressable, BuildTypedDescription<IRequirement>(reqNode));
                }
            }
            LeaveTrails = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("leave_trails"));
            Use2DMoveBlendAnimation = descrNode.GetBool("use_2d_move_blend_animation", false);
        }

        // PORTED_RVA: 0x5f3f4b0
        private void DebugAddressables()
        {
            foreach (GenderPrefabs prefabs in PrefabsLocationAddressable)
            {
                foreach (string prefab in prefabs)
                {
                }
            }
        }

        // PORTED_RVA: 0x5f3f000
        private void FillExtensions(IDictionary<string, object> descrNode)
        {
            foreach (object obj in descrNode.GetObjectList("extension_controllers", DefaultExtensionControllers))
            {
                if (!(obj is IDictionary<string, object> dict))
                {
                    dict = new Dictionary<string, object>
                    {
                        { "type", obj.ToString() }
                    };
                }
                ExtensionControllers.Add(BuildTypedDescription<ExtensionControllerDescription>(dict.GetString("type", string.Empty), dict));
            }
        }

        // PORTED_RVA: 0x5f3f6d8
        public string GetAnimatorId(IEntity entity)
        {
            foreach (KeyValuePair<string, IRequirement> pair in _animators)
            {
                if (pair.Value.Check(entity, null))
                {
                    return pair.Key;
                }
            }
            return string.Empty;
        }
    }
}
