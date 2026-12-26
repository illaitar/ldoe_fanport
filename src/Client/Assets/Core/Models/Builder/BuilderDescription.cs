// PORTED_CLASS: Assets.Core.Models.Builder.BuilderDescription
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.Builder.BuilderInitializers;
using Assets.Core.Models.Builder.Rooms;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Client.Models.Builder;
using Client.Models.References;
using Core.Models.Builder;
using Extensions;
using Models.Model.PrimitiveBuilder.Descriptions;

namespace Assets.Core.Models.Builder
{
    public class BuilderDescription : TypedDescription
    {
        // PORTED_RVA: 0x5e70fd0
        public bool RoomsEnable { get; }
        // PORTED_RVA: 0x5e70fd8
        public string DefaultFoundation { get; }
        // PORTED_RVA: 0x5e70fe0
        public string BuilderGridType { get; }
        // PORTED_RVA: 0x5e70fe8
        public GridHeightDescription BuilderTabAndSectionToGridHeight { get; }
        // PORTED_RVA: 0x5e70ff0
        public IDictionary<BuildingType, IBuilderBuildingsInitializerDescription> BuildingsInitializers { get; } = new Dictionary<BuildingType, IBuilderBuildingsInitializerDescription>(6);
        // PORTED_RVA: 0x5e70ff8
        public Dictionary<ECheckBuilding, ILabel> WrongDraftDefaultReasons { get; }
        // PORTED_RVA: 0x5e71000
        public ILabel NextGradeNotify { get; }
        // PORTED_RVA: 0x5e71008
        public string AnalyticsCategoryForBuild { get; }
        // PORTED_RVA: 0x5e71010
        public string AnalyticsCategoryForUpgrade { get; }
        // PORTED_RVA: 0x5e71018
        public IRequirement ShowRoofMinimapIconRequirement { get; }
        // PORTED_RVA: 0x5e71020
        public bool WallsAndFoundationsCanBePickUp { get; }
        // PORTED_RVA: 0x5e71028
        public bool SendDestroyBuildingAnalytics { get; }
        // PORTED_RVA: 0x5e71030
        public bool DisableBuilder { get; }
        // PORTED_RVA: 0x5e71038
        public string BuilderGridId { get; }

        // PORTED_RVA: 0x5e71040
        public BuilderDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DisableBuilder = descrNode.GetBool("disable_builder", false);
            RoomsEnable = descrNode.GetBool("rooms_enable", false);
            DefaultFoundation = descrNode.GetString("default_foundation", "default");
            BuilderGridType = descrNode.GetString("builder_grid_type", string.Empty);
            BuilderTabAndSectionToGridHeight = new GridHeightDescription(string.Empty, descrNode.TryGetNode("builder_tab_and_section_to_grid_height"));
            BuildBuildingsInitializers(descrNode.TryGetNode("buildings_initializers"));
            NextGradeNotify = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue("next_grade_notify", string.Empty));
            AnalyticsCategoryForBuild = descrNode.GetString("analytics_category_for_build", "builder");
            AnalyticsCategoryForUpgrade = descrNode.GetString("analytics_category_for_upgrade", "furniture_upgrade");
            ShowRoofMinimapIconRequirement = Description.Description.BuildTypedDescription<IRequirement>(descrNode.TryGetNode("show_roof_minimap_icon_requirement", Consts.TrueRequirementNode));
            WallsAndFoundationsCanBePickUp = descrNode.GetBool("walls_and_foundations_can_be_pick_up", true);
            SendDestroyBuildingAnalytics = descrNode.GetBool("send_destroy_building_analytics", true);
            WrongDraftDefaultReasons = new Dictionary<ECheckBuilding, ILabel>();
            IDictionary<string, object> wrongReasons = descrNode.TryGetNode("wrong_draft_default_reasons");
            foreach (KeyValuePair<string, object> kvp in wrongReasons)
            {
                if (BuilderHelper.TryConvertStringToECheckBuilding(kvp.Key, out ECheckBuilding check))
                {
                    WrongDraftDefaultReasons.Add(check, FactoryManager.Factory.Build<ILabel>(wrongReasons.GetValue<object>(kvp.Key)));
                }
            }
            BuilderGridId = descrNode.GetString("builder_grid_id", null);
        }

        // PORTED_RVA: 0x5e7197c
        private void BuildBuildingsInitializers(IDictionary<string, object> descrNode)
        {
            BuildingsInitializers[BuildingType.Foundation] = BuildInitializer<IGradableBuildingsInitializerDescription>(descrNode.TryGetNode("foundation"), BuildingType.Foundation);
            BuildingsInitializers[BuildingType.Wall] = BuildInitializer<IGradableBuildingsInitializerDescription>(descrNode.TryGetNode("wall"), BuildingType.Wall);
            BuildingsInitializers[BuildingType.Furniture] = BuildInitializer<IBuilderBuildingsInitializerDescription>(descrNode.TryGetNode("furniture"), BuildingType.Furniture);
            BuildingsInitializers[BuildingType.Pipes] = BuildInitializer<IPipesBuildingsInitializerDescription>(descrNode.TryGetNode("pipes"), BuildingType.Pipes);
            BuildingsInitializers[BuildingType.Wires] = BuildInitializer<IPipesBuildingsInitializerDescription>(descrNode.TryGetNode("wires"), BuildingType.Wires);
            BuildingsInitializers[BuildingType.WallDecor] = BuildInitializer<IBuilderBuildingsInitializerDescription>(descrNode.TryGetNode("wall_decors"), BuildingType.WallDecor);
        }

        // PORTED_RVA: 0x65c1fe0
        private T BuildInitializer<T>(IDictionary<string, object> descrNode, BuildingType buildType)
            where T : IBuilderBuildingsInitializerDescription
        {
            string type = descrNode.GetString("type", string.Empty);
            return FactoryManager.Factory.Build<T>(type, buildType.ToString(), descrNode, buildType);
        }

        // PORTED_RVA: 0x5e71e04
        public IRoomsModel BuildRoomsModel(EntityContext context, References references, LocationModel locationModel)
        {
            if (RoomsEnable)
            {
                return new RoomsModel(context, references, locationModel);
            }
            return VoidRoomsModel.Instance;
        }
    }
}
