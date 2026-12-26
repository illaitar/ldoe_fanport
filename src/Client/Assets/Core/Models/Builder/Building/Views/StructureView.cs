// PORTED_CLASS: Assets.Core.Models.Builder.Building.Views.StructureView
using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Builder.ChestViewState;
using Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons;
using Assets.Core.Game.Views.BlockReasons;
using Assets.Core.Models.Builder.Grade;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Users;
using Client.Models.Builder;
using Client.Models.References;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Models.Builder.Building.Views
{
    public class StructureView
    {
        private static readonly Dictionary<string, StructureType> Types;

        private readonly ViewBlockReasonDescriptionsCollection _blockReasons;
        private readonly string _builderBlockReasonTerm;

        // PORTED_RVA: 0x5ef93e0
        public string Id { get; }

        // PORTED_RVA: 0x5ef93e8
        public string Prefab { get; }

        // PORTED_RVA: 0x5ef93f0
        public string PrefabAddressable { get; }

        // PORTED_RVA: 0x5ef93f8
        public string Name { get; }

        // PORTED_RVA: 0x5ef9400
        public string Description { get; }

        // PORTED_RVA: 0x5ef9408
        public string Sprite { get; }

        // PORTED_RVA: 0x5ef9410
        // PORTED_RVA: 0x5ef9418
        public string BaseStucture { get; set; }

        // PORTED_RVA: 0x5ef9420
        public string LootTitleSprite { get; }

        // PORTED_RVA: 0x5ef9428
        public string LootSound { get; }

        // PORTED_RVA: 0x5ef9430
        public string AnalyticsTag { get; }

        // PORTED_RVA: 0x5ef9438
        public StructureType StructureType { get; }

        // PORTED_RVA: 0x5ef9440
        public ILabel NextGradeNotify { get; }

        // PORTED_RVA: 0x5ef9448
        public List<string> BuildSound { get; }

        // PORTED_RVA: 0x5ef9450
        public List<string> UpgradeSound { get; }

        // PORTED_RVA: 0x5ef9458
        public List<string> DestroySound { get; }

        // PORTED_RVA: 0x5ef9460
        public List<string> PickUpSound { get; }

        // PORTED_RVA: 0x5ef9468
        public List<string> RepairSound { get; }

        // PORTED_RVA: 0x5ef9470
        public IAmount DamageTrap { get; }

        // PORTED_RVA: 0x5ef9478
        public int Health { get; }

        // PORTED_RVA: 0x5ef9480
        public bool CanPaint { get; }

        // PORTED_RVA: 0x5ef9488
        public string UnlockSound { get; }

        // PORTED_RVA: 0x5ef9490
        public int SiegeAnimationIndex { get; }

        // PORTED_RVA: 0x5ef9498
        public float LootProgressBarScale { get; }

        // PORTED_RVA: 0x5ef94a0
        public Vector3 LootProgressBarOffset { get; }

        // PORTED_RVA: 0x5ef94ac
        public IRequirement BuilderRequirement { get; }

        // PORTED_RVA: 0x5ef94b4
        public IRequirement ShowRotateButtonRequirement { get; }

        // PORTED_RVA: 0x5ef94bc
        public IDictionary<string, string> SiegeToolsSounds { get; }

        // PORTED_RVA: 0x5ef94c4
        public HashSet<string> UseLocations { get; }

        // PORTED_RVA: 0x5ef94cc
        public bool HideByRoof { get; }

        // PORTED_RVA: 0x5ef94d4
        public bool ExtremelyHigh { get; }

        // PORTED_RVA: 0x5ef94dc
        public List<string> FxSounds { get; }

        // PORTED_RVA: 0x5ef94e4
        public string DisolveSound { get; }

        // PORTED_RVA: 0x5ef94ec
        public BuildButtons EditType { get; }

        // PORTED_RVA: 0x5ef94f4
        public HashSet<string> Tags { get; }

        // PORTED_RVA: 0x5ef94fc
        public IChestViewStateDescription ChestViewStatesDescription { get; }

        // PORTED_RVA: 0x5ef9504
        public IRequirement SelectedRequirement { get; }

        // PORTED_RVA: 0x5ef950c
        public IAmount ViewStateValue { get; }

        // PORTED_RVA: 0x5ef9514
        public string CatPlacement { get; }

        // PORTED_RVA: 0x5ef951c
        public int NumberOfRotates { get; }

        // PORTED_RVA: 0x5ef9524
        public Dictionary<ECheckBuilding, ILabel> WrongDraftReasons { get; }

        // PORTED_RVA: 0x5ef952c
        public bool SendCustomBuildAnalytics { get; }

        // PORTED_RVA: 0x5ef9534
        public IReward CustomBuildAnalyticsReward { get; }

        // PORTED_RVA: 0x5efb0a0
        static StructureView()
        {
            Types = new Dictionary<string, StructureType>
            {
                { string.Empty, StructureType.None },
                { "all", StructureType.All },
                { "foundation", StructureType.Foundation },
                { "wall", StructureType.Wall },
                { "furniture", StructureType.Furniture },
                { "wall_decor", StructureType.WallDecor }
            };
        }

        // PORTED_RVA: 0x5ef953c
        public StructureView(string id, IDictionary<string, object> node)
        {
            Id = id;
            Prefab = node.GetString("prefab", string.Empty);
            PrefabAddressable = node.GetString("prefab_bundle", string.Empty);
            Name = node.GetString("name", string.Empty);
            Description = node.GetString("description", string.Empty);
            Sprite = node.GetString("sprite", string.Empty);
            StructureType = Types[node.GetString("structure_type", string.Empty)];
            BaseStucture = node.GetString("base_stucture", string.Empty);
            LootTitleSprite = node.GetString("title_icon", string.Empty);
            LootSound = node.GetString("loot_sound", string.Empty);
            AnalyticsTag = node.GetString("analytics_tag", string.Empty);
            NextGradeNotify = FactoryManager.Factory.Build<ILabel>(node.GetValue("next_grade_notify", string.Empty));
            BuildSound = node.GetStringList("build_sounds");
            UpgradeSound = node.GetStringList("upgrade_sounds");
            DestroySound = node.GetStringList("destroy_sounds");
            PickUpSound = node.GetStringList("pick_up_sounds");
            RepairSound = node.GetStringList("repair_sounds");
            DamageTrap = FactoryManager.Factory.Build<IAmount>(node.GetValue("damage_trap", 0));
            Health = node.GetInt("health", 0);
            CanPaint = node.GetBool("can_paint", false);
            UnlockSound = node.GetString("unlock_sound", string.Empty);
            SiegeAnimationIndex = node.GetInt("siege_animation_index", 0);
            LootProgressBarScale = node.GetFloat("progress_bar_scale", 0.75f);
            LootProgressBarOffset = GetVector3(node.GetFloatList("progress_bar_offset"), new Vector3(0f, 70f, 0f));
            BuilderRequirement = BuildTypedDescription<IRequirement>(node.TryGetNode("builder_requirement"));
            SelectedRequirement = BuildTypedDescription<IRequirement>(node.TryGetNode("selected_requirement"));
            string showRotateReqId = node.GetString("show_rotate_button_requirement_id", "true_requirement");
            ShowRotateButtonRequirement = References.Instance.Requirements[showRotateReqId].Requirement;
            CatPlacement = node.GetString("cat_placement", string.Empty);
            NumberOfRotates = node.GetInt("number_of_rotates", 1);
            SiegeToolsSounds = new Dictionary<string, string>();
            IDictionary<string, object> siegeToolsSound = node.TryGetNode("siege_tools_sound");
            foreach (KeyValuePair<string, object> kvp in siegeToolsSound)
            {
                SiegeToolsSounds[kvp.Key] = kvp.Value.ToString();
            }
            UseLocations = node.GetHashSetString("use_locations");
            HideByRoof = node.GetBool("hide_by_roof", false);
            ExtremelyHigh = node.GetBool("extremely_high", false);
            FxSounds = node.GetStringList("fx_sounds");
            DisolveSound = node.GetString("disolve_sound", string.Empty);
            if (!node.ContainsKey("edit_type"))
            {
                if (StructureType == StructureType.WallDecor)
                {
                    EditType = BuildButtons.Move | BuildButtons.Delete | BuildButtons.TurnAround;
                }
                else if (StructureType == StructureType.Furniture)
                {
                    EditType = BuildButtons.Move | BuildButtons.TurnAround;
                }
                else
                {
                    EditType = BuildButtons.Move;
                }
            }
            else
            {
                EditType = (BuildButtons)Enum.Parse(typeof(BuildButtons), node.GetString("edit_type", string.Empty));
            }
            Tags = new HashSet<string>(node.GetStringList("tags"));
            if (node.ContainsKey("chest_view_states"))
            {
                IDictionary<string, object> chestViewStatesNode = node.GetNode("chest_view_states");
                ChestViewStatesDescription = FactoryManager.Factory.Build<IChestViewStateDescription>(chestViewStatesNode.GetString("type", string.Empty), chestViewStatesNode);
            }
            ViewStateValue = FactoryManager.Factory.Build<IAmount>(node.GetValue("view_state_value", 0));
            _builderBlockReasonTerm = node.GetString("builder_block_reason_term", string.Empty);
            _blockReasons = new ViewBlockReasonDescriptionsCollection(node.GetNodeList("block_reasons"));
            WrongDraftReasons = new Dictionary<ECheckBuilding, ILabel>();
            IDictionary<string, object> wrongReasons = node.TryGetNode("wrong_draft_reasons");
            foreach (KeyValuePair<string, object> kvp in wrongReasons)
            {
                if (BuilderHelper.TryConvertStringToECheckBuilding(kvp.Key, out ECheckBuilding check))
                {
                    WrongDraftReasons.Add(check, FactoryManager.Factory.Build<ILabel>(wrongReasons.GetValue<object>(kvp.Key)));
                }
            }
            SendCustomBuildAnalytics = node.GetBool("send_custom_build_analytics", false);
            CustomBuildAnalyticsReward = BuildTypedDescription<IReward>(node.TryGetNode("custom_build_analytics_reward"));
        }

        // PORTED_RVA: 0x5efad98
        public int GetStructureGrade(References references)
        {
            if (StructureType == StructureType.Wall)
            {
                IList<IGradeDescription> grades = references.BuilderWalls[BaseStucture].Grades;
                return grades.IndexOf(gradeDesc => gradeDesc.Id == Id);
            }
            if (StructureType == StructureType.Foundation)
            {
                IList<IGradeDescription> grades = references.BuilderFoundaments[BaseStucture].Grades;
                return grades.IndexOf(gradeDesc => gradeDesc.Id == Id);
            }
            return 0;
        }

        // PORTED_RVA: 0x5efafb8
        public string GetBlockReasonDescriptionLocalized(Player player)
        {
            if (_blockReasons.Count < 1)
            {
                return LocalizationManager.GetTermTranslation(_builderBlockReasonTerm, true, 0, true, false, null, null, true);
            }
            Arguments.Arguments args = new Arguments.Arguments();
            args.AddEntity("player", player);
            args.AddEntity("character", player.Character);
            IViewBlockReasonDescription best = null;
            foreach (IViewBlockReasonDescription reason in _blockReasons)
            {
                if (!reason.Check(player, args) && (best == null || best.Priority < reason.Priority))
                {
                    best = reason;
                }
            }
            return best == null ? string.Empty : best.GetReasonDescriptionLocalized(player, args);
        }

        // PORTED_RVA: 0x5efb07c
        private void DebugAddressables()
        {
        }

        // PORTED_RVA: 0x686b2c4
        private T BuildTypedDescription<T>(IDictionary<string, object> node)
        {
            return FactoryManager.Factory.Build<T>(node.GetString("type", string.Empty), node);
        }

        // PORTED_RVA: 0x5efacd4
        private Vector3 GetVector3(List<float> list, Vector3 defaultVector)
        {
            if (list.Count > 0)
            {
                return new Vector3(list[0], list[1], list[2]);
            }
            return defaultVector;
        }

        // PORTED_RVA: 0x5efb080
        public static float GetBuildingAngle(int rotationIndex)
        {
            switch (rotationIndex)
            {
                case 1:
                    return 90f;
                case 2:
                    return 180f;
                case 3:
                    return 270f;
                default:
                    return 0f;
            }
        }
    }
}
