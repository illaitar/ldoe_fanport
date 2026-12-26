// PORTED_CLASS: Models.Model.PrimitiveBuilder.Descriptions.PrimitiveBuildingDescription
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Ecs.Entity;
using Models.Enum;
using Models.Model.PrimitiveBuilder.Grades;
using Models.Prices;
using Models.Rewards;

namespace Models.Model.PrimitiveBuilder.Descriptions
{
    public abstract class PrimitiveBuildingDescription : Identified
    {
        public static readonly PrimitiveBuildingDescription NewBaseFoundations;
        public static readonly PrimitiveBuildingDescription Barracks;
        public static readonly PrimitiveBuildingDescription CommandCenter;
        public static readonly PrimitiveBuildingDescription NewBaseWall;
        public static readonly PrimitiveBuildingDescription Garage;
        public static readonly PrimitiveBuildingDescription MinivanCollection;
        public static readonly PrimitiveBuildingDescription StorehouseMainObject;
        public static readonly PrimitiveBuildingDescription StorehousePallet1;
        public static readonly PrimitiveBuildingDescription StorehousePallet2;
        public static readonly PrimitiveBuildingDescription StorehouseDecorCart;
        public static readonly PrimitiveBuildingDescription StorehouseDecorBarrels;
        public static readonly PrimitiveBuildingDescription StorehouseShelving1;
        public static readonly PrimitiveBuildingDescription StorehouseDecorFan;
        public static readonly PrimitiveBuildingDescription StorehouseDecorWeigher;
        public static readonly PrimitiveBuildingDescription StorehouseDecorCistern;
        public static readonly PrimitiveBuildingDescription WoodworkingMainObject;
        public static readonly PrimitiveBuildingDescription WoodworkingWorkbenchSawmill;
        public static readonly PrimitiveBuildingDescription WoodworkingDecorPlankHolder;
        public static readonly PrimitiveBuildingDescription WoodworkingWorkbenchGrinder;
        public static readonly PrimitiveBuildingDescription WoodworkingDecorBench;
        public static readonly PrimitiveBuildingDescription WoodworkingWorkbenchPress;
        public static readonly PrimitiveBuildingDescription WoodworkingDecorWoodDryer;
        public static readonly PrimitiveBuildingDescription FoundryMainObject;
        public static readonly PrimitiveBuildingDescription FoundryWorkbenchCasting;
        public static readonly PrimitiveBuildingDescription FoundryDecorAnvil;
        public static readonly PrimitiveBuildingDescription FoundryWorkbenchDrawing;
        public static readonly PrimitiveBuildingDescription FoundryDecorGrindstone;
        public static readonly PrimitiveBuildingDescription FoundryWorkbenchRolling;
        public static readonly PrimitiveBuildingDescription FoundryDecorCooler;
        public static readonly PrimitiveBuildingDescription FoundryWorkbenchLingering;
        public static readonly PrimitiveBuildingDescription AssemblyMainObject;
        public static readonly PrimitiveBuildingDescription AssemblyWorkbenchAssembly;
        public static readonly PrimitiveBuildingDescription AssemblyDecorPartsBox;
        public static readonly PrimitiveBuildingDescription AssemblyWorkbenchMolding;
        public static readonly PrimitiveBuildingDescription AssemblyDecorVise;
        public static readonly PrimitiveBuildingDescription AssemblyWorkbenchPipeRolling;
        public static readonly PrimitiveBuildingDescription AssemblyWorkbenchWelding;
        public static readonly PrimitiveBuildingDescription AssemblyDecorHydraulicPress;
        public static readonly PrimitiveBuildingDescription WorkshopMainObject;
        public static readonly PrimitiveBuildingDescription WorkshopWorkbenchMontage;
        public static readonly PrimitiveBuildingDescription WorkshopDecorWireHolder;
        public static readonly PrimitiveBuildingDescription WorkshopWorkbenchMilling;
        public static readonly PrimitiveBuildingDescription WorkshopDecorTransformer;
        public static readonly PrimitiveBuildingDescription WorkshopWorkbenchLathe;
        public static readonly PrimitiveBuildingDescription WorkshopDecorSink;
        public static readonly PrimitiveBuildingDescription WorkshopWorkbenchElectronics;
        public static readonly PrimitiveBuildingDescription SupplyFoodField1;
        public static readonly PrimitiveBuildingDescription SupplyFoodField2;
        public static readonly PrimitiveBuildingDescription SupplyFoodField3;
        public static readonly PrimitiveBuildingDescription SupplyElectricityGenerator1;
        public static readonly PrimitiveBuildingDescription SupplyElectricityGenerator2;
        public static readonly PrimitiveBuildingDescription SupplyWaterPump1;
        public static readonly PrimitiveBuildingDescription SaplingPine;
        public static readonly PrimitiveBuildingDescription SaplingOak;
        public static readonly PrimitiveBuildingDescription SaplingSakura;
        public static readonly PrimitiveBuildingDescription FurnitureDecorationSpirea;
        public static readonly PrimitiveBuildingDescription FurnitureDecorationHedge;
        public static readonly PrimitiveBuildingDescription Transformer;
        public static readonly PrimitiveBuildingDescription NewBaseSupplyWater;
        public static readonly PrimitiveBuildingDescription NewBaseSimpleWalls;
        public static readonly PrimitiveBuildingDescription NewBaseDoorWalls;
        public static readonly PrimitiveBuildingDescription NewBaseWindowWalls;
        public static readonly PrimitiveBuildingDescription NewBaseSupplyElectricity;
        private static Enum<PrimitiveBuildingDescription> _enum;

        private ISyncPrice BuildPrice { get; }
        private PrimitiveBuildingGrade[] Grades { get; }
        private ISyncReward DisassembleReward { get; }

        // PORTED_RVA: 0x8b7515c
        public static IEnum<PrimitiveBuildingDescription> Enum => GetEnum();

        public abstract BuildingType BuildingType { get; }

        // PORTED_RVA: 0x8b79a04
        public bool Prebuilt { get; }

        // PORTED_RVA: 0x8b79a0c
        public ValueTuple<int, int> Size { get; }

        // PORTED_RVA: 0x8b79a14
        public bool CanMoveToStash { get; }

        // PORTED_RVA: 0x8b79cbc
        static PrimitiveBuildingDescription()
        {
            NewBaseFoundations = new PrimitiveFoundationDescription("new_base_foundations", false, new EmptyPrice(), EmptyReward.Instance, (1, 1), new[] { new PrimitiveBuildingGrade(new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_frame", 5), new ResourcePrice("new_base_slate", 5), new ResourcePrice("new_base_pine_parts", 5), new ResourcePrice("new_base_screws", 5) }), null, new EmptyPrice()), new PrimitiveBuildingGrade(new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_rubble", 5), new ResourcePrice("new_base_oak_frame", 5), new ResourcePrice("new_base_iron_parts", 5), new ResourcePrice("new_base_iron_sheet", 5) }), new CompositeReward(new ISyncReward[] { new ResourceReward("new_base_pine_frame", 3), new ResourceReward("new_base_slate", 3), new ResourceReward("new_base_pine_parts", 3), new ResourceReward("new_base_screws", 3) }), new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_frame", 5), new ResourcePrice("new_base_slate", 5), new ResourcePrice("new_base_pine_parts", 5), new ResourcePrice("new_base_screws", 5) })), new PrimitiveBuildingGrade(new EmptyPrice(), new CompositeReward(new ISyncReward[] { new ResourceReward("new_base_rubble", 3), new ResourceReward("new_base_oak_frame", 3), new ResourceReward("new_base_iron_parts", 3), new ResourceReward("new_base_iron_sheet", 3) }), new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_rubble", 5), new ResourcePrice("new_base_oak_frame", 5), new ResourcePrice("new_base_iron_parts", 5), new ResourcePrice("new_base_iron_sheet", 5), new ResourcePrice("new_base_slate", 5), new ResourcePrice("new_base_pine_parts", 5), new ResourcePrice("new_base_pine_frame", 5), new ResourcePrice("new_base_screws", 5) })) }, true);
            Barracks = new PrimitiveFurnitureDescription("barracks", true, new EmptyPrice(), EmptyReward.Instance, (2, 2), new[] { new PrimitiveBuildingGrade(new ResourcePrice("new_base_screws", 10), null, null), new PrimitiveBuildingGrade(new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_frame", 20), new ResourcePrice("new_base_iron_billet", 30), new ResourcePrice("new_base_sawdust", 40), new ResourcePrice("new_base_screws", 20), new ResourcePrice("new_base_pulley", 20) }), null, null), new PrimitiveBuildingGrade(new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_chipboard", 40), new ResourcePrice("new_base_iron_sheet", 30), new ResourcePrice("new_base_sawdust", 80), new ResourcePrice("new_base_aluminium_cable", 20), new ResourcePrice("new_base_pine_parts", 40), new ResourcePrice("new_base_iron_parts", 20), new ResourcePrice("new_base_pulley", 40), new ResourcePrice("new_base_screws", 60) }), null, null), new PrimitiveBuildingGrade(new ResourcePrice("new_base_screws", 0), null, null) }, true);
            CommandCenter = new PrimitiveFurnitureDescription("command_center", true, new EmptyPrice(), EmptyReward.Instance, (2, 2), new[] { new PrimitiveBuildingGrade(new ResourcePrice("new_base_antenna", 2), null, null), new PrimitiveBuildingGrade(new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_beam", 40), new ResourcePrice("new_base_iron_billet", 20), new ResourcePrice("new_base_antenna", 5) }), null, null), new PrimitiveBuildingGrade(new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_frame", 40), new ResourcePrice("new_base_iron_billet", 40), new ResourcePrice("new_base_slate", 20), new ResourcePrice("new_base_aluminium_cable", 10), new ResourcePrice("new_base_pine_parts", 20), new ResourcePrice("new_base_antenna", 10), new ResourcePrice("new_base_screws", 40) }), null, null), new PrimitiveBuildingGrade(new ResourcePrice("new_base_antenna", 0), null, null) }, true);
            NewBaseWall = new PrimitiveFurnitureDescription("new_base_wall", true, new EmptyPrice(), EmptyReward.Instance, (2, 2), new[] { new PrimitiveBuildingGrade(new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_wire", 10), new ResourcePrice("new_base_pine_beam", 10) }), null, null), new PrimitiveBuildingGrade(new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_beam", 60), new ResourcePrice("new_base_iron_billet", 30), new ResourcePrice("new_base_iron_wire", 30) }), null, null), new PrimitiveBuildingGrade(new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_frame", 40), new ResourcePrice("new_base_iron_billet", 40), new ResourcePrice("new_base_iron_wire", 60), new ResourcePrice("new_base_aluminium_cable", 30), new ResourcePrice("new_base_screws", 40) }), null, null), new PrimitiveBuildingGrade(new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_chipboard", 60), new ResourcePrice("new_base_slate", 40), new ResourcePrice("new_base_iron_sheet", 40), new ResourcePrice("new_base_iron_parts", 60), new ResourcePrice("new_base_screws", 40), new ResourcePrice("new_base_iron_billet", 20), new ResourcePrice("new_base_aluminium_cable", 30), new ResourcePrice("new_base_iron_wire", 60), new ResourcePrice("new_base_pine_frame", 40) }), null, null), new PrimitiveBuildingGrade(new ResourcePrice("new_base_iron_wire", 0), null, null) }, true);
            Garage = new PrimitiveFurnitureDescription("garage", true, new EmptyPrice(), EmptyReward.Instance, (2, 2), new[] { new PrimitiveBuildingGrade(new ResourcePrice("new_base_asbestos", 8), null, null), new PrimitiveBuildingGrade(new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_frame", 40), new ResourcePrice("new_base_iron_billet", 20), new ResourcePrice("new_base_slate", 20), new ResourcePrice("new_base_screws", 30), new ResourcePrice("new_base_hose", 10) }), null, null), new PrimitiveBuildingGrade(new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_chipboard", 40), new ResourcePrice("new_base_iron_sheet", 30), new ResourcePrice("new_base_slate", 40), new ResourcePrice("new_base_aluminium_cable", 30), new ResourcePrice("new_base_pine_parts", 60), new ResourcePrice("new_base_iron_parts", 40), new ResourcePrice("new_base_motor_oil", 20), new ResourcePrice("new_base_screws", 80) }), null, null), new PrimitiveBuildingGrade(new ResourcePrice("new_base_asbestos", 0), null, null) }, true);
            MinivanCollection = new PrimitiveFurnitureDescription("minivan_collection", true, new EmptyPrice(), EmptyReward.Instance, (2, 2), new[] { new PrimitiveBuildingGrade(new ResourcePrice("new_base_spark_plug", 4), null, null), new PrimitiveBuildingGrade(new ResourcePrice("new_base_spark_plug", 5), null, null), new PrimitiveBuildingGrade(new ResourcePrice("new_base_spark_plug", 5), null, null), new PrimitiveBuildingGrade(new ResourcePrice("new_base_spark_plug", 5), null, null), new PrimitiveBuildingGrade(new ResourcePrice("new_base_spark_plug", 5), null, null), new PrimitiveBuildingGrade(new ResourcePrice("new_base_spark_plug", 0), null, null) }, true);
            StorehouseMainObject = new PrimitiveFurnitureDescription("new_base_storehouse_main_object", false, new EmptyPrice(), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            StorehousePallet1 = new PrimitiveFurnitureDescription("new_base_storehouse_pallet_1", false, new EmptyPrice(), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            StorehousePallet2 = new PrimitiveFurnitureDescription("new_base_storehouse_pallet_2", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_parts", 20), new ResourcePrice("new_base_iron_sheet", 10), new ResourcePrice("new_base_pine_frame", 10) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            StorehouseDecorCart = new PrimitiveFurnitureDescription("new_base_storehouse_decor_cart", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_billet", 6), new ResourcePrice("new_base_pulley", 4) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            StorehouseDecorBarrels = new PrimitiveFurnitureDescription("new_base_storehouse_decor_barrels", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_billet", 6), new ResourcePrice("new_base_hose", 4) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            StorehouseShelving1 = new PrimitiveFurnitureDescription("new_base_storehouse_shelving_1", false, new ResourcePrice("new_base_iron_billet", 10), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            StorehouseDecorFan = new PrimitiveFurnitureDescription("new_base_storehouse_decor_fan", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_wire", 6), new ResourcePrice("new_base_aluminium_cable", 4) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            StorehouseDecorWeigher = new PrimitiveFurnitureDescription("new_base_storehouse_decor_weigher", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_billet", 6), new ResourcePrice("new_base_pine_parts", 8), new ResourcePrice("new_base_iron_sheet", 4) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            StorehouseDecorCistern = new PrimitiveFurnitureDescription("new_base_storehouse_decor_cistern", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_sheet", 6), new ResourcePrice("new_base_chipboard", 4), new ResourcePrice("new_base_iron_parts", 8), new ResourcePrice("new_base_hose", 6) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            WoodworkingMainObject = new PrimitiveFurnitureDescription("new_base_woodworking_main_object", false, new EmptyPrice(), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            WoodworkingWorkbenchSawmill = new PrimitiveFurnitureDescription("new_base_woodworking_workbench_sawmill", false, new EmptyPrice(), EmptyReward.Instance, (2, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            WoodworkingDecorPlankHolder = new PrimitiveFurnitureDescription("new_base_woodworking_decor_plank_holder", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_beam", 4), new ResourcePrice("new_base_screws", 8) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            WoodworkingWorkbenchGrinder = new PrimitiveFurnitureDescription("new_base_woodworking_workbench_grinder", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_billet", 10), new ResourcePrice("new_base_aluminium_cable", 8) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            WoodworkingDecorBench = new PrimitiveFurnitureDescription("new_base_woodworking_decor_bench", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_frame", 4), new ResourcePrice("new_base_iron_billet", 6), new ResourcePrice("new_base_pine_parts", 12) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            WoodworkingWorkbenchPress = new PrimitiveFurnitureDescription("new_base_woodworking_workbench_press", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_sheet", 12), new ResourcePrice("new_base_iron_pipe", 8), new ResourcePrice("new_base_iron_parts", 12) }), EmptyReward.Instance, (2, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            WoodworkingDecorWoodDryer = new PrimitiveFurnitureDescription("new_base_woodworking_decor_wood_dryer", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_sheet", 8), new ResourcePrice("new_base_aluminium_cable", 6), new ResourcePrice("new_base_iron_parts", 10) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            FoundryMainObject = new PrimitiveFurnitureDescription("new_base_foundry_main_object", false, new EmptyPrice(), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            FoundryWorkbenchCasting = new PrimitiveFurnitureDescription("new_base_foundry_workbench_casting", false, new ResourcePrice("new_base_pine_beam", 8), EmptyReward.Instance, (2, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            FoundryDecorAnvil = new PrimitiveFurnitureDescription("new_base_foundry_decor_anvil", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_beam", 4), new ResourcePrice("new_base_iron_billet", 12) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            FoundryWorkbenchDrawing = new PrimitiveFurnitureDescription("new_base_foundry_workbench_drawing", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_beam", 16), new ResourcePrice("new_base_iron_billet", 10), new ResourcePrice("new_base_pulley", 8) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            FoundryDecorGrindstone = new PrimitiveFurnitureDescription("new_base_foundry_decor_grindstone", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_billet", 8), new ResourcePrice("new_base_aluminium_cable", 6) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            FoundryWorkbenchRolling = new PrimitiveFurnitureDescription("new_base_foundry_workbench_rolling", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_billet", 20), new ResourcePrice("new_base_aluminium_cable", 8), new ResourcePrice("new_base_pulley", 12) }), EmptyReward.Instance, (2, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            FoundryDecorCooler = new PrimitiveFurnitureDescription("new_base_foundry_decor_cooler", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_sheet", 8), new ResourcePrice("new_base_iron_parts", 12), new ResourcePrice("new_base_motor_oil", 4), new ResourcePrice("new_base_hose", 4) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            FoundryWorkbenchLingering = new PrimitiveFurnitureDescription("new_base_foundry_workbench_lingering", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_oak_beam", 10), new ResourcePrice("new_base_iron_sheet", 10), new ResourcePrice("new_base_pulley", 16), new ResourcePrice("new_base_aluminium_cable", 12), new ResourcePrice("new_base_motor_oil", 8) }), EmptyReward.Instance, (2, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            AssemblyMainObject = new PrimitiveFurnitureDescription("new_base_assembly_main_object", false, new ResourcePrice("new_base_pine_beam", 6), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            AssemblyWorkbenchAssembly = new PrimitiveFurnitureDescription("new_base_assembly_workbench_assembly", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_beam", 10), new ResourcePrice("new_base_iron_billet", 6) }), EmptyReward.Instance, (2, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            AssemblyDecorPartsBox = new PrimitiveFurnitureDescription("new_base_assembly_decor_parts_box", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_frame", 4), new ResourcePrice("new_base_iron_billet", 4), new ResourcePrice("new_base_screws", 8) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            AssemblyWorkbenchMolding = new PrimitiveFurnitureDescription("new_base_assembly_workbench_molding", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_frame", 12), new ResourcePrice("new_base_iron_billet", 14), new ResourcePrice("new_base_aluminium_cable", 6), new ResourcePrice("new_base_pulley", 10), new ResourcePrice("new_base_pine_parts", 8) }), EmptyReward.Instance, (2, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            AssemblyDecorVise = new PrimitiveFurnitureDescription("new_base_assembly_decor_vise", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_billet", 10), new ResourcePrice("new_base_iron_wire", 8), new ResourcePrice("new_base_pulley", 6) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            AssemblyWorkbenchPipeRolling = new PrimitiveFurnitureDescription("new_base_assembly_workbench_pipe_rolling", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_frame", 16), new ResourcePrice("new_base_iron_sheet", 12), new ResourcePrice("new_base_aluminium_cable", 10) }), EmptyReward.Instance, (2, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            AssemblyWorkbenchWelding = new PrimitiveFurnitureDescription("new_base_assembly_workbench_welding", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_oak_frame", 10), new ResourcePrice("new_base_iron_sheet", 12), new ResourcePrice("new_base_iron_rod", 8), new ResourcePrice("new_base_iron_parts", 8), new ResourcePrice("new_base_aluminium_cable", 16), new ResourcePrice("new_base_copper_wire", 12) }), EmptyReward.Instance, (2, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            AssemblyDecorHydraulicPress = new PrimitiveFurnitureDescription("new_base_assembly_decor_hydraulic_press", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_frame", 4), new ResourcePrice("new_base_iron_billet", 8), new ResourcePrice("new_base_iron_parts", 8), new ResourcePrice("new_base_hose", 4), new ResourcePrice("new_base_screws", 12) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            WorkshopMainObject = new PrimitiveFurnitureDescription("new_base_workshop_main_object", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_beam", 8), new ResourcePrice("new_base_iron_billet", 8) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            WorkshopWorkbenchMontage = new PrimitiveFurnitureDescription("new_base_workshop_workbench_montage", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_frame", 8), new ResourcePrice("new_base_pulley", 8), new ResourcePrice("new_base_iron_wire", 6) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            WorkshopDecorWireHolder = new PrimitiveFurnitureDescription("new_base_workshop_decor_wire_holder", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_billet", 8), new ResourcePrice("new_base_iron_wire", 6), new ResourcePrice("new_base_pulley", 4) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            WorkshopWorkbenchMilling = new PrimitiveFurnitureDescription("new_base_workshop_workbench_milling", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_billet", 16), new ResourcePrice("new_base_aluminium_cable", 4), new ResourcePrice("new_base_pulley", 4), new ResourcePrice("new_base_iron_wire", 8) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            WorkshopDecorTransformer = new PrimitiveFurnitureDescription("new_base_workshop_decor_transformer", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_sheet", 4), new ResourcePrice("new_base_aluminium_cable", 8), new ResourcePrice("new_base_pulley", 4) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            WorkshopWorkbenchLathe = new PrimitiveFurnitureDescription("new_base_workshop_workbench_lathe", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_sheet", 14), new ResourcePrice("new_base_aluminium_cable", 6), new ResourcePrice("new_base_pulley", 6), new ResourcePrice("new_base_iron_wire", 12), new ResourcePrice("new_base_motor_oil", 6) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            WorkshopDecorSink = new PrimitiveFurnitureDescription("new_base_workshop_decor_sink", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_sheet", 8), new ResourcePrice("new_base_iron_parts", 10), new ResourcePrice("new_base_hose", 4) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            WorkshopWorkbenchElectronics = new PrimitiveFurnitureDescription("new_base_workshop_workbench_electronics", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_frame", 8), new ResourcePrice("new_base_iron_sheet", 6), new ResourcePrice("new_base_resin", 8), new ResourcePrice("new_base_aluminium_cable", 20), new ResourcePrice("new_base_copper_wire", 16) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            SupplyFoodField1 = new PrimitiveFurnitureDescription("new_base_supply_food_field_1", false, new EmptyPrice(), EmptyReward.Instance, (2, 2), Array.Empty<PrimitiveBuildingGrade>(), true);
            SupplyFoodField2 = new PrimitiveFurnitureDescription("new_base_supply_food_field_2", false, new EmptyPrice(), EmptyReward.Instance, (2, 2), Array.Empty<PrimitiveBuildingGrade>(), true);
            SupplyFoodField3 = new PrimitiveFurnitureDescription("new_base_supply_food_field_3", false, new EmptyPrice(), EmptyReward.Instance, (2, 2), Array.Empty<PrimitiveBuildingGrade>(), true);
            SupplyElectricityGenerator1 = new PrimitiveFurnitureDescription("new_base_supply_electricity_generator_1", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_billet", 8), new ResourcePrice("new_base_aluminium_cable", 10), new ResourcePrice("new_base_pulley", 6) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            SupplyElectricityGenerator2 = new PrimitiveFurnitureDescription("new_base_supply_electricity_generator_2", false, new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_sheet", 10), new ResourcePrice("new_base_aluminium_cable", 20), new ResourcePrice("new_base_motor_oil", 12) }), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            SupplyWaterPump1 = new PrimitiveFurnitureDescription("new_base_supply_water_pump_1", true, new EmptyPrice(), EmptyReward.Instance, (3, 2), new[] { new PrimitiveBuildingGrade(new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_frame", 40), new ResourcePrice("new_base_iron_sheet", 30), new ResourcePrice("new_base_slate", 20), new ResourcePrice("new_base_iron_pipe", 20), new ResourcePrice("new_base_iron_parts", 20), new ResourcePrice("new_base_resin", 10), new ResourcePrice("new_base_hose", 40) }), null, null), new PrimitiveBuildingGrade(new ResourcePrice("new_base_pine_frame", 0), null, null) }, true);
            SaplingPine = new PrimitiveFurnitureDescription("new_base_sapling_pine", false, new EmptyPrice(), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), false);
            SaplingOak = new PrimitiveFurnitureDescription("new_base_sapling_oak", false, new EmptyPrice(), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), false);
            SaplingSakura = new PrimitiveFurnitureDescription("new_base_sapling_sakura", false, new EmptyPrice(), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), false);
            FurnitureDecorationSpirea = new PrimitiveFurnitureDescription("new_base_decor_spirea", false, new EmptyPrice(), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            FurnitureDecorationHedge = new PrimitiveFurnitureDescription("new_base_decor_hedge", false, new EmptyPrice(), EmptyReward.Instance, (1, 1), Array.Empty<PrimitiveBuildingGrade>(), true);
            Transformer = new PrimitiveFurnitureDescription("new_base_supply_transformer", true, new EmptyPrice(), EmptyReward.Instance, (2, 2), new[] { new PrimitiveBuildingGrade(new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_iron_billet", 60), new ResourcePrice("new_base_slate", 10), new ResourcePrice("new_base_iron_wire", 40), new ResourcePrice("new_base_aluminium_cable", 60), new ResourcePrice("new_base_pulley", 20) }), null, null), new PrimitiveBuildingGrade(new ResourcePrice("new_base_iron_billet", 0), null, null) }, true);
            NewBaseSupplyWater = new PrimitivePipesDescription("new_base_supply_water", false, new ResourcePrice("new_base_iron_pipe", 2), new ResourceReward("new_base_iron_pipe", 1), (1, 1), new[] { new PrimitiveBuildingGrade(new EmptyPrice(), null, null) }, true);
            NewBaseSimpleWalls = new PrimitiveWallDescription("new_base_simple_walls", false, new EmptyPrice(), EmptyReward.Instance, (1, 1), new[] { new PrimitiveBuildingGrade(new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_frame", 5), new ResourcePrice("new_base_iron_sheet", 5), new ResourcePrice("new_base_chipboard", 5), new ResourcePrice("new_base_screws", 5) }), null, new EmptyPrice()), new PrimitiveBuildingGrade(new EmptyPrice(), new CompositeReward(new ISyncReward[] { new ResourceReward("new_base_pine_frame", 3), new ResourceReward("new_base_iron_sheet", 3), new ResourceReward("new_base_chipboard", 3), new ResourceReward("new_base_screws", 3) }), new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_frame", 5), new ResourcePrice("new_base_iron_sheet", 5), new ResourcePrice("new_base_chipboard", 5), new ResourcePrice("new_base_screws", 5) })) }, true);
            NewBaseDoorWalls = new PrimitiveWallDescription("new_base_door_walls", false, new EmptyPrice(), EmptyReward.Instance, (1, 1), new[] { new PrimitiveBuildingGrade(new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_frame", 5), new ResourcePrice("new_base_iron_sheet", 5), new ResourcePrice("new_base_chipboard", 5), new ResourcePrice("new_base_iron_parts", 5) }), null, new EmptyPrice()), new PrimitiveBuildingGrade(new EmptyPrice(), new CompositeReward(new ISyncReward[] { new ResourceReward("new_base_pine_frame", 3), new ResourceReward("new_base_iron_sheet", 3), new ResourceReward("new_base_chipboard", 3), new ResourceReward("new_base_iron_parts", 3) }), new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_frame", 5), new ResourcePrice("new_base_iron_sheet", 5), new ResourcePrice("new_base_chipboard", 5), new ResourcePrice("new_base_iron_parts", 5) })) }, true);
            NewBaseWindowWalls = new PrimitiveWallDescription("new_base_window_walls", false, new EmptyPrice(), EmptyReward.Instance, (1, 1), new[] { new PrimitiveBuildingGrade(new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_frame", 5), new ResourcePrice("new_base_iron_sheet", 5), new ResourcePrice("new_base_chipboard", 5), new ResourcePrice("new_base_screws", 5) }), null, new EmptyPrice()), new PrimitiveBuildingGrade(new EmptyPrice(), new CompositeReward(new ISyncReward[] { new ResourceReward("new_base_pine_frame", 3), new ResourceReward("new_base_iron_sheet", 3), new ResourceReward("new_base_chipboard", 3), new ResourceReward("new_base_screws", 3) }), new CompositePrice(new ISyncPrice[] { new ResourcePrice("new_base_pine_frame", 5), new ResourcePrice("new_base_iron_sheet", 5), new ResourcePrice("new_base_chipboard", 5), new ResourcePrice("new_base_screws", 5) })) }, true);
            NewBaseSupplyElectricity = new PrimitiveWiresDescription("new_base_supply_electricity", false, new ResourcePrice("new_base_aluminium_cable", 2), new ResourceReward("new_base_aluminium_cable", 1), (1, 1), new[] { new PrimitiveBuildingGrade(new EmptyPrice(), null, null) }, true);
        }

        // PORTED_RVA: 0x8b79940
        private static Enum<PrimitiveBuildingDescription> GetEnum()
        {
            if (_enum == null)
            {
                _enum = new Enum<PrimitiveBuildingDescription>();
            }
            return _enum;
        }

        // PORTED_RVA: 0x8b79a1c
        protected PrimitiveBuildingDescription(
            string id,
            bool prebuilt,
            ISyncPrice buildPrice,
            ISyncReward disassembleReward,
            ValueTuple<int, int> size,
            PrimitiveBuildingGrade[] grades,
            bool canMoveToStash)
            : base(id)
        {
            Prebuilt = prebuilt;
            BuildPrice = buildPrice;
            Size = size;
            Grades = grades;
            DisassembleReward = disassembleReward;
            CanMoveToStash = canMoveToStash;
            GetEnum().Add(this);
        }

        // PORTED_RVA: 0x8b7531c
        public PrimitiveBuilding CreatePrebuiltBuilding(IEntity entity)
        {
            if (!Prebuilt)
            {
                throw new Exception("Building '" + Id + "' must built at address only");
            }
            return new PrimitiveBuilding(Id, this, entity, Id);
        }

        // PORTED_RVA: 0x8b79b28
        public PrimitiveBuilding CreateDynamicBuilding(IEntity entity, string guid)
        {
            if (Prebuilt)
            {
                throw new Exception("Building '" + Id + "' cant built at address");
            }
            return new PrimitiveBuilding(guid, this, entity, Id);
        }

        // PORTED_RVA: 0x8b75e70
        public IEnumerable<ValueTuple<int, int>> GetCellsForBuilding(int startX, int startY, int rotation)
        {
            RectInt rect = CalcNecessaryPlace(startX, startY, rotation);
            for (int y = rect.yMin; y < rect.yMax; y++)
            {
                for (int x = rect.xMin; x < rect.xMax; x++)
                {
                    yield return new ValueTuple<int, int>(x, y);
                }
            }
        }

        // PORTED_RVA: 0x8b79c14
        private RectInt CalcNecessaryPlace(int x, int z, int rotationIndex)
        {
            int width = Size.Item1;
            int height = Size.Item2;
            if (width != height)
            {
                switch (rotationIndex)
                {
                    case 1:
                        z = z - width + 1;
                        width = Size.Item2;
                        height = Size.Item1;
                        break;
                    case 2:
                        x = x - width + 1;
                        z = z - height + 1;
                        break;
                    case 3:
                        x = x - height + 1;
                        width = Size.Item2;
                        height = Size.Item1;
                        break;
                }
            }
            return new RectInt(x, z, width, height);
        }
    }
}
