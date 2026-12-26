// PORTED_CLASS: Models.SubConfig.GameEcsConfig
namespace Models.SubConfig
{
    public class GameEcsConfig : global::Framework.Legacy.Ecs.SubConfig.SubConfig
    {
        // PORTED_RVA: 0x8a94670
        public override void Factory(global::Framework.Legacy.Core.Factories.IRegisterFactories factories)
        {
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Transaction.IShopActionDescription>(reader => new global::Models.Model.Transaction.ShopActionDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Transaction.IStoreProductDescription>(reader => new global::Models.Model.Transaction.StoreProductDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Transaction.IOfferPaymentDescription>(reader => new global::Models.Model.Transaction.OfferPaymentDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.RewardWithChoice.RewardWithChoiceTemplateDescription>(reader => new global::Models.Model.RewardWithChoice.RewardWithChoiceTemplateDescription(reader)));
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.GlobalTimers.IGlobalTimerDescription> factory1 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.GlobalTimers.IGlobalTimerDescription>();
            factories.Register(factory1);
            GlobalTimerDescriptionRegister(factory1);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Resources.ITimeSpanDescription> factory2 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Resources.ITimeSpanDescription>();
            factories.Register(factory2);
            TimeSpanDescriptionRegister(factory2);
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Location.ILocationDescription>(reader => new global::Models.Model.Location.LocationDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.CharacterDescription.ICharacterDescription>(reader => new global::Models.Model.CharacterDescription.CharacterDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Position.IPositionDescription>(reader =>
            {
                global::System.Collections.Generic.IList<float> list = reader.AsFloatList();
                return new global::Models.Model.Position.PositionDescription(new global::Models.Maths.Vector2D(list[0], list.Count < 3 ? list[1] : list[2]), list.Count > 2 ? list[1] : 0f);
            }));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.SpawnerDescription.ISpawnerDescription>(reader => new global::Models.Model.SpawnerDescription.SpawnerDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.TransformDescription.ITransformDescription>(reader => new global::Models.Model.TransformDescription.TransformDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.SpawnerDataDescription.ISpawnerDataDescription>(reader => new global::Models.Model.SpawnerDataDescription.SpawnerDataDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.State.IStateDescription>(reader => new global::Models.Model.State.StateDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Friend.IFriendDescription>(reader => new global::Models.Model.Friend.FriendDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Tag.ITagDescription>(reader => new global::Models.Model.Tag.TagDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ClanMembers.IClanMembersDescription>(reader => new global::Models.Model.ClanMembers.ClanMembersDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ClanLanguage.IClanLanguageDescription>(reader => new global::Models.Model.ClanLanguage.ClanLanguageDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ClanJoin.IClanJoinTypeDescription>(reader => new global::Models.Model.ClanJoin.ClanJoinTypeDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ClanRank.IClanRankDescription>(reader => new global::Models.Model.ClanRank.ClanRankDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ClanRequests.IClanRequestsDescription>(reader => new global::Models.Model.ClanRequests.ClanRequestsDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ClanDescription.IClanDescription>(reader => new global::Models.Model.ClanDescription.ClanDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.BadWordsDescription.IBadWordsDescription>(reader => new global::Models.Model.BadWordsDescription.BadWordsDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.StringValidateDescription.IStringValidateDescription>(reader => new global::Models.Model.StringValidateDescription.StringValidateDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.GridObstacleDescription.IGridObstacleDescription>(reader => new global::Models.Model.GridObstacleDescription.GridObstacleDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.LocationGridObstacleDescription.ILocationGridObstacleDescription>(reader => new global::Models.Model.LocationGridObstacleDescription.LocationGridObstacleDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Slot.ISlotDescription>(reader => new global::Models.Model.Slot.SlotDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Spell.ISpellDescription>(reader => new global::Models.Model.Spell.SpellDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.NavigationDescription.INavigationDescription>(reader => new global::Models.Model.NavigationDescription.NavigationDescription(reader.GetNode("velocity_iterations_count").AsInt(), reader.GetNode("raycast_max_iterations_count").AsInt(), reader.GetNode("max_search_distance").AsInt())));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.GridObstacleCellDescription.IGridObstacleCellDescription>(reader =>
            {
                global::System.Collections.Generic.IList<int> list = reader.AsIntList();
                return new global::Models.Model.GridObstacleCellDescription.GridObstacleCellDescription(list[0], list[1], list[2]);
            }));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.TimeEffect.ITimeEffectDescription>(reader => new global::Models.Model.TimeEffect.TimeEffectDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ProceduralLocationsTheme.IProceduralLocationsThemeDescription>(reader => new global::Models.Model.ProceduralLocationsTheme.ProceduralLocationsThemeDescription(reader.Id, reader.TryGetNode("small_static_obstacles").TryAsCollection<global::Models.Model.ProceduralLocationStaticObstacle.IProceduralLocationStaticObstacleDescription>("procedural_location_static_obstacles"), reader.TryGetNode("medium_static_obstacles").TryAsCollection<global::Models.Model.ProceduralLocationStaticObstacle.IProceduralLocationStaticObstacleDescription>("procedural_location_static_obstacles"), reader.TryGetNode("large_static_obstacles").TryAsCollection<global::Models.Model.ProceduralLocationStaticObstacle.IProceduralLocationStaticObstacleDescription>("procedural_location_static_obstacles"))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ProceduralLocation.IProceduralLocationDescription>(reader => new global::Models.Model.ProceduralLocation.ProceduralLocationDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ProceduralLocationCharacterDescription.IProceduralLocationCharacterDescription>(reader => new global::Models.Model.ProceduralLocationCharacterDescription.ProceduralLocationCharacterDescription(reader.Id, reader.GetNode("description").AsItem<global::Models.Model.CharacterDescription.ICharacterDescription>("characters"), reader.GetNode("count").AsInt(), new global::Models.ListDescription.ListDescription<float>(reader.TryGetNode("rotations").TryAsFloatList()))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ProceduralLocationStaticObstacle.IProceduralLocationStaticObstacleDescription>(reader => new global::Models.Model.ProceduralLocationStaticObstacle.ProceduralLocationStaticObstacleDescription(reader.Id, reader.GetNode("grid_obstacle").AsItem<global::Models.Model.GridObstacleDescription.IGridObstacleDescription>("grid_obstacles"), TryReadVector2D(reader.TryGetNode("bounding_box_size"), global::Models.Maths.Vector2D.Zero), reader.TryGetNode("radiation_background").TryAsItem<global::Models.Model.RadiationBackground.IRadiationBackgroundDescription>("radiation_backgrounds"))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ClientLocationDecoration.IClientLocationDecorationDescription>(reader => new global::Models.Model.ClientLocationDecoration.ClientLocationDecorationDescription(reader.Id, ReadVector2D(reader.GetNode("size")))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ClientLocationDecorationPresetItem.IClientLocationDecorationPresetItemDescription>(reader => new global::Models.Model.ClientLocationDecorationPresetItem.ClientLocationDecorationPresetItemDescription(reader.Id, reader.GetNode("decoration").AsItem<global::Models.Model.ClientLocationDecoration.IClientLocationDecorationDescription>("client_location_decorations"), TryReadVector2D(reader.TryGetNode("offset"), global::Models.Maths.Vector2D.Zero))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ClientLocationDecorationPreset.IClientLocationDecorationPresetDescription>(reader => new global::Models.Model.ClientLocationDecorationPreset.ClientLocationDecorationPresetDescription(reader.Id, reader.TryGetNode("items").BuildArray<global::Models.Model.ClientLocationDecorationPresetItem.IClientLocationDecorationPresetItemDescription>())));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ClientLocationDecorationPresetGroupItem.IClientLocationDecorationPresetGroupItemDescription>(reader => new global::Models.Model.ClientLocationDecorationPresetGroupItem.ClientLocationDecorationPresetGroupItemDescription(reader.Id, reader.GetNode("decoration_preset").AsItem<global::Models.Model.ClientLocationDecorationPreset.IClientLocationDecorationPresetDescription>("client_location_decoration_presets"), reader.GetNode("weight").AsFloat(), ReadVector2D(reader.GetNode("position")))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ClientLocationDecorationPresetGroup.IClientLocationDecorationPresetGroupDescription>(reader => new global::Models.Model.ClientLocationDecorationPresetGroup.ClientLocationDecorationPresetGroupDescription(reader.Id, reader.TryGetNode("items").BuildArray<global::Models.Model.ClientLocationDecorationPresetGroupItem.IClientLocationDecorationPresetGroupItemDescription>())));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DescriptionCounter.IDescriptionCounter<global::Models.Model.CharacterDescription.ICharacterDescription>>(reader => new global::Models.Model.DescriptionCounter.DescriptionCounter<global::Models.Model.CharacterDescription.ICharacterDescription>(reader, "characters")));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DescriptionCounter.IDescriptionCounter<global::Models.Model.InfectedChest.IInfectedChestDescription>>(reader => new global::Models.Model.DescriptionCounter.DescriptionCounter<global::Models.Model.InfectedChest.IInfectedChestDescription>(reader, "infected_chests")));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DescriptionCounter.IDescriptionCounter<global::Models.Model.SpawnerDescription.ISpawnerDescription>>(reader => new global::Models.Model.DescriptionCounter.DescriptionCounter<global::Models.Model.SpawnerDescription.ISpawnerDescription>(reader, "spawners")));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DescriptionCounter.IDescriptionCounter<global::Models.Model.InventoryItem.IInventoryItemDescription>>(reader => new global::Models.Model.DescriptionCounter.DescriptionCounter<global::Models.Model.InventoryItem.IInventoryItemDescription>(reader, "inventory_items")));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DescriptionCounter.IDescriptionCounter<global::Models.Model.Gacha.IGachaDescription>>(reader => new global::Models.Model.DescriptionCounter.DescriptionCounter<global::Models.Model.Gacha.IGachaDescription>(reader, "gachas")));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DescriptionCounter.IDescriptionCounter<global::Models.Model.TimeEffect.ITimeEffectDescription>>(reader => new global::Models.Model.DescriptionCounter.DescriptionCounter<global::Models.Model.TimeEffect.ITimeEffectDescription>(reader, "time_effects")));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DescriptionCounter.IDescriptionCounter<global::Models.Model.CraftRecipeDescription.ICraftRecipeDescription>>(reader => new global::Models.Model.DescriptionCounter.DescriptionCounter<global::Models.Model.CraftRecipeDescription.ICraftRecipeDescription>(reader, "craft_recipes")));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DescriptionCounter.IDescriptionCounter<global::Framework.Legacy.Ecs.Resource.IResourceDescription>>(reader => new global::Models.Model.DescriptionCounter.DescriptionCounter<global::Framework.Legacy.Ecs.Resource.IResourceDescription>(reader, "resources")));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Ratings.Schedule.ISchedule>(reader => global::Models.Model.Ratings.Schedule.ScheduleBase.BuildSchedule(reader, false)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DescriptionCounter.IDescriptionCounter<global::Models.Model.RewardsBox.IRewardsBoxDescription>>(reader => new global::Models.Model.DescriptionCounter.DescriptionCounter<global::Models.Model.RewardsBox.IRewardsBoxDescription>(reader, "rewards_boxes")));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DescriptionCounter.IDescriptionCounter<global::Models.Model.RentalPlanDescription.IRentalPlanDescription>>(reader => new global::Models.Model.DescriptionCounter.DescriptionCounter<global::Models.Model.RentalPlanDescription.IRentalPlanDescription>(reader, "rental_plans")));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DescriptionCounter.IDescriptionCounter<global::Models.Model.Inventory.IInventoryDescription>>(reader => new global::Models.Model.DescriptionCounter.DescriptionCounter<global::Models.Model.Inventory.IInventoryDescription>(reader, "inventories")));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DescriptionCounter.IDescriptionCounter<global::Models.Model.FurnitureDescription.IFurnitureDescription>>(reader => new global::Models.Model.DescriptionCounter.DescriptionCounter<global::Models.Model.FurnitureDescription.IFurnitureDescription>(reader, "furniture")));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.InfectedChest.IInfectedChestDescription>(reader => new global::Models.Model.InfectedChest.InfectedChestDescription(reader.Id, reader.GetNode("character").AsItem<global::Models.Model.CharacterDescription.ICharacterDescription>("characters"), reader.TryGetNode("guards").BuildArray<global::Models.Model.DescriptionCounter.IDescriptionCounter<global::Models.Model.CharacterDescription.ICharacterDescription>>(), reader.GetNode("min_radius").AsFloat(), reader.GetNode("max_radius").AsFloat())));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.InfectedChestLocationInitializer.IInfectedChestLocationInitializerDescription>(reader => new global::Models.Model.InfectedChestLocationInitializer.InfectedChestLocationInitializerDescription(reader.Id, reader.GetNode("infected_chest").AsItem<global::Models.Model.InfectedChest.IInfectedChestDescription>("infected_chests"), reader.GetNode("amount").AsInt(), reader.GetNode("positions").BuildArray<global::Models.Model.Position.IPositionDescription>())));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.BuilderFurnitureState.IBuilderFurnitureStateDescription>(reader => new global::Models.Model.BuilderFurnitureState.BuilderFurnitureStateDescription(reader.Id, ReadInt2(reader.GetNode("size")), reader.TryGetNode("obstacle").TryAsItem<global::Models.Model.GridObstacleDescription.IGridObstacleDescription>("grid_obstacles"), TryReadVector2D(reader.TryGetNode("local_position"), global::Models.Maths.Vector2D.Zero), reader.TryGetNode("wall_side").AsInt(-1))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.BuilderSettings.IBuilderSettingsDescription>(reader => new global::Models.Model.BuilderSettings.BuilderSettingsDescription(reader.Id, reader.GetNode("navigation_cells_in_builder_cell").AsInt(), TryReadInt2(reader.TryGetNode("size"), global::Models.Maths.Int2.Zero), new global::System.Collections.Generic.HashSet<global::Framework.Legacy.Ecs.Entity.IEntityDescription>(reader.TryGetNode("entities").TryAsCollection<global::Framework.Legacy.Ecs.Entity.IEntityDescription>("entities")), TryReadInt2(reader.TryGetNode("navigation_cells_offset"), global::Models.Maths.Int2.Zero), reader.GetNode("grades").BuildArray<global::Models.Model.BuilderGradeDescription.IBuilderGradeDescription>(), reader.GetNode("floor_skin_group").AsItem<global::Models.Model.SkinGroup.ISkinGroupDescription>("room_skins"), reader.GetNode("wall_skin_group").AsItem<global::Models.Model.SkinGroup.ISkinGroupDescription>("room_skins"))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.EntityGroup.IEntityGroupDescription>(reader => new global::Models.Model.EntityGroup.EntityGroupDescription(reader.Id, new global::System.Collections.Generic.HashSet<global::Framework.Legacy.Ecs.Entity.IEntityDescription>(reader.GetNode("entities").AsCollection<global::Framework.Legacy.Ecs.Entity.IEntityDescription>("entities")))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.RadiationBackground.IRadiationBackgroundDescription>(reader => new global::Models.Model.RadiationBackground.RadiationBackgroundDescription(reader.Id, reader.TryGetNode("all_location_value").AsInt(0), reader.TryGetNode("radius1").AsFloat(0f), reader.TryGetNode("value1").AsInt(0), reader.TryGetNode("radius2").AsFloat(0f), reader.TryGetNode("value2").AsInt(0))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Radiation.IRadiationDescription>(reader => new global::Models.Model.Radiation.RadiationDescription(reader.Id, reader.GetNode("max_points").AsInt(), reader.GetNode("radiation_background_tick").AsInt(), reader.GetNode("radiation_decrease").AsInt(), ReadDictionaryIntInt(reader.GetNode("durability_prices")), reader.GetNode("stages").BuildArray<global::Models.Model.DescriptionCounter.IDescriptionCounter<global::Models.Model.TimeEffect.ITimeEffectDescription>>(), reader.GetNode("final_stage_max_health").AsInt(), reader.GetNode("final_stage_period_range_min").AsLong(), reader.GetNode("final_stage_period_range_max").AsLong(), reader.GetNode("final_stage_time_effect").AsItem<global::Models.Model.TimeEffect.ITimeEffectDescription>("time_effects"))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.SpellTargetsSettingsDescription.ISpellTargetsSettingsDescription>(reader => new global::Models.Model.SpellTargetsSettingsDescription.SpellTargetsSettingsDescription(reader.Id, reader.GetNode("air").AsItem<global::Models.Model.SpellTarget.ISpellTargetDescription>("spell_targets"), reader.GetNode("uid").AsItem<global::Models.Model.SpellTarget.ISpellTargetDescription>("spell_targets"), reader.GetNode("inventory_slot_uid").AsItem<global::Models.Model.SpellTarget.ISpellTargetDescription>("spell_targets"), reader.GetNode("point").AsItem<global::Models.Model.SpellTarget.ISpellTargetDescription>("spell_targets"))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.CharacterObstacleRotationDescription.ICharacterObstacleRotationDescription>(reader => new global::Models.Model.CharacterObstacleRotationDescription.CharacterObstacleRotationDescription(reader.GetNode("min_rotation").AsFloat(), reader.GetNode("max_rotation").AsFloat(), reader.GetNode("obstacle").AsItem<global::Models.Model.GridObstacleDescription.IGridObstacleDescription>("grid_obstacles"))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.CharacterObstacleDescription.ICharacterObstacleDescription>(reader => new global::Models.Model.CharacterObstacleDescription.CharacterObstacleDescription(reader.TryGetNode("default_obstacle").TryAsItem<global::Models.Model.GridObstacleDescription.IGridObstacleDescription>("grid_obstacles"), reader.TryGetNode("obstacles").BuildArray<global::Models.Model.CharacterObstacleRotationDescription.ICharacterObstacleRotationDescription>())));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DirtyLevel.IDirtyLevelSettingsDescription>(reader => new global::Models.Model.DirtyLevel.DirtyLevelSettingsDescription(reader.Id, (global::Framework.Legacy.Resource.Limited.ILimitedResourceDescription)reader.TryGetNode("limited_resource").TryAsItem<global::Framework.Legacy.Ecs.Resource.IResourceDescription>("resources"), reader.TryGetNode("period").AsLong(0L), reader.TryGetNode("tick_amount").AsInt(0))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Autopass.AutopassLocationQuickTournamentRewardDescription.IAutopassLocationQuickTournamentRewardDescription>(reader =>
            {
                global::Models.Model.QuickTournament.IQuickTournamentDescription tournament = reader.GetNode("tournament").AsItem<global::Models.Model.QuickTournament.IQuickTournamentDescription>("quick_tournaments");
                global::System.Collections.Generic.IList<int> points = reader.GetNode("points").AsIntList();
                return new global::Models.Model.Autopass.AutopassLocationQuickTournamentRewardDescription.AutopassLocationQuickTournamentRewardDescription(tournament, points[0], points[1]);
            }));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.AfkSettings.IAfkSettingsDescription>(reader => new global::Models.Model.AfkSettings.AfkSettingsDescription(reader.Id, reader.GetNode("timeout").AsLong(), reader.GetNode("replicate_period").AsLong())));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Contracts.ContractOption.IContractOptionDescription>(reader => new global::Models.Model.Contracts.ContractOption.ContractOptionDescription(reader.Id, reader.GetNode("amount").AsInt(), reader.TryGetNode("characters").TryAsCollection<global::Models.Model.CharacterDescription.ICharacterDescription>("characters"), reader.GetNode("silver_reward").AsInt(10), reader.TryGetNode("high_modifier").AsBool(false), reader.GetNode("modifier").AsInt(), reader.GetNode("weight").AsFloat())));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Contracts.Contract.IContractDescription>(reader => new global::Models.Model.Contracts.Contract.ContractDescription(reader.Id, reader.TryGetNode("is_user_service").AsBool(false), reader.TryGetNode("is_complete_on_contract_list_battle").AsBool(false), reader.GetNode("options").BuildDictionary<global::Models.Model.Contracts.ContractOption.IContractOptionDescription>())));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Contracts.ContractSettings.IContractSettingsDescription>(reader => new global::Models.Model.Contracts.ContractSettings.ContractSettingsDescription(reader.Id, reader.GetNode("silver_resource").AsItem<global::Framework.Legacy.Ecs.Resource.IResourceDescription>("resources"), reader.GetNode("contracts_update_resource").AsItem<global::Framework.Legacy.Ecs.Resource.IResourceDescription>("resources"), reader.GetNode("min_contracts_available").AsInt(), reader.GetNode("max_contracts_available").AsInt(), reader.GetNode("max_contracts_in_progress").AsInt(), reader.GetNode("contracts_options_initialization_per_tick").AsInt(), reader.GetNode("contracts_initialization_per_tick").AsInt(), reader.GetNode("contracts_in_progress_initialization_per_tick").AsInt(), reader.TryGetNode("contracts_generation_smooth_period").AsLong(100L), reader.GetNode("contracts_generation_smooth_periods_count").AsInt(), reader.TryGetNode("connect_metro_contract").TryAsItem<global::Models.Model.Contracts.Contract.IContractDescription>("contracts"), reader.TryGetNode("stalls_buy_item_contract").TryAsItem<global::Models.Model.Contracts.Contract.IContractDescription>("contracts"), reader.TryGetNode("stalls_sell_items_contract").TryAsItem<global::Models.Model.Contracts.Contract.IContractDescription>("contracts"), reader.TryGetNode("tournament_contract").TryAsItem<global::Models.Model.Contracts.Contract.IContractDescription>("contracts"), reader.TryGetNode("craft_items_contract").TryAsItem<global::Models.Model.Contracts.Contract.IContractDescription>("contracts"), reader.GetNode("contracts_cancel_resource").AsItem<global::Framework.Legacy.Ecs.Resource.IResourceDescription>("resources"))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ApartmentGradeDescription.IApartmentGradeDescription>(reader => new global::Models.Model.ApartmentGradeDescription.ApartmentGradeDescription(reader.Id, reader.GetNode("occupancy_coef").AsFloat(), reader.GetNode("max_visitors_amount").AsInt(), reader.TryGetNode("gold_price").AsInt(0), reader.TryGetNode("platinum_price").AsInt(0))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.BuilderGradeDescription.IBuilderGradeDescription>(reader => new global::Models.Model.BuilderGradeDescription.BuilderGradeDescription(reader.Id, global::System.Linq.Enumerable.ToList(global::System.Linq.Enumerable.Select(global::System.Linq.Enumerable.Select(reader.GetNode("builder_cells").AsNodeList(), cellReader => cellReader.AsIntList()), cellList => (cellList[0], cellList[1]))), global::System.Linq.Enumerable.ToList(global::System.Linq.Enumerable.Select(global::System.Linq.Enumerable.Select(reader.GetNode("builder_walls").AsNodeList(), wallReader => wallReader.AsNodeList()), wallList => (wallList[0].AsInt(), wallList[1].AsInt(), wallList[2].AsByte(), wallList[3].AsByte()))), reader.GetNode("builder_obstacle").AsItem<global::Models.Model.GridObstacleDescription.IGridObstacleDescription>("grid_obstacles"))));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.Transaction.ITransactions>(args => new global::Models.Model.Transaction.Transactions(args.Item1, args.Item2, (global::Models.Model.Transaction.IShopActionDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.BattleDescription.IBattleDescription>(reader => new global::Models.Model.BattleDescription.BattleDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.InventoryItemSetDescription.IInventoryItemSetDescription>(reader => new global::Models.Model.InventoryItemSetDescription.InventoryItemSetDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.StatsDescription.IStatsDescription>(reader => new global::Models.Model.StatsDescription.StatsDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.PositionAndRotationDescription.IPositionAndRotationDescription>(reader => new global::Models.Model.PositionAndRotationDescription.PositionAndRotationDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.SpawnCharacterDescription.ISpawnCharacterDescription>(reader => new global::Models.Model.SpawnCharacterDescription.SpawnCharacterDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.InventoryItem.IInventoryItemDescription>(reader => new global::Models.Model.InventoryItem.InventoryItemDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.InventoryItemBuilder.IInventoryItemBuilder>(reader => new global::Models.Model.InventoryItemBuilder.InventoryItemBuilder(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ItemDropDescription.IItemDropDescription>(reader => new global::Models.Model.ItemDropDescription.ItemDropDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.SpellSlot.ISpellSlotDescription>(reader => new global::Models.Model.SpellSlot.SpellSlotDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.CraftRecipeDescription.ICraftRecipeDescription>(reader => new global::Models.Model.CraftRecipeDescription.CraftRecipeDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.SpellEffect.ISpellEffectDescription>(reader => new global::Models.Model.SpellEffect.SpellEffectDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DamageType.IDamageTypeDescription>(reader => new global::Models.Model.DamageType.DamageTypeDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.InventoryItemTag.IInventoryItemTagDescription>(reader => new global::Models.Model.InventoryItemTag.InventoryItemTagDescription(reader.Id)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.SpellTargetFilter.ISpellTargetFilter>(reader => new global::Models.Model.SpellTargetFilter.SpellTargetFilter(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.WorkbenchDescription.IWorkbenchDescription>(reader => new global::Models.Model.WorkbenchDescription.WorkbenchDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.WorkbenchRecipeDescription.IWorkbenchRecipeDescription>(reader => new global::Models.Model.WorkbenchRecipeDescription.WorkbenchRecipeDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.WorkbenchDescription.ITimeFuelWorkbenchDescription>(reader => new global::Models.Model.WorkbenchDescription.TimeFuelWorkbenchDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.WorkbenchDescription.IConsumableFuelWorkbenchDescription>(reader => new global::Models.Model.WorkbenchDescription.ConsumableFuelWorkbenchDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.WorkbenchFuelRecipeDescription.IWorkbenchFuelRecipeDescription>(reader => new global::Models.Model.WorkbenchFuelRecipeDescription.WorkbenchFuelRecipeDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ItemsCollection.IItemsCollectionDescription>(reader => new global::Models.Model.ItemsCollection.ItemsCollectionDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ServerAssociatedStackDescription.IServerAssociatedClientStacksDescription>(reader => new global::Models.Model.ServerAssociatedStackDescription.ServerAssociatedClientStacksDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.GatheringResource.IGatheringResourceDescription>(reader => new global::Models.Model.GatheringResource.GatheringResourceDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.GatheringTool.IGatheringToolDescription>(reader => new global::Models.Model.GatheringTool.GatheringToolDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Inventory.ISizeInventoryGradeDescription>(reader => new global::Models.Model.Inventory.SizeInventoryGradeDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.NaturalNeedDescription.INaturalNeedDescription>(reader => new global::Models.Model.NaturalNeedDescription.NaturalNeedDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ClusterDescription.IClusterDescription>(reader => new global::Models.Model.ClusterDescription.ClusterDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DoubleResource.IDoubleResourceDescription>(reader => new global::Models.Model.DoubleResource.DoubleResourceDescription(reader.Id)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.MapPoint.IMapPointDescription>(reader => new global::Models.Model.MapPoint.MapPointDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.MapTransport.IMapTransportDescription>(reader => new global::Models.Model.MapTransport.MapTransportDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Inbox.IInboxDescription>(reader => new global::Models.Model.Inbox.InboxDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Gacha.IGachaDescription>(reader => new global::Models.Model.Gacha.DotaGachaDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Gacha.IGachaSpecialRewardItem>(reader => new global::Models.Model.Gacha.GachaSpecialRewardItem(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.CumulativePackDescription.ICumulativePackDescription>(reader => new global::Models.Model.CumulativePackDescription.CumulativePackDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.CumulativePackDescription.ICumulativePackLevelDescription>(reader => new global::Models.Model.CumulativePackDescription.CumulativePackLevelDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.CumulativePackDescription.ICumulativePackLevelRewardDescription>(reader => new global::Models.Model.CumulativePackDescription.CumulativePackLevelRewardDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.BuffRewardDescription.IBuffRewardDescription>(reader =>
            {
                global::System.Collections.Generic.IList<global::Framework.Legacy.Core.DescriptionReader.IDescriptionReader> list = reader.AsNodeList();
                return new global::Models.Model.BuffRewardDescription.BuffRewardDescription(list[0].AsItem<global::Models.Model.BuffDescription.IBuffDescription>("buffs"), list[1].AsInt());
            }));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.FreeInventoryItemDescription.IFreeInventoryItemDescription>(reader => new global::Models.Model.FreeInventoryItemDescription.FreeInventoryItemDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DormitoryDescription.IDormitoryDescription>(reader => new global::Models.Model.DormitoryDescription.DormitoryDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DormitoryRent.IDormitoryRentDescription>(reader => new global::Models.Model.DormitoryRent.DormitoryRentDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.MapPointGroup.IMapPointGroupDescription>(reader => new global::Models.Model.MapPointGroup.MapPointGroupDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.SlumDescription.ISlumDescription>(reader => new global::Models.Model.SlumDescription.SlumDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Autopass.AutopassLocationDescription.IAutopassLocationDescription>(reader => new global::Models.Model.Autopass.AutopassLocationDescription.AutopassLocationDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Autopass.AutopassItemReward.IAutopassItemReward>(reader => new global::Models.Model.Autopass.AutopassItemReward.AutopassItemReward(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ClientParserDescription.IClientParserDescription>(reader => new global::Models.Model.ClientParserDescription.ClientParserDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ClientParserDescription.IIgnoredEntityFields>(reader => new global::Models.Model.ClientParserDescription.IgnoredEntityFields(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ClientParserDescription.IValuePath>(reader => new global::Models.Model.ClientParserDescription.ValuePath(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.AppearanceDescription.IAppearanceDescription>(reader => new global::Models.Model.AppearanceDescription.AppearanceDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Skin.ISkinDescription>(reader => new global::Models.Model.Skin.SkinDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.SkinGroup.ISkinGroupDescription>(reader => new global::Models.Model.SkinGroup.SkinGroupDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.SkinScheme.ISkinSchemeDescription>(reader => new global::Models.Model.SkinScheme.SkinSchemeDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.SquadLocationDescription.ISquadLocationDescription>(reader => new global::Models.Model.SquadLocationDescription.SquadLocationDescription(reader.Id, reader.GetNode("battle").AsItem<global::Models.Model.BattleDescription.IBattleDescription>("battles"), reader.GetNode("squad_size").AsInt(), reader.TryGetNode("full_squad_required").AsBool(true), reader.GetNode("energy_price").AsInt(), reader.TryGetNode("unlocked").AsBool(false), reader.TryGetNode("required_business_grade").AsInt(0))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.SquadSettingsDescription.ISquadSettingsDescription>(reader => new global::Models.Model.SquadSettingsDescription.SquadSettingsDescription(reader.Id, reader.GetNode("squad_max_size").AsInt(), reader.GetNode("ready_check_timeout").AsLong(), reader.GetNode("battle_timeout").AsLong(), reader.GetNode("cancel_reason_max_length").AsInt())));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.SlumTaskDescription.ISlumTaskDescription>(reader => new global::Models.Model.SlumTaskDescription.SlumTaskDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DescribedLong.ILongDescription>(reader => new global::Models.Model.DescribedLong.LongDescription(reader.Id)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.CarAlarmDescription.ICarAlarmDescription>(reader => new global::Models.Model.CarAlarmDescription.CarAlarmDescription(reader.Id, reader.TryGetNode("guards").BuildArray<global::Models.Model.DescriptionCounter.IDescriptionCounter<global::Models.Model.CharacterDescription.ICharacterDescription>>())));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ReplicateResourcesSettings.IReplicateResourceDescription>(reader => new global::Models.Model.ReplicateResourcesSettings.ReplicateResourceDescription(reader.Id, reader.GetNode("resource").AsItem<global::Framework.Legacy.Ecs.Resource.IResourceDescription>("resources"), reader.GetNode("external_diff").AsItem<global::Framework.Legacy.Ecs.Resource.IResourceDescription>("resources"), reader.GetNode("external_returned_diff").AsItem<global::Framework.Legacy.Ecs.Resource.IResourceDescription>("resources"))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ReplicateResourcesSettings.IReplicateResourcesSettingsDescription>(reader => new global::Models.Model.ReplicateResourcesSettings.ReplicateResourcesSettingsDescription(reader.Id, reader.TryGetNode("replicate_resources").BuildArray<global::Models.Model.ReplicateResourcesSettings.IReplicateResourceDescription>())));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.BattleServiceDescription.IBattleServiceDescription>(reader => new global::Models.Model.BattleServiceDescription.BattleServiceDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.BattleSystemDescription.IBattleSystemDescription>(reader => new global::Models.Model.BattleSystemDescription.BattleSystemDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.IInventoryItemBuildersDescription>(reader => new global::Models.Model.InventoryItemBuildersDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DormitoryRentPlanDescription.IDormitoryRentPlanDescription>(reader => new global::Models.Model.DormitoryRentPlanDescription.DormitoryRentPlanDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.CraftRecipeBook.ICraftRecipeBookDescription>(reader => new global::Models.Model.CraftRecipeBook.CraftRecipeBookDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.CraftRecipesPoolDescription.ICraftRecipesPoolDescription>(reader => new global::Models.Model.CraftRecipesPoolDescription.CraftRecipesPoolDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.CraftRecipesPoolsGroup.ICraftRecipesPoolsGroupDescription>(reader => new global::Models.Model.CraftRecipesPoolsGroup.CraftRecipesPoolsGroupDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.BuyActions.IBuyActionDescription>(reader => new global::Models.Model.BuyActions.BuyActionDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.RentalPlanDescription.IRentalPlanDescription>(reader => new global::Models.Model.RentalPlanDescription.RentalPlanDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.RentedStorage.IRentedStorageDescription>(reader => new global::Models.Model.RentedStorage.RentedStorageDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.MetroDescription.IMetroDescription>(reader => new global::Models.Model.MetroDescription.MetroDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.StallDescription.IStallDescription>(reader => new global::Models.Model.StallDescription.StallDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.WorkbenchSlot.IWorkbenchSlotDescription>(reader => new global::Models.Model.WorkbenchSlot.WorkbenchSlotDescription(reader.Id, reader.TryGetNode("unlocked").AsBool(false), reader.TryGetNode("constant").AsBool(false), reader.TryGetNode("available_in_slums").AsBool(false))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.SlotWorkbench.ISlotWorkbenchDescription>(reader => new global::Models.Model.SlotWorkbench.SlotWorkbenchDescription(reader.Id, reader.GetNode("workbench_character").AsItem<global::Models.Model.CharacterDescription.ICharacterDescription>("characters"), reader.GetNode("max_count").AsInt(), reader.TryGetNode("business_grade").AsInt(0))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ReplicateSquadLocationsSettings.IReplicateSquadLocationsSettingsDescription>(reader => new global::Models.Model.ReplicateSquadLocationsSettings.ReplicateSquadLocationsSettingsDescription(reader.GetNode("attempt_cooldowns").AsIntList())));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ReplicateBusinessMetroSettings.IReplicateBusinessMetroSettingsDescription>(reader => new global::Models.Model.ReplicateBusinessMetroSettings.ReplicateBusinessMetroSettingsDescription(reader.GetNode("attempt_cooldowns").AsIntList())));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DeathReason.IDeathReasonDescription>(reader => new global::Models.Model.DeathReason.DeathReasonDescription(reader.Id)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.QuickRatingDescription.IQuickRatingDescription>(reader => new global::Models.Model.QuickRatingDescription.QuickRatingDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.QuickTournamentReward.IQuickTournamentRewardDescription>(reader => new global::Models.Model.QuickTournamentReward.QuickTournamentRewardDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.QuickTournamentPlacesReward.IQuickTournamentPlacesRewardDescription>(reader => new global::Models.Model.QuickTournamentPlacesReward.QuickTournamentPlacesRewardDescription(reader.Id, reader.BuildArray<global::Models.Model.QuickTournamentReward.IQuickTournamentRewardDescription>())));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.QuickTournament.IQuickTournamentDescription>(reader => new global::Models.Model.QuickTournament.QuickTournamentDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Autopass.AutopassItemReward.IAutopassItemReward>(reader => new global::Models.Model.Autopass.AutopassItemReward.AutopassItemReward(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Business.IBusinessDescription>(reader => new global::Models.Model.Business.BusinessDescription(reader.Id, reader.GetNode("price_resource").AsItem<global::Framework.Legacy.Ecs.Resource.IResourceDescription>("resources"), reader.GetNode("levels").BuildArray<global::Models.Model.Business.IBusinessGradeDescription>())));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Business.IBusinessGradeDescription>(reader => new global::Models.Model.Business.BusinessGradeDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.EntityReplicationSettings.IEntityReplicationSettingsDescription>(reader => new global::Models.Model.EntityReplicationSettings.EntityReplicationSettingsDescription(reader.Id, reader.TryGetNode("replicate_to_metro_user").AsBool(true), reader.TryGetNode("replicate_always").AsBool(false))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.EntitiesReplicationSettings.IEntitiesReplicationSettingsDescription>(reader => new global::Models.Model.EntitiesReplicationSettings.EntitiesReplicationSettingsDescription(reader.BuildDictionary<global::Models.Model.EntityReplicationSettings.IEntityReplicationSettingsDescription>())));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.StallSkins.IStallSkinDescription>(reader => new global::Models.Model.StallSkins.StallSkinDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DailyShop.IDailyShopDescription>(reader => new global::Models.Model.DailyShop.DailyShopDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DailyShop.IDailyShopSlotDescription>(reader => new global::Models.Model.DailyShop.DailyShopSlotDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DailyShop.IDailyShopProductDescription>(reader => new global::Models.Model.DailyShop.DailyShopProductDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DailyShopSlotSettings.IDailyShopSlotSettingsDescription>(reader => new global::Models.Model.DailyShopSlotSettings.DailyShopSlotSettingsDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.BattlePassReward.IBattlePassRewardDescription>(reader => new global::Models.Model.BattlePassReward.BattlePassRewardDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.BattlePassLevel.IBattlePassLevelDescription>(reader => new global::Models.Model.BattlePassLevel.BattlePassLevelDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.BattlePass.IBattlePassDescription>(reader => new global::Models.Model.BattlePass.BattlePassDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.BikesSettingsDescription.IBikesSettingsDescription>(reader => new global::Models.Model.BikesSettingsDescription.BikesSettingsDescription(reader.Id, reader.GetNode("business_grade_lock").AsInt(), reader.GetNode("skin_group").AsItem<global::Models.Model.SkinGroup.ISkinGroupDescription>("skins"), reader.GetNode("change_skin_price_resource").AsItem<global::Framework.Legacy.Ecs.Resource.IResourceDescription>("resources"), reader.GetNode("change_skin_price_amount").AsInt(), reader.GetNode("procedural_location_bike_position_from_player").Build<global::Models.Model.Position.IPositionDescription>(), ReadVector2D(reader.GetNode("procedural_location_bike_size")), reader.GetNode("procedural_location_bike_spawn_points_per_side").AsInt())));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.SpawnPositionWithBikeDescription.ISpawnPositionWithBikeDescription>(reader => new global::Models.Model.SpawnPositionWithBikeDescription.SpawnPositionWithBikeDescription(reader.Id, reader.Contains("player_position") ? reader.GetNode("player_position").Build<global::Models.Model.Position.IPositionDescription>() : new global::Models.Model.Position.PositionDescription(global::Models.Maths.Vector2D.Zero, 0f), reader.Contains("bike_position") ? reader.GetNode("bike_position").Build<global::Models.Model.Position.IPositionDescription>() : new global::Models.Model.Position.PositionDescription(global::Models.Maths.Vector2D.Zero, 0f))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.SkinReward.ISkinRewardDescription>(reader =>
            {
                global::System.Collections.Generic.IList<global::Framework.Legacy.Core.DescriptionReader.IDescriptionReader> list = reader.AsNodeList();
                global::Models.Model.SkinGroup.ISkinGroupDescription skinGroup = list[0].AsItem<global::Models.Model.SkinGroup.ISkinGroupDescription>("skins");
                return new global::Models.Model.SkinReward.SkinRewardDescription(skinGroup, skinGroup.Skins[list[1].AsString()]);
            }));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.RoomSkinRewardDescription.IRoomSkinRewardDescription>(reader =>
            {
                global::System.Collections.Generic.IList<global::Framework.Legacy.Core.DescriptionReader.IDescriptionReader> list = reader.AsNodeList();
                global::Models.Model.SkinGroup.ISkinGroupDescription skinGroup = list[0].AsItem<global::Models.Model.SkinGroup.ISkinGroupDescription>("room_skins");
                return new global::Models.Model.RoomSkinRewardDescription.RoomSkinRewardDescription(skinGroup, skinGroup.Skins[list[1].AsString()]);
            }));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.QuickRatingTier.IQuickRatingTierDescription>(reader => new global::Models.Model.QuickRatingTier.QuickRatingTierDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.RewardsBox.IRewardsBoxItem>(reader => new global::Models.Model.RewardsBox.RewardsBoxItem(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.RewardsBox.IRewardsBoxDescription>(reader => new global::Models.Model.RewardsBox.RewardsBoxDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DailyGiftPoolDescription.IDailyGiftPoolDescription>(reader => new global::Models.Model.DailyGiftPoolDescription.DailyGiftPoolDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.DailyGift.IDailyGiftDescription>(reader => new global::Models.Model.DailyGift.DailyGiftDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.FurnitureDescription.IFurnitureDescription>(reader => new global::Models.Model.FurnitureDescription.FurnitureDescription(reader.Id, reader.GetNode("layer").AsItem<global::Models.Model.BuilderLayerDescription.IBuilderLayerDescription>("builder_layers"), reader.GetNode("character").AsItem<global::Models.Model.CharacterDescription.ICharacterDescription>("characters"), reader.TryGetNode("limit").AsInt(1), reader.TryGetNode("can_be_placed_on_another").AsBool(false), reader.TryGetNode("can_hold_another").AsBool(false), reader.TryGetNode("occupy_grid").AsBool(false), reader.TryGetNode("occupy_wall").AsBool(false), reader.TryGetNode("need_visible_wall").AsBool(false), reader.GetNode("states").BuildArray<global::Models.Model.BuilderFurnitureState.IBuilderFurnitureStateDescription>(), reader.TryGetNode("local_rotation_angle_step").AsFloat(90f), reader.TryGetNode("popularity").AsInt(0), reader.TryGetNode("loot_resource").TryAsItem<global::Framework.Legacy.Ecs.Resource.IResourceDescription>("resources"), reader.TryGetNode("loot_amount").AsInt(0), reader.TryGetNode("loot_probability").AsFloat(0f), reader.TryGetNode("use_slots_count").AsInt(0), reader.TryGetNode("interact_spells_available").AsBool(false), reader.TryGetNode("occupancy_weight").AsInt(0))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.BuilderShopItemDescription.IBuilderShopItemDescription>(reader =>
            {
                global::Models.Model.FurnitureDescription.IFurnitureDescription furniture = reader.TryGetNode("furniture").TryAsItem<global::Models.Model.FurnitureDescription.IFurnitureDescription>("furniture");
                global::Framework.Legacy.Core.DescriptionReader.IDescriptionReader roomSkinNode = reader.TryGetNode("room_skin");
                return new global::Models.Model.BuilderShopItemDescription.BuilderShopItemDescription(furniture, roomSkinNode.IsNull ? null : roomSkinNode.Build<global::Models.Model.RoomSkinRewardDescription.IRoomSkinRewardDescription>(), reader.GetNode("price_resource").AsItem<global::Framework.Legacy.Ecs.Resource.IResourceDescription>("resources"), reader.GetNode("price").AsInt());
            }));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.BuilderShopSlotDescription.IBuilderShopSlotDescription>(reader => new global::Models.Model.BuilderShopSlotDescription.BuilderShopSlotDescription(reader.Id, reader.GetNode("pool").BuildArray<global::Models.Model.BuilderShopItemDescription.IBuilderShopItemDescription>())));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.BuilderShopDescription.IBuilderShopDescription>(reader => new global::Models.Model.BuilderShopDescription.BuilderShopDescription(reader.Id, reader.GetNode("period").AsLong(), reader.GetNode("slots").BuildDictionary<global::Models.Model.BuilderShopSlotDescription.IBuilderShopSlotDescription>(), reader.GetNode("reroll_resource").AsItem<global::Framework.Legacy.Ecs.Resource.IResourceDescription>("resources"), reader.GetNode("reroll_price").AsInt(), reader.GetNode("required_business_grade").AsInt(), reader.GetNode("battle").AsItem<global::Models.Model.BattleDescription.IBattleDescription>("battles"), reader.GetNode("required_battles").AsCollection<global::Models.Model.BattleDescription.IBattleDescription>("battles"))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.BuilderLayerDescription.IBuilderLayerDescription>(reader => new global::Models.Model.BuilderLayerDescription.BuilderLayerDescription(reader.Id)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ApartmentDescription.IApartmentDescription>(reader => new global::Models.Model.ApartmentDescription.ApartmentDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.RentedStoragesSettingsDescription.IRentedStoragesSettingsDescription>(reader => new global::Models.Model.RentedStoragesSettingsDescription.RentedStoragesSettingsDescription(reader.Id, reader.GetNode("price_resource").AsItem<global::Framework.Legacy.Ecs.Resource.IResourceDescription>("resources"), reader.GetNode("reward_resource").AsItem<global::Framework.Legacy.Ecs.Resource.IResourceDescription>("resources"), reader.GetNode("upgrade_resource").AsItem<global::Framework.Legacy.Ecs.Resource.IResourceDescription>("resources"), reader.GetNode("income_percent").AsInt(), reader.GetNode("time").AsLong(), reader.GetNode("rental_storages_role").AsString(), reader.GetNode("rental_storages_instances_count").AsInt(), reader.GetNode("rental_storages_destination_format").AsString(), reader.GetNode("required_business_grade").AsInt(), reader.GetNode("sync_popularity_cooldown").AsLong())));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.BuilderRoomDescription.IBuilderRoomDescription>(reader => new global::Models.Model.BuilderRoomDescription.BuilderRoomDescription(reader.Id, reader.TryGetNode("available_on_apartment_grade").AsInt(0))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.HidingZoneDescription.IHidingZoneDescription>(reader => new global::Models.Model.HidingZoneDescription.HidingZoneDescription(reader.Id, reader.GetNode("width").AsInt(), reader.GetNode("height").AsInt(), reader.GetNode("cell_size").AsFloat(), reader.TryGetNode("offset_x").AsFloat(0f), reader.TryGetNode("offset_y").AsFloat(0f), global::System.Linq.Enumerable.Select(global::System.Linq.Enumerable.Select(reader.TryGetNode("cells").TryAsNodeList(), cellNode => cellNode.AsIntList()), cellNodeList => (cellNodeList[0], cellNodeList[1])))));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.PvpSettingsDescription.IPvpSettingsDescription>(reader => new global::Models.Model.PvpSettingsDescription.PvpSettingsDescription(reader.Id, reader.GetNode("join_start").AsLong(), reader.GetNode("join_period").AsLong(), reader.GetNode("join_time").AsLong(), reader.GetNode("battle").AsItem<global::Models.Model.BattleDescription.IBattleDescription>("battles"), reader.GetNode("price_resource").AsItem<global::Framework.Legacy.Ecs.Resource.IResourceDescription>("resources"), reader.GetNode("price_amount").AsInt(), reader.GetNode("required_business_grade").AsInt(), global::System.Linq.Enumerable.Select(reader.GetNode("bonus_reward_amount_modifier").AsNodeList(), nodeReader =>
            {
                global::System.Collections.Generic.IList<global::Framework.Legacy.Core.DescriptionReader.IDescriptionReader> list = nodeReader.AsNodeList();
                return (list[0].AsInt(), list[1].AsFloat());
            }), reader.GetNode("group_size").AsInt(), reader.GetNode("enough_queue_users_count").AsInt(), reader.GetNode("queue_time").AsLong())));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.PvpRewardsLineReward.IPvpRewardsLineRewardDescription>(reader => new global::Models.Model.PvpRewardsLineReward.PvpRewardsLineRewardDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.PvpRewardsLineLevel.IPvpRewardsLineLevelDescription>(reader => new global::Models.Model.PvpRewardsLineLevel.PvpRewardsLineLevelDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.PvpRewardsLine.IPvpRewardsLineDescription>(reader => new global::Models.Model.PvpRewardsLine.PvpRewardsLineDescription(reader)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.State.IState>(args => new global::Models.Model.State.State(args.Item1, args.Item2, (global::Models.Model.State.IStateDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.FriendRequests.IFriendRequests>(args => new global::Models.Model.FriendRequests.FriendRequests(args.Item1, args.Item2, (global::Models.Model.Friend.IFriendDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.Tag.ITags>(args => new global::Models.Model.Tag.Tags(args.Item1, args.Item2, (global::Models.Model.Tag.ITagDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.Tag.ITagModel>(args => new global::Models.Model.Tag.TagModel(args.Item1, args.Item2, (global::Models.Model.Tag.ITagDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.ClanInfo.IClanInfo>(args => new global::Models.Model.ClanInfo.ClanInfo(args.Item1, args.Item2, (global::Models.Model.ClanDescription.IClanDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.ClanMembers.IClanMembers>(args => new global::Models.Model.ClanMembers.ClanMembers(args.Item1, args.Item2, (global::Models.Model.ClanMembers.IClanMembersDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.ClanCreate.IClanCreate>(args => new global::Models.Model.ClanCreate.ClanCreate(args.Item1, args.Item2, (global::Models.Model.ClanDescription.IClanDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.ClanDelete.IClanDelete>(args => new global::Models.Model.ClanDelete.ClanDelete(args.Item1, args.Item2, (global::Models.Model.ClanDescription.IClanDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.ClanRequests.IClanRequests>(args => new global::Models.Model.ClanRequests.ClanRequests(args.Item1, args.Item2, (global::Models.Model.ClanRequests.IClanRequestsDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.ClanInvites.IClanInvites>(args => new global::Models.Model.ClanInvites.ClanInvites(args.Item1, args.Item2, (global::Models.Model.ClanRequests.IClanRequestsDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.BattleCharacters.IBattleCharacters>(args => new global::Models.Model.BattleCharacters.BattleCharacters(args.Item1, args.Item2, (global::Models.Model.Tag.ITagDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.Slot.ISlot>(args => new global::Models.Model.Slot.Slot(args.Item1, args.Item2, (global::Models.Model.Slot.ISlotDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.Inbox.IInbox>(args => new global::Models.Model.Inbox.Inbox(args.Item1, args.Item2, (global::Models.Model.Inbox.IInboxDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.Gacha.IGacha>(args => new global::Models.Model.Gacha.Gacha(args.Item1, args.Item2, (global::Models.Model.Gacha.IGachaDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.SpellSlot.ISpellSlot>(args => new global::Models.Model.SpellSlot.SpellSlot(args.Item1, args.Item2, (global::Models.Model.SpellSlot.ISpellSlotDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.ItemsCollection.IItemsCollection>(args => new global::Models.Model.ItemsCollection.ItemsCollection(args.Item1, args.Item2, (global::Models.Model.ItemsCollection.IItemsCollectionDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.DoubleResource.IDoubleResource>(args => new global::Models.Model.DoubleResource.DoubleResource(args.Item1, args.Item2, (global::Models.Model.DoubleResource.IDoubleResourceDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.CumulativePackItem.ICumulativePackItem>(args => new global::Models.Model.CumulativePackItem.CumulativePackItem(args.Item1, args.Item2, (global::Models.Model.CumulativePackDescription.ICumulativePackDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.CumulativePacks.ICumulativePacks>(args => new global::Models.Model.CumulativePacks.CumulativePacks(args.Item1, args.Item2, (global::Models.Model.CumulativePackDescription.ICumulativePackDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.SpellTarget.ISpellTarget>(args => new global::Models.Model.SpellTarget.SpellTarget(args.Item1, args.Item2, (global::Models.Model.SpellTargetsSettingsDescription.ISpellTargetsSettingsDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.SelectedSkin.ISelectedSkin>(args => new global::Models.Model.SelectedSkin.SelectedSkin(args.Item1, args.Item2, (global::Models.Model.SkinGroup.ISkinGroupDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.SkinScheme.ISkinScheme>(args => new global::Models.Model.SkinScheme.SkinScheme(args.Item1, args.Item2, (global::Models.Model.SkinScheme.ISkinSchemeDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.Appearance.IAppearance>(args => new global::Models.Model.Appearance.Appearance(args.Item1, args.Item2, (global::Models.Model.AppearanceDescription.IAppearanceDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.UnlockedSkins.IUnlockedSkins>(args => new global::Models.Model.UnlockedSkins.UnlockedSkins(args.Item1, args.Item2, (global::Models.Model.SkinGroup.ISkinGroupDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.DormitoryRent.IDormitoryRent>(args => new global::Models.Model.DormitoryRent.DormitoryRent(args.Item1, args.Item2, (global::Models.Model.DormitoryRent.IDormitoryRentDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.MapPoint.IMapPoint>(args => new global::Models.Model.MapPoint.MapPoint(args.Item1, args.Item2, (global::Models.Model.MapPoint.IMapPointDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.SlumTask.ISlumTask>(args => new global::Models.Model.SlumTask.SlumTask(args.Item1, args.Item2, (global::Models.Model.SlumDescription.ISlumDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.DescribedLong.IDescribedLong>(args => new global::Models.Model.DescribedLong.DescribedLong(args.Item1, args.Item2, (global::Models.Model.DescribedLong.ILongDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.WorkbenchSlot.IWorkbenchSlot>(args => new global::Models.Model.WorkbenchSlot.WorkbenchSlot(args.Item1, args.Item2, (global::Models.Model.WorkbenchSlot.IWorkbenchSlotDescription)args.Item3, args.Item2.Context.References.Get<global::Models.Model.SlotWorkbench.ISlotWorkbenchDescription>("slot_workbenches"))));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.CraftRecipesPoolsGroup.ICraftRecipesPoolsGroup>(args => new global::Models.Model.CraftRecipesPoolsGroup.CraftRecipesPoolsGroup(args.Item1, args.Item2, (global::Models.Model.CraftRecipesPoolsGroup.ICraftRecipesPoolsGroupDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.RentedStorage.IRentedStorage>(args => new global::Models.Model.RentedStorage.RentedStorage(args.Item1, args.Item2, (global::Models.Model.RentedStorage.IRentedStorageDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.RewardsBox.IRewardsBox>(args => new global::Models.Model.RewardsBox.RewardsBox(args.Item1, args.Item2, (global::Models.Model.RewardsBox.IRewardsBoxDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.Contracts.Contract.IContract>(args => new global::Models.Model.Contracts.Contract.Contract(args.Item1, args.Item2, (global::Models.Model.Contracts.Contract.IContractDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.CurrentDailyShop.ICurrentDailyShopSlot>(args => new global::Models.Model.CurrentDailyShop.CurrentDailyShopSlot(args.Item1, args.Item2, (global::Models.Model.DailyShop.IDailyShopSlotDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.DailyShop.IDailyShopSlot>(args => new global::Models.Model.DailyShop.DailyShopSlot(args.Item1, args.Item2, (global::Models.Model.DailyShop.IDailyShopSlotDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.BuilderShopSlot.IBuilderShopSlot>(args => new global::Models.Model.BuilderShopSlot.BuilderShopSlot(args.Item1, args.Item2, (global::Models.Model.BuilderShopSlotDescription.IBuilderShopSlotDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.BuilderLimit.IBuilderLimit>(args => new global::Models.Model.BuilderLimit.BuilderLimit(args.Item1, args.Item2, (global::Models.Model.FurnitureDescription.IFurnitureDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.RentedOutStorage.IRentedOutStorage>(args => new global::Models.Model.RentedOutStorage.RentedOutStorage(args.Item1, args.Item2, (global::Models.Model.RentalPlanDescription.IRentalPlanDescription)args.Item3)));
            factories.Register(new global::Framework.Legacy.Ecs.Factory.DescribedModelFactory<global::Models.Model.BuilderRoom.IBuilderRoom>(args => new global::Models.Model.BuilderRoom.BuilderRoom(args.Item1, args.Item2, (global::Models.Model.BuilderRoomDescription.IBuilderRoomDescription)args.Item3)));
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.Vector2Description.IVector2Description> factory3 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.Vector2Description.IVector2Description>();
            factories.Register(factory3);
            Vector2Description(factory3);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.Int2Description.IInt2Description> factory4 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.Int2Description.IInt2Description>();
            factories.Register(factory4);
            Int2Description(factory4);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.WorldServiceDescription.IWorldServiceDescription> factory5 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.WorldServiceDescription.IWorldServiceDescription>();
            factories.Register(factory5);
            WorldServiceDescription(factory5);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.SpellTarget.ISpellTargetDescription> factory6 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.SpellTarget.ISpellTargetDescription>();
            factories.Register(factory6);
            SpellTargetDescription(factory6);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.SpellTargetSelector.ISpellTargetSelector> factory7 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.SpellTargetSelector.ISpellTargetSelector>();
            factories.Register(factory7);
            SpellTargetSelector(factory7);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.EntityFilter.IEntityFilterDescription> factory8 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.EntityFilter.IEntityFilterDescription>();
            factories.Register(factory8);
            EntityFilterDescription(factory8);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.Inventory.IInventoryDescription> factory9 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.Inventory.IInventoryDescription>();
            factories.Register(factory9);
            InventoryDescription(factory9);
            global::Framework.Legacy.Ecs.Factory.TypedModelFactory<global::Models.Model.Inventory.IInventory> factory10 = new global::Framework.Legacy.Ecs.Factory.TypedModelFactory<global::Models.Model.Inventory.IInventory>();
            factories.Register(factory10);
            Inventory(factory10);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.DurabilityLossDescription.IDurabilityLossDescription> factory11 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.DurabilityLossDescription.IDurabilityLossDescription>();
            factories.Register(factory11);
            DurabilityLossDescription(factory11);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.HealthHistoryWriter.IHealthHistoryWriterDescription> factory12 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.HealthHistoryWriter.IHealthHistoryWriterDescription>();
            factories.Register(factory12);
            HealthHistoryWriterDescription(factory12);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.SpellSelector.ISpellSelectorDescription> factory13 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.SpellSelector.ISpellSelectorDescription>();
            factories.Register(factory13);
            SpellSelectorDescription(factory13);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.DeathrattleEffect.IDeathrattleEffectDescription> factory14 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.DeathrattleEffect.IDeathrattleEffectDescription>();
            factories.Register(factory14);
            DeathrattleEffectDescription(factory14);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.SpellDamageModifier.ISpellDamageModifierDescription> factory15 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.SpellDamageModifier.ISpellDamageModifierDescription>();
            factories.Register(factory15);
            SpellDamageModifierDescription(factory15);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.SpawnDescription.ISpawnDescription> factory16 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.SpawnDescription.ISpawnDescription>();
            factories.Register(factory16);
            SpawnDescription(factory16);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.SpellAction.ISpellAction> factory17 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.SpellAction.ISpellAction>();
            factories.Register(factory17);
            SpellAction(factory17);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.LocationInitializer.ILocationInitializer> factory18 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.LocationInitializer.ILocationInitializer>();
            factories.Register(factory18);
            LocationInitializer(factory18);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.DamageModifier.IDamageModifierDescription> factory19 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.DamageModifier.IDamageModifierDescription>();
            factories.Register(factory19);
            DamageModifierDescription(factory19);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.SpellFilter.ISpellFilterDescription> factory20 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.SpellFilter.ISpellFilterDescription>();
            factories.Register(factory20);
            SpellFilterDescription(factory20);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.CoinsAwardRules.IResourceIncrementMigrationRuleDescription> factory21 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.CoinsAwardRules.IResourceIncrementMigrationRuleDescription>();
            factories.Register(factory21);
            ResourceMigrationDescriptions(factory21);
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.CoinsAwardRules.IDotaGachaTransactionDescription>(reader => new global::Models.Model.CoinsAwardRules.DotaGachaTransactionDescription(reader)));
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Converter.IConverterDescription> factory22 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Converter.IConverterDescription>();
            factories.Register(factory22);
            ConverterDescriptions(factory22);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.BuffDescription.IBuffDescription> factory23 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.BuffDescription.IBuffDescription>();
            factories.Register(factory23);
            BuffDescriptions(factory23);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.SpellPositionSelector.ISpellPositionSelector> factory24 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.SpellPositionSelector.ISpellPositionSelector>();
            factories.Register(factory24);
            SpellPositionSelector(factory24);
            global::Models.Factory.EntityFactory factory25 = new global::Models.Factory.EntityFactory();
            factories.Register(factory25);
            Entities(factory25);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.SpellCustomScripts.ISpellCustomScriptDescription> factory26 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.SpellCustomScripts.ISpellCustomScriptDescription>();
            factories.Register(factory26);
            SpellCustomScriptDescriptions(factory26);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.SpellCast.ExecutionActions.Descriptions.ISpellExecutionActionDescription> factory27 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.SpellCast.ExecutionActions.Descriptions.ISpellExecutionActionDescription>();
            factories.Register(factory27);
            SpellActionDescription(factory27);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.Gacha.IGachaDescription> factory28 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.Gacha.IGachaDescription>();
            factories.Register(factory28);
            GachaDescriptionRegister(factory28);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Rewards.ISyncReward> factory29 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Rewards.ISyncReward>();
            factories.Register(factory29);
            RewardDescriptionRegister(factory29);
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Resources.ExperienceLevelDescription>(reader => new global::Models.Resources.ExperienceLevelDescription(reader)));
            global::Models.Amounts.AmountDescriptionFactory factory30 = new global::Models.Amounts.AmountDescriptionFactory();
            factories.Register(factory30);
            AmountDescriptionRegister(factory30);
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Requirements.ISyncRequirement> factory31 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Requirements.ISyncRequirement>();
            factories.Register(factory31);
            RequirementDescriptionRegister(factory31);
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.SyncActions.ISyncAction>(reader => new global::Models.SyncActions.SimpleSyncAction(reader)));
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Prices.ISyncPrice> factory32 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Prices.ISyncPrice>();
            factories.Register(factory32);
            PriceDescriptionRegister(factory32);
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Subscriptions.ISubscriptionDescription>(reader => new global::Models.Model.Subscriptions.SubscriptionDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.ClanCoop.ClanCoopDescription>(reader => new global::Models.Model.ClanCoop.ClanCoopDescription(reader)));
            global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.SpawnCharacterDescription.CharactersSpawnDescription> factory33 = new global::Framework.Legacy.Core.Factory.TypedDescriptionFactory<global::Models.Model.SpawnCharacterDescription.CharactersSpawnDescription>();
            factories.Register(factory33);
            CharactersSpawnDescription(factory33);
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.SpawnCharacterDescription.CharactersSpawnDataDescription>(reader => new global::Models.Model.SpawnCharacterDescription.CharactersSpawnDataDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.SpawnCharacterDescription.RandomCharacterSpawnDescription>(reader => new global::Models.Model.SpawnCharacterDescription.RandomCharacterSpawnDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.CharacterDescription.CharacterLocationTriggersDescription>(reader => new global::Models.Model.CharacterDescription.CharacterLocationTriggersDescription(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Ratings.Description.ClientTournamentRule>(reader => new global::Models.Model.Ratings.Description.ClientTournamentRule(reader)));
            factories.Register(new global::Framework.Legacy.Core.Factory.DescriptionFactory<global::Models.Model.Location.Spawners.RandomSpawnerLocationInitializerMember>(reader => new global::Models.Model.Location.Spawners.RandomSpawnerLocationInitializerMember(reader)));
        }

        // PORTED_RVA: 0x8ab68e8
        private void PriceDescriptionRegister(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Prices.ISyncPrice> factory)
        {
            factory.Register("", reader => new global::Models.Prices.EmptyPrice(reader));
            factory.Register("free", reader => new global::Models.Prices.EmptyPrice(reader));
            factory.Register("empty", reader => new global::Models.Prices.EmptyPrice(reader));
            factory.Register("infinity", reader => new global::Models.Prices.InfinityPrice(reader));
            factory.Register("resource", reader => new global::Models.Prices.ResourcePrice(reader));
            factory.Register("composite", reader => new global::Models.Prices.CompositePrice(reader));
            factory.Register("requirement", reader => new global::Models.Prices.RequirementPrice(reader));
        }

        // PORTED_RVA: 0x8ab576c
        private void RequirementDescriptionRegister(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Requirements.ISyncRequirement> factory)
        {
            factory.Register("", reader => new global::Models.Requirements.TrueRequirement(reader));
            factory.Register("true", reader => new global::Models.Requirements.TrueRequirement(reader));
            factory.Register("false", reader => new global::Models.Requirements.FalseRequirement(reader));
            factory.Register("external", reader => new global::Models.Requirements.ExternalRequirement(reader));
            factory.Register("resource", reader => new global::Models.Requirements.ResourceRequirement(reader));
            factory.Register("not", reader => new global::Models.Requirements.NotRequirement(reader));
            factory.Register("and", reader => new global::Models.Requirements.AndRequirement(reader));
            factory.Register("or", reader => new global::Models.Requirements.OrRequirement(reader));
            factory.Register("operation", reader => new global::Models.Requirements.OperationRequirement(reader));
            factory.Register("has_mercenary", reader => new global::Models.Requirements.HasMercenaryRequirement(reader));
            factory.Register("mercenary_grade", reader => new global::Models.Requirements.MercenaryGradeRequirement(reader));
            factory.Register("mercenary_level", reader => new global::Models.Requirements.MercenaryLevelRequirement(reader));
            factory.Register("has_enough_mercenary_contract", reader => new global::Models.Requirements.HasEnoughMercenaryContractRequirement(reader));
            factory.Register("building_exist", reader => new global::Models.Requirements.PrimitiveBuildingExistRequirement(reader));
            factory.Register("drone_exists", reader => new global::Models.Requirements.Drone.DroneExistsRequirement(reader));
            factory.Register("drone_module_exists", reader => new global::Models.Requirements.Drone.DroneModuleExistsRequirement(reader));
            factory.Register("check_mark", reader => new global::Models.Requirements.CheckMarkRequirement(reader));
            factory.Register("battler_mission_complete", reader => new global::Models.Requirements.BattlerMissionCompleteRequirement(reader));
            factory.Register("scheduled_versioned_active", reader => new global::Models.Requirements.ScheduledVersionedActiveRequirement(reader));
        }

        // PORTED_RVA: 0x8ab4988
        private void AmountDescriptionRegister(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Amounts.ISyncAmount> factory)
        {
            factory.Register("", reader => new global::Models.Amounts.SingleAmount(reader));
            factory.Register("single", reader => new global::Models.Amounts.SingleAmount(reader));
            factory.Register("primitive", reader => new global::Models.Amounts.PrimitiveAmount(reader));
            factory.Register("resource", reader => new global::Models.Amounts.ResourceAmount(reader));
            factory.Register("sum", reader => new global::Models.Amounts.SumAmount(reader));
            factory.Register("mult", reader => new global::Models.Amounts.MultAmount(reader));
            factory.Register("div", reader => new global::Models.Amounts.DivAmount(reader));
            factory.Register("mod", reader => new global::Models.Amounts.ModAmount(reader));
            factory.Register("negative", reader => new global::Models.Amounts.NegativeAmount(reader));
            factory.Register("requirement", reader => new global::Models.Amounts.RequirementAmount(reader));
            factory.Register("requirement_multy", reader => new global::Models.Amounts.RequirementMultyAmount(reader));
            factory.Register("gacha_opens_count", reader => new global::Models.Amounts.GachaOpensCountAmount(reader));
            factory.Register("gacha_overall_opens_count", reader => new global::Models.Amounts.GachaOverallOpensCountAmount(reader));
            factory.Register("vip_points_added", reader => new global::Models.Amounts.VipPointsAddedAmount(reader));
        }

        // PORTED_RVA: 0x8ab2f6c
        private void RewardDescriptionRegister(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Rewards.ISyncReward> factory)
        {
            factory.Register("", reader => new global::Models.Rewards.EmptyReward(reader));
            factory.Register("empty", reader => new global::Models.Rewards.EmptyReward(reader));
            factory.Register("probability", reader => new global::Models.Rewards.ProbabilityReward(reader));
            factory.Register("requirement", reader => new global::Models.Rewards.RequirementReward(reader));
            factory.Register("composite", reader => new global::Models.Rewards.CompositeReward(reader));
            factory.Register("inventory_item", reader => new global::Models.Rewards.InventoryItemReward(reader));
            factory.Register("skin", reader => new global::Models.Rewards.SkinReward(reader));
            factory.Register("stall_skin", reader => new global::Models.Rewards.StallSkinReward(reader));
            factory.Register("resource", reader => new global::Models.Rewards.ResourceReward(reader));
            factory.Register("claim_milestones", reader => new global::Models.Rewards.ClaimMilestonesReward(reader));
            factory.Register("transaction_analytics", reader => new global::Models.Rewards.TransactionAnalyticsReward(reader));
            factory.Register("mercenary", reader => new global::Models.Rewards.MercenaryReward(reader));
            factory.Register("mercenary_token", reader => new global::Models.Rewards.MercenaryTokenReward(reader));
            factory.Register("add_experience_to_mercenary", reader => new global::Models.Rewards.AddExperienceToMercenaryReward(reader));
            factory.Register("grade_up_mercenary", reader => new global::Models.Rewards.GradeUpMercenaryReward(reader));
            factory.Register("boost_mercenary_experience", reader => new global::Models.Rewards.BoostMercenaryExperienceReward(reader));
            factory.Register("mercenary_contract", reader => new global::Models.Rewards.MercenaryContractReward(reader));
            factory.Register("client", reader => new global::Models.Rewards.ClientReward(reader));
            factory.Register("add_gacha_opens_count", reader => new global::Models.Rewards.AddGachaOpensCountReward(reader));
            factory.Register("set_gacha_opens_count", reader => new global::Models.Rewards.SetGachaOpensCountReward(reader));
            factory.Register("add_gacha", reader => new global::Models.Rewards.AddGachaReward(reader));
            factory.Register("add_transport", reader => new global::Models.Rewards.AddBattlerTransportReward(reader));
            factory.Register("grade_up_transport", reader => new global::Models.Rewards.GradeUpBattlerTransportReward(reader));
            factory.Register("mercenary_experience", reader => new global::Models.Rewards.MercenaryExperienceReward(reader));
            factory.Register("add_building_to_stash", reader => new global::Models.Rewards.AddBuildingToStashReward(reader));
            factory.Register("create_drone", reader => new global::Models.Rewards.Drone.CreateDroneReward(reader));
            factory.Register("create_drone_module", reader => new global::Models.Rewards.Drone.CreateDroneModuleReward(reader));
            factory.Register("add_mark", reader => new global::Models.Rewards.AddMarkReward(reader));
            factory.Register("set_trophy_road_premium_end_ts", reader => new global::Models.Rewards.Drone.SetTrophyRoadPremiumEndTs(reader));
            factory.Register("random_weight_reward", reader => new global::Models.Rewards.RandomWeightReward.RandomWeightReward(reader));
            factory.Register("reward_with_choice", reader => new global::Models.Model.RewardWithChoice.RewardWithChoiceReward(reader));
        }

        // PORTED_RVA: 0x8ab2bf8
        private void GachaDescriptionRegister(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.Gacha.IGachaDescription> factory)
        {
            factory.Register("", reader => new global::Models.Model.Gacha.DotaGachaDescription(reader));
            factory.Register("dota", reader => new global::Models.Model.Gacha.DotaGachaDescription(reader));
            factory.Register("common", reader => new global::Models.Model.Gacha.CommonGachaDescription(reader));
        }

        // PORTED_RVA: 0x8ab72d0
        public override void ResourceDescription(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Framework.Legacy.Ecs.Resource.IResourceDescription> factory)
        {
            factory.Register("time_range", reader => new global::Models.Resources.TimeRangeLongResourceDescription(reader.Id, reader.GetNode("type").AsString(), reader.GetNode("maximum").AsLong(), reader.GetNode("begin").AsLong(), reader.GetNode("end").AsLong()));
            factory.Register("consumable_reward", reader => new global::Models.Resources.ConsumableRewardResourceDescription(reader.Id, reader.GetNode("type").AsString(), reader.GetNode("period").AsLong(), reader.GetNode("random").AsString(), reader.GetNode("total_reward_range").AsIntList(), reader.GetNode("once_reward_range").AsIntList(), reader.TryGetNode("warmup").AsBool(false)));
            factory.Register("experience", reader => new global::Models.Resources.ExperienceResourceDescription(reader));
            factory.Register("new_expiring", reader => new global::Models.Resources.ExtendedExpiringResourceDescription(reader));
            factory.Register("extended_expiring", reader => new global::Models.Resources.ExtendedExpiringResourceDescription(reader));
            factory.Register("regional_coop_limit", reader => new global::Models.Resources.ExtendedExpiringResourceDescription(reader));
            factory.Register("scheduled_versioned", reader => new global::Models.Resources.ScheduledVersionedResourceDescription(reader));
            factory.Register("scheduled_milestones", reader => new global::Models.Resources.MilestonesResourceDescription(reader));
        }

        // PORTED_RVA: 0x8ab7b44
        public override void Resource(global::Framework.Legacy.Ecs.Factory.ITypedModelFactory<global::Framework.Legacy.Ecs.Resource.IResource> factory)
        {
            factory.Register("time_range", args => new global::Models.Resources.TimeRangeLongResource(args.Item1, args.Item2, (global::Models.Resources.ITimeRangeLongResourceDescription)args.Item3));
            factory.Register("versioned", args => new global::Models.Resources.VersionedResource(args.Item1, args.Item2, (global::Framework.Legacy.Resource.Static.IStaticResourceDescription)args.Item3));
            factory.Register("consumable_reward", args => new global::Models.Resources.ConsumableRewardResource(args.Item1, args.Item2, (global::Models.Resources.IConsumableRewardResourceDescription)args.Item3));
            factory.Register("experience", args => new global::Models.Resources.ExperienceResource(args.Item1, args.Item2, (global::Models.Resources.ExperienceResourceDescription)args.Item3));
            factory.Register("new_expiring", args => new global::Models.Resources.NewExpiringResource(args.Item1, args.Item2, (global::Models.Resources.ExtendedExpiringResourceDescription)args.Item3));
            factory.Register("extended_expiring", args => new global::Framework.Legacy.Resource.Expiring.ExpiringResource(args.Item1, args.Item2, (global::Models.Resources.ExtendedExpiringResourceDescription)args.Item3));
            factory.Register("regional_coop_limit", args => new global::Models.Resources.RegionalCoopLimitResource(args.Item1, args.Item2, (global::Models.Resources.ExtendedExpiringResourceDescription)args.Item3));
            factory.Register("scheduled_versioned", args => new global::Models.Resources.ScheduledVersionedResource<global::Models.Resources.IScheduledVersionedResourceDescription>(args.Item1, args.Item2, (global::Models.Resources.IScheduledVersionedResourceDescription)args.Item3));
            factory.Register("scheduled_milestones", args => new global::Models.Resources.MilestonesResource(args.Item1, args.Item2, (global::Models.Resources.IMilestonesResourceDescription)args.Item3));
        }

        // PORTED_RVA: 0x8ab84b8
        public override void Decoder(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Framework.Legacy.Core.Decoder.IDecoder> factory)
        {
            global::Framework.Legacy.Core.Decoder.IDecoder jsonDecoder = new global::Framework.Legacy.Core.Decoder.JsonDecoder();
            global::Framework.Legacy.Core.Decoder.IDecoder etfDecoder = new global::Framework.Legacy.Core.Decoder.EtfDecoder();
            global::Framework.Legacy.Core.Decoder.IDecoder messagePackDecoder = new global::Framework.Legacy.Core.Decoder.MessagePackDecoder();
            global::Framework.Legacy.Core.Decoder.IDecoder binaryDecoder = new global::Models.Decoder.BinaryDecoder();
            factory.Register("json", reader => jsonDecoder);
            factory.Register("etf", reader => etfDecoder);
            factory.Register("message_pack", reader => messagePackDecoder);
            factory.Register("binary", reader => binaryDecoder);
        }

        // PORTED_RVA: 0x8ab88dc
        public override void Encoder(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Framework.Legacy.Core.Encoder.IEncoder> factory)
        {
            global::Framework.Legacy.Core.Encoder.IEncoder jsonEncoder = new global::Framework.Legacy.Core.Encoder.JsonEncoder();
            global::Framework.Legacy.Core.Encoder.IEncoder etfEncoder = new global::Framework.Legacy.Core.Encoder.EtfEncoder();
            global::Framework.Legacy.Core.Encoder.IEncoder messagePackEncoder = new global::Framework.Legacy.Core.Encoder.MessagePackEncoder();
            global::Framework.Legacy.Core.Encoder.IEncoder binaryEncoder = new global::Models.Encoder.BinaryEncoder();
            factory.Register("json", reader => jsonEncoder);
            factory.Register("etf", reader => etfEncoder);
            factory.Register("message_pack", reader => messagePackEncoder);
            factory.Register("binary", reader => binaryEncoder);
        }

        // PORTED_RVA: 0x8aaa0d8
        private void WorldServiceDescription(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.WorldServiceDescription.IWorldServiceDescription> factory)
        {
            factory.Register("entities", reader => new global::Models.Model.WorldServiceDescription.EntitiesWorldServiceDescription(reader));
            factory.Register("navigation", reader => new global::Models.Model.WorldServiceDescription.NavigationWorldServiceDescription(reader));
            factory.Register("battle", reader => new global::Models.Model.WorldServiceDescription.BattleWorldServiceDescription(reader));
            factory.Register("regular_grid", reader => new global::Models.Model.WorldServiceDescription.RegularGridWorldServiceDescription(reader));
            factory.Register("persistent_entities", reader => new global::Models.Model.WorldServiceDescription.BattleEntitiesGroupWorldServiceDescription(reader));
            factory.Register("builder_entities", reader => new global::Models.Model.WorldServiceDescription.BattleEntitiesGroupWorldServiceDescription(reader));
            factory.Register("inventory_info", reader => new global::Models.Model.WorldServiceDescription.InventoryInfoWorldServiceDescription(reader));
            factory.Register("entities_group", reader => new global::Models.Model.WorldServiceDescription.EntitiesGroupWorldServiceDescription(reader));
            factory.Register("groups", reader => new global::Models.Model.WorldServiceDescription.GroupsWorldServiceDescription(reader));
            factory.Register("location_triggers", reader => new global::Models.Model.WorldServiceDescription.LocationTriggersWorldServiceDescription(reader));
            factory.Register("navgrid_raycaster", reader => new global::Models.Model.WorldServiceDescription.NavGridRaycasterWorldServiceDescription(reader));
        }

        // PORTED_RVA: 0x8aaac4c
        private void SpellTargetDescription(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.SpellTarget.ISpellTargetDescription> factory)
        {
            factory.Register("uid", reader => new global::Models.Model.SpellTarget.UidSpellTargetDescription(reader.Id, reader.GetNode("type").AsString()));
            factory.Register("point", reader => new global::Models.Model.SpellTarget.PointSpellTargetDescription(reader.Id, reader.GetNode("type").AsString()));
            factory.Register("inventory_slot_uid", reader => new global::Models.Model.SpellTarget.InventorySlotUidSpellTargetDescription(reader.Id, reader.GetNode("type").AsString(), reader.GetNode("uid_spell_target").AsString()));
            factory.Register("inventory_slot_point", reader => new global::Models.Model.SpellTarget.InventorySlotPointSpellTargetDescription(reader.Id, reader.GetNode("type").AsString(), reader.GetNode("point_spell_target").AsString()));
            factory.Register("air", reader => new global::Models.Model.SpellTarget.AirSpellTargetDescription(reader.Id, reader.GetNode("type").AsString()));
        }

        // PORTED_RVA: 0x8aab1c0
        private void SpellTargetSelector(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.SpellTargetSelector.ISpellTargetSelector> factory)
        {
            factory.Register("uid", reader => new global::Models.Model.SpellTargetSelector.UidSpellTargetSelector(reader));
            factory.Register("aoe_point", reader => new global::Models.Model.SpellTargetSelector.AoePointSpellTargetSelector(reader));
            factory.Register("aoe_uid", reader => new global::Models.Model.SpellTargetSelector.AoeUidSpellTargetSelector(reader));
            factory.Register("uid_aoe_cone", reader => new global::Models.Model.SpellTargetSelector.UidAoeConeSpellTargetSelector(reader));
            factory.Register("uid_aoe_circle", reader => new global::Models.Model.SpellTargetSelector.UidAoeCircleSpellTargetSelector(reader));
            factory.Register("uid_aoe_circle_multiple_rects", reader => new global::Models.Model.SpellTargetSelector.UidAoeCircleMultipleRectsSpellTargetSelector(reader));
            factory.Register("uid_aoe_rect", reader => new global::Models.Model.SpellTargetSelector.UidAoeRectSpellTargetSelector(reader));
            factory.Register("point_aoe_cone", reader => new global::Models.Model.SpellTargetSelector.PointAoeConeSpellTargetSelector(reader));
            factory.Register("point_aoe_rect", reader => new global::Models.Model.SpellTargetSelector.PointAoeRectSpellTargetSelector(reader));
            factory.Register("point_aoe_circle", reader => new global::Models.Model.SpellTargetSelector.AoePointSpellTargetSelector(reader));
            factory.Register("point_aoe_circle_self_target", reader => new global::Models.Model.SpellTargetSelector.AoePointSpellTargetSelector(reader));
            factory.Register("uid_self", reader => new global::Models.Model.SpellTargetSelector.UidSelfSpellTargetSelector(reader));
            factory.Register("uid_grenade", reader => new global::Models.Model.SpellTargetSelector.GrenadeSpellTargetSelector(reader));
            factory.Register("poison_zone", reader => new global::Models.Model.SpellTargetSelector.PoisonZoneSpellTargetSelector(reader));
        }

        // PORTED_RVA: 0x8aa9cf8
        private void Vector2Description(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.Vector2Description.IVector2Description> factory)
        {
            factory.Register("", reader => new global::Models.Model.Vector2Description.SimpleVector2Description(reader));
            factory.Register("position", reader => new global::Models.Model.Vector2Description.PositionVector2Description());
        }

        // PORTED_RVA: 0x8aa9f6c
        private void Int2Description(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.Int2Description.IInt2Description> factory)
        {
            factory.Register("", reader => new global::Models.Model.Int2Description.SimpleInt2Description(reader));
        }

        // PORTED_RVA: 0x8aabfa4
        private void EntityFilterDescription(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.EntityFilter.IEntityFilterDescription> factory)
        {
            factory.Register("", reader => new global::Models.Model.EntityFilter.SimpleEntityFilterDescription(reader));
            factory.Register("alive", reader => new global::Models.Model.EntityFilter.AliveEntityFilterDescription(reader));
            factory.Register("or", reader => new global::Models.Model.EntityFilter.OrEntityFilterDescription(reader));
            factory.Register("and", reader => new global::Models.Model.EntityFilter.AndEntityFilterDescription(reader));
            factory.Register("character", reader => new global::Models.Model.EntityFilter.CharacterEntityFilterDescription(reader));
            factory.Register("entity", reader => new global::Models.Model.EntityFilter.EntityEntityFilterDescription(reader));
            factory.Register("is_bubble", reader => new global::Models.Model.EntityFilter.IsBubbleEntityFilterDescription(reader));
        }

        // PORTED_RVA: 0x8aac718
        private void InventoryDescription(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.Inventory.IInventoryDescription> factory)
        {
            factory.Register("size", reader => new global::Models.Model.Inventory.SizeInventoryDescription(reader));
            factory.Register("slots", reader => new global::Models.Model.Inventory.SlotsInventoryDescription(reader));
        }

        // PORTED_RVA: 0x8aac98c
        private void Inventory(global::Framework.Legacy.Ecs.Factory.ITypedModelFactory<global::Models.Model.Inventory.IInventory> factory)
        {
            global::System.Collections.Generic.IList<string> sizeInventoriesSlotIdCache = new global::System.Collections.Generic.List<string>();
            factory.Register("size", args => new global::Models.Model.Inventory.SizeInventory(args.Item1, args.Item2, (global::Models.Model.Inventory.ISizeInventoryDescription)args.Item3, sizeInventoriesSlotIdCache));
            factory.Register("slots", args => new global::Models.Model.Inventory.SlotsInventory(args.Item1, args.Item2, (global::Models.Model.Inventory.ISlotsInventoryDescription)args.Item3));
        }

        // PORTED_RVA: 0x8aacc20
        private void DurabilityLossDescription(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.DurabilityLossDescription.IDurabilityLossDescription> factory)
        {
            global::Models.Model.DurabilityLossDescription.IDurabilityLossDescription noDurabilityLossDescription = new global::Models.Model.DurabilityLossDescription.NoDurabilityLossDescription();
            factory.Register("", reader => noDurabilityLossDescription);
            factory.Register("no", reader => noDurabilityLossDescription);
            factory.Register("inventory_slots", reader => new global::Models.Model.DurabilityLossDescription.InventorySlotsDurabilityLossDescription(reader));
        }

        // PORTED_RVA: 0x8aacf50
        private void HealthHistoryWriterDescription(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.HealthHistoryWriter.IHealthHistoryWriterDescription> factory)
        {
            factory.Register("", reader => new global::Models.Model.HealthHistoryWriter.DefaultIndexSpellHealthHistoryWriterDescription(reader.Id, ""));
            factory.Register("default", reader => new global::Models.Model.HealthHistoryWriter.DefaultHealthHistoryWriterDescription(reader.Id, reader.GetNode("type").AsString()));
            factory.Register("bleeding", reader => new global::Models.Model.HealthHistoryWriter.BleedingHealthHistoryWriterDescription(reader.Id, reader.GetNode("type").AsString()));
        }

        // PORTED_RVA: 0x8aad2c4
        private void SpellSelectorDescription(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.SpellSelector.ISpellSelectorDescription> factory)
        {
            factory.Register("", reader => new global::Models.Model.SpellSelector.NullSpellSelectorDescription(reader.Id, ""));
            factory.Register("single", reader => new global::Models.Model.SpellSelector.SingleSpellSelectorDescription(reader.Id, "single", reader.GetNode("spell").AsItem<global::Models.Model.Spell.ISpellDescription>("spells")));
            factory.Register("random_weight", reader => new global::Models.Model.SpellSelector.RandomWeightSpellSelectorDescription(reader.Id, "random_weight", reader.GetNode("spells").AsCollection<global::Models.Model.Spell.ISpellDescription>("spells"), reader.GetNode("weights").AsFloatList()));
            factory.Register("zombie_boss", reader => new global::Models.Model.SpellSelector.ZombieBossSpellSelectorDescription(reader.Id, "zombie_boss", reader.GetNode("melee_distance").AsFloat(), reader.GetNode("slow_effect").AsItem<global::Models.Model.TimeEffect.ITimeEffectDescription>("time_effects"), reader.GetNode("melee").AsItem<global::Models.Model.Spell.ISpellDescription>("spells"), reader.GetNode("range").AsItem<global::Models.Model.Spell.ISpellDescription>("spells"), reader.GetNode("aoe").AsItem<global::Models.Model.Spell.ISpellDescription>("spells"), reader.GetNode("heal").AsItem<global::Models.Model.Spell.ISpellDescription>("spells"), reader.GetNode("state_phase_0").AsInt(), reader.GetNode("state_phase_1").AsInt(), reader.GetNode("state_phase_2").AsInt()));
            factory.Register("zombie_boss_miner", reader => new global::Models.Model.SpellSelector.ZombieBossMinerSpellSelectorDescription(reader.Id, reader.GetNode("type").AsString(), reader.GetNode("main_phase").Build<global::Models.Model.SpellSelector.ISpellSelectorDescription>(), reader.GetNode("fake_death_phase").Build<global::Models.Model.SpellSelector.ISpellSelectorDescription>(), reader.GetNode("enrage_phase").Build<global::Models.Model.SpellSelector.ISpellSelectorDescription>(), reader.GetNode("fake_death_time_effect").AsItem<global::Models.Model.TimeEffect.ITimeEffectDescription>("time_effects"), reader.GetNode("enrage_time_effect").AsItem<global::Models.Model.TimeEffect.ITimeEffectDescription>("time_effects")));
            factory.Register("zombie_boss_miner_parasite", reader => new global::Models.Model.SpellSelector.ZombieBossMinerParasiteSpellSelectorDescription(reader.Id, reader.GetNode("type").AsString(), reader.GetNode("heal").AsItem<global::Models.Model.Spell.ISpellDescription>("spells"), reader.GetNode("suicide").AsItem<global::Models.Model.Spell.ISpellDescription>("spells")));
        }

        // PORTED_RVA: 0x8aad938
        private void DeathrattleEffectDescription(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.DeathrattleEffect.IDeathrattleEffectDescription> factory)
        {
            factory.Register("spawn_character", reader => new global::Models.Model.DeathrattleEffect.SpawnCharacterDeathrattleEffectDescription(reader.Id, reader.GetNode("type").AsString(), reader.GetNode("character").AsItem<global::Models.Model.CharacterDescription.ICharacterDescription>("characters"), reader.GetNode("offset").Build<global::Models.Model.Vector2Description.IVector2Description>(), reader.GetNode("rotation_offset").AsFloat()));
            factory.Register("aoe_circle_damage", reader => new global::Models.Model.DeathrattleEffect.AoeCircleDamageDeathrattleEffectDescription(reader.Id, reader.GetNode("type").AsString(), reader.GetNode("radius").AsFloat(), reader.TryGetNode("target_filter").Build<global::Models.Model.SpellTargetFilter.ISpellTargetFilter>(), reader.Contains("pvp_target_filter") ? reader.TryGetNode("pvp_target_filter").Build<global::Models.Model.SpellTargetFilter.ISpellTargetFilter>() : null, reader.TryGetNode("damage").AsInt(0), reader.TryGetNode("damage_type").Build<global::Models.Model.DamageType.IDamageTypeDescription>()));
        }

        // PORTED_RVA: 0x8ab8d00
        public override void SystemDescription(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Framework.Legacy.Ecs.System.ISystemDescription> factory)
        {
            factory.Register("move", reader => new global::Models.Systems.MoveSystemDescription(reader.Id, reader.GetNode("type").AsString()));
            factory.Register("player_movement_input", reader => new global::Models.Systems.PlayerMovementInputSystemDescription(reader.Id, reader.GetNode("type").AsString()));
            factory.Register("clear_player_input", reader => new global::Models.Systems.ClearPlayerInputSystemDescription(reader.Id, reader.GetNode("type").AsString()));
            factory.Register("spell_cast", reader => new global::Models.Systems.SpellCastSystemDescription(reader.Id, reader.GetNode("type").AsString()));
            factory.Register("spell_cast_finish", reader => new global::Models.Systems.SpellCastFinishSystemDescription(reader.Id, reader.GetNode("type").AsString()));
            factory.Register("stop_cast_input", reader => new global::Models.Systems.StopCastInputSystemDescription(reader.Id, reader.GetNode("type").AsString()));
            factory.Register("target_input", reader => new global::Models.Systems.TargetInputSystemDescription(reader.Id, reader.GetNode("type").AsString()));
            factory.Register("spell_input", reader => new global::Models.Systems.SpellInputSystemDescription(reader.Id, reader.GetNode("type").AsString()));
            factory.Register("stealth_input", reader => new global::Models.Systems.StealthInputSystemDescription(reader.Id, reader.GetNode("type").AsString()));
            factory.Register("stealth_state", reader => new global::Models.Systems.StealthStateSystemDescription(reader.Id, reader.GetNode("type").AsString()));
            factory.Register("stealth", reader => new global::Models.Systems.StealthSystemDescription(reader.Id, reader.GetNode("type").AsString()));
            factory.Register("chat_mode_input", reader => new global::Models.Systems.ChatModeInputSystemDescription(reader.Id, reader.GetNode("type").AsString()));
        }

        // PORTED_RVA: 0x8aadbac
        private void SpellDamageModifierDescription(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.SpellDamageModifier.ISpellDamageModifierDescription> factory)
        {
            factory.Register("", reader => new global::Models.Model.SpellDamageModifier.SimpleSpellDamageModifierDescription(reader.Id, ""));
            factory.Register("simple", reader => new global::Models.Model.SpellDamageModifier.SimpleSpellDamageModifierDescription(reader.Id, "simple"));
            factory.Register("rage_percent", reader => new global::Models.Model.SpellDamageModifier.RagePercentSpellDamageModifierDescription(reader.Id, "rage_percent", reader.GetNode("percent").AsFloat()));
        }

        // PORTED_RVA: 0x8aadf20
        private void SpawnDescription(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.SpawnDescription.ISpawnDescription> factory)
        {
            factory.Register("", reader => new global::Models.Model.SpawnDescription.NullSpawnDescription(reader));
            factory.Register("simple", reader => new global::Models.Model.SpawnDescription.SimpleSpawnDescription(reader));
            factory.Register("is_sync", reader => new global::Models.Model.SpawnDescription.IsSyncSpawnDescription(reader));
            factory.Register("hub", reader => new global::Models.Model.SpawnDescription.HubSpawnDescription(reader));
            factory.Register("pvp", reader => new global::Models.Model.SpawnDescription.PvpSpawnDescription(reader));
        }

        // PORTED_RVA: 0x8aae494
        private void SpellAction(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.SpellAction.ISpellAction> factory)
        {
            factory.Register("open_locked_chest", reader => new global::Models.Model.SpellAction.OpenLockedChestSpellAction(reader));
            factory.Register("remove_from_world", reader => new global::Models.Model.SpellAction.RemoveFromWorldSpellAction(reader));
            factory.Register("award_gathering_resource", reader => new global::Models.Model.SpellAction.AwardGatheringResourceSpellAction(reader));
            factory.Register("pay_gathering_tool_durability", reader => new global::Models.Model.SpellAction.PayGatheringToolDurabilitySpellAction(reader));
            factory.Register("limited_resource", reader => new global::Models.Model.SpellAction.LimitedResourceSpellAction(reader));
            factory.Register("set_limited_resource", reader => new global::Models.Model.SpellAction.SetLimitedResourceSpellAction(reader));
            factory.Register("pay_inventory_item", reader => new global::Models.Model.SpellAction.PayInventoryItemSpellAction(reader));
            factory.Register("remove_time_effect", reader => new global::Models.Model.SpellAction.RemoveTimeEffectSpellAction(reader));
            factory.Register("open_door_location_trigger", reader => new global::Models.Model.SpellAction.OpenDoorTriggerSpellAction(reader));
        }

        // PORTED_RVA: 0x8aaee08
        private void LocationInitializer(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.LocationInitializer.ILocationInitializer> factory)
        {
            factory.Register("character", reader => new global::Models.Model.LocationInitializer.CharacterSpawnerLocationInitializer(reader));
            factory.Register("radiation_background_point", reader => new global::Models.Model.LocationInitializer.RadiationBackgroundPointSpawnerLocationInitializer(reader));
            factory.Register("car_alarm", reader => new global::Models.Model.LocationInitializer.CarAlarmSpawnerLocationInitializer(reader));
            factory.Register("runtime_spawner", reader => new global::Models.Model.LocationInitializer.RuntimeSpawnerLocationInitializer(reader));
            factory.Register("trigger_spawner", reader => new global::Models.Model.LocationInitializer.TriggerSpawnerLocationInitializer(reader));
            factory.Register("poison_zone", reader => new global::Models.Model.LocationInitializer.PoisonZoneSpawnerLocationInitializer(reader));
            factory.Register("external", reader => new global::Models.Model.LocationInitializer.ExternalSpawnerLocationInitializer(reader));
            factory.Register("random", reader => new global::Models.Model.LocationInitializer.RandomSpawnerLocationInitializer(reader));
            factory.Register("composite", reader => new global::Models.Model.LocationInitializer.CompositeSpawnerLocationInitializer(reader));
            factory.Register("location_characters", reader => new global::Models.Model.LocationInitializer.LocationCharactersSpawnerLocationInitializer(reader));
        }

        // PORTED_RVA: 0x8aaf87c
        private void DamageModifierDescription(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.DamageModifier.IDamageModifierDescription> factory)
        {
            factory.Register("", reader => new global::Models.Model.DamageModifier.SimpleDamageModiferDescription(reader.Id, ""));
            factory.Register("simple", reader => new global::Models.Model.DamageModifier.SimpleDamageModiferDescription(reader.Id, reader.GetNode("type").AsString()));
            factory.Register("boss_miner", reader => new global::Models.Model.DamageModifier.BossMinerDamageModifierDescription(reader.Id, reader.GetNode("type").AsString(), reader.GetNode("fake_death_time_effect").AsItem<global::Models.Model.TimeEffect.ITimeEffectDescription>("time_effects"), reader.GetNode("enrage_time_effect").AsItem<global::Models.Model.TimeEffect.ITimeEffectDescription>("time_effects"), reader.GetNode("phase_0_health_limit").AsInt()));
            factory.Register("boss_miner_parasite", reader => new global::Models.Model.DamageModifier.BossMinerParasiteDamageModifierDescription(reader.Id, reader.GetNode("type").AsString(), reader.GetNode("fake_death_time_effect").AsItem<global::Models.Model.TimeEffect.ITimeEffectDescription>("time_effects")));
        }

        // PORTED_RVA: 0x8aafcf0
        private void SpellFilterDescription(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.SpellFilter.ISpellFilterDescription> factory)
        {
            factory.Register("except", reader => new global::Models.Model.SpellFilter.ExceptSpellFilterDescription(reader));
        }

        // PORTED_RVA: 0x8ab705c
        private void CharactersSpawnDescription(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.SpawnCharacterDescription.CharactersSpawnDescription> factory)
        {
            factory.Register("simple", reader => new global::Models.Model.SpawnCharacterDescription.SimpleCharactersSpawnDescription(reader));
            factory.Register("random", reader => new global::Models.Model.SpawnCharacterDescription.RandomCharactersSpawnDescription(reader));
        }

        // PORTED_RVA: 0x8ab9974
        private global::Models.Maths.Int2 ReadInt2(global::Framework.Legacy.Core.DescriptionReader.IDescriptionReader reader)
        {
            global::System.Collections.Generic.IList<int> list = reader.AsIntList();
            return new global::Models.Maths.Int2(list[0], list[1]);
        }

        // PORTED_RVA: 0x8ab9b0c
        private global::Models.Maths.Int2 TryReadInt2(global::Framework.Legacy.Core.DescriptionReader.IDescriptionReader reader, global::Models.Maths.Int2 defaultValue)
        {
            global::System.Collections.Generic.IList<int> list = reader.TryAsIntList();
            if (list.Count > 1)
            {
                return new global::Models.Maths.Int2(list[0], list[1]);
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x8ab9d30
        private global::Models.Maths.Vector2D ReadVector2D(global::Framework.Legacy.Core.DescriptionReader.IDescriptionReader reader)
        {
            global::System.Collections.Generic.IList<float> list = reader.AsFloatList();
            return new global::Models.Maths.Vector2D(list[0], list[1]);
        }

        // PORTED_RVA: 0x8ab9ed8
        private global::Models.Maths.Vector2D TryReadVector2D(global::Framework.Legacy.Core.DescriptionReader.IDescriptionReader reader, global::Models.Maths.Vector2D defaultVector)
        {
            global::System.Collections.Generic.IList<float> list = reader.TryAsFloatList();
            if (list.Count == 2)
            {
                return new global::Models.Maths.Vector2D(list[0], list[1]);
            }
            return defaultVector;
        }

        // PORTED_RVA: 0x8aba104
        private global::System.Collections.Generic.IDictionary<int, int> ReadDictionaryIntInt(global::Framework.Legacy.Core.DescriptionReader.IDescriptionReader reader)
        {
            global::System.Collections.Generic.IDictionary<int, int> dictionary = new global::System.Collections.Generic.Dictionary<int, int>();
            foreach (global::Framework.Legacy.Core.DescriptionReader.IDescriptionReader item in reader.AsNodeList())
            {
                global::System.Collections.Generic.IList<int> list = item.AsIntList();
                dictionary.Add(list[0], list[1]);
            }
            return dictionary;
        }

        // PORTED_RVA: 0x8aafe5c
        private void ResourceMigrationDescriptions(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.CoinsAwardRules.IResourceIncrementMigrationRuleDescription> factory)
        {
            factory.Register("constant", reader => new global::Models.Model.CoinsAwardRules.ConstantResourceIncrementMigrationDescription(reader));
            factory.Register("transactions", reader => new global::Models.Model.CoinsAwardRules.TransactionsResourceIncrementMigrationDescription(reader));
            factory.Register("dota_gacha", reader => new global::Models.Model.CoinsAwardRules.DotaGachaResourceIncrementMigrationDescription(reader));
        }

        // PORTED_RVA: 0x8ab01d0
        private void ConverterDescriptions(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Converter.IConverterDescription> factory)
        {
            factory.Register("table", reader => new global::Models.Converter.TableConverterDescription(reader));
        }

        // PORTED_RVA: 0x8ab033c
        private void BuffDescriptions(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.BuffDescription.IBuffDescription> factory)
        {
            factory.Register("effects", reader => new global::Models.Model.BuffDescription.EffectsBuffDescription(reader));
            factory.Register("short_field", reader => new global::Models.Model.BuffDescription.ShortFieldBuffDescription(reader));
            factory.Register("stats", reader => new global::Models.Model.BuffDescription.StatsBuffDescription(reader));
            factory.Register("max_health", reader => new global::Models.Model.BuffDescription.MaxHealthBuffDescription(reader));
            factory.Register("better_drop", reader => new global::Models.Model.BuffDescription.BetterDropBuffDescription(reader));
        }

        // PORTED_RVA: 0x8ab08b0
        private void SpellPositionSelector(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.SpellPositionSelector.ISpellPositionSelector> factory)
        {
            factory.Register("", reader => new global::Models.Model.SpellPositionSelector.NullSpellPositionSelector(reader.Id, reader.TryGetNode("type").AsString(string.Empty)));
            factory.Register("list", reader => new global::Models.Model.SpellPositionSelector.ListSpellPositionSelector(reader.Id, reader.TryGetNode("type").AsString(string.Empty), reader.GetNode("positions").BuildArray<global::Models.Model.Position.IPositionDescription>()));
            factory.Register("target", reader => new global::Models.Model.SpellPositionSelector.TargetSpellPositionSelector(reader.Id, reader.TryGetNode("type").AsString(string.Empty)));
            factory.Register("owner_offset", reader => new global::Models.Model.SpellPositionSelector.OwnerOffsetPositionSelector(reader.Id, reader.TryGetNode("type").AsString(string.Empty), reader.GetNode("offset").AsFloat(0f)));
        }

        // PORTED_RVA: 0x8aba638
        public override void EntityDescription(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Framework.Legacy.Ecs.Entity.IEntityDescription> factory)
        {
            factory.Register("user", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("user_temp", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("battle_world", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("battle_character", reader => new global::Models.Entities.BattleCharacterEntityDescription(reader));
            factory.Register("enemy", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("spawner", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("clan", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("chest_container", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("loot_container", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("container_door_zombie_boss", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("battle", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("clan_chest", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("workbench", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("fuel_workbench", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("resource_item", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("resource_node", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("resource_node_extended", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("radiation_background_point", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("dormitory", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("car_alarm_container", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("shower", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("slot_workbench", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("quick_rating_group", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("bike", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("furniture", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("pvp_chest", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("party", reader => new global::Models.EntityDescription.PartyEntityDescription(reader));
            factory.Register("runtime_spawner", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("world_object", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("poison_zone", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
            factory.Register("refill_world_object", reader => new global::Models.EntityDescription.EmptyEntityDescription(reader));
        }

        // PORTED_RVA: 0x8ab0d24
        private void Entities(global::Models.Factory.IEntityFactory factory)
        {
            factory.Register("battle_character", args => new global::Models.Entities.BattleCharacterEntity(args.Item1, (global::Models.Entities.BattleCharacterEntityDescription)args.Item2, args.Item3));
            factory.Register("enemy", args => new global::Models.Entities.EnemyEntity(args.Item1, args.Item2, args.Item3));
            factory.Register("spawner", args => new global::Models.Entities.SpawnerEntity(args.Item1, args.Item2, args.Item3));
            factory.Register("chest_container", args => new global::Models.Entities.ChestContainerEntity(args.Item1, args.Item2, args.Item3));
            factory.Register("loot_container", args => new global::Models.Entities.LootContainerEntity(args.Item1, args.Item2, args.Item3));
            factory.Register("container_door_zombie_boss", args => new global::Models.Entities.ContainerDoorZombieBossEntity(args.Item1, args.Item2, args.Item3));
            factory.Register("clan_chest", args => new global::Models.Entities.ClanChestEntity(args.Item1, args.Item2, args.Item3));
            factory.Register("resource_item", args => new global::Models.Entities.ResourceItemEntity(args.Item1, args.Item2, args.Item3));
            factory.Register("resource_node", args => new global::Models.Entities.ResourceNodeEntity(args.Item1, args.Item2, args.Item3));
            factory.Register("resource_node_extended", args => new global::Models.Entities.ResourceNodeExtendedEntity(args.Item1, args.Item2, args.Item3));
            factory.Register("radiation_background_point", args => new global::Models.Entities.RadiationBackgroundPointEntity(args.Item1, args.Item2, args.Item3));
            factory.Register("car_alarm_container", args => new global::Models.Entities.CarAlarmContainerEntity(args.Item1, args.Item2, args.Item3));
            factory.Register("shower", args => new global::Models.Entities.ShowerEntity(args.Item1, args.Item2, args.Item3));
            factory.Register("quick_rating_group", args => new global::Models.Entities.QuickRatingGroupEntity(args.Item1, args.Item2, args.Item3));
            factory.Register("bike", args => new global::Models.Entities.BikeEntity(args.Item1, args.Item2, args.Item3));
            factory.Register("furniture", args => new global::Models.Entities.FurnitureEntity(args.Item1, args.Item2, args.Item3));
            factory.Register("pvp_chest", args => new global::Models.Entities.PvpChestEntity(args.Item1, args.Item2, args.Item3));
            factory.Register("runtime_spawner", args => new global::Models.Entities.RuntimeSpawnerEntity(args.Item1, args.Item2, args.Item3));
            factory.Register("world_object", args => new global::Models.Entities.WorldObjectEntity(args.Item1, args.Item2, args.Item3));
            factory.Register("poison_zone", args => new global::Models.Entities.PoisonZoneEntity(args.Item1, args.Item2, args.Item3));
            factory.Register("refill_world_object", args => new global::Models.Entities.WorldObjectEntity(args.Item1, args.Item2, args.Item3));
        }

        // PORTED_RVA: 0x8ab2010
        private void SpellCustomScriptDescriptions(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.SpellCustomScripts.ISpellCustomScriptDescription> factory)
        {
            factory.Register("", reader => null);
            factory.Register("take_shower", reader => new global::Models.Model.SpellCustomScripts.TakeShowerSpellCustomScriptDescription(reader.Id, reader.GetNode("type").AsString(), reader.GetNode("inventory").AsItem<global::Models.Model.Inventory.IInventoryDescription>("inventories"), reader.GetNode("quick_slot_inventory").AsItem<global::Models.Model.Inventory.IInventoryDescription>("inventories"), reader.GetNode("quick_slots").AsCollection<global::Models.Model.Slot.ISlotDescription>("slots"), reader.GetNode("price_item").AsItem<global::Models.Model.InventoryItem.IInventoryItemDescription>("inventory_items"), reader.GetNode("price_amount").AsInt(), reader.GetNode("reward_item").AsItem<global::Models.Model.InventoryItem.IInventoryItemDescription>("inventory_items"), reader.GetNode("reward_amount").AsInt()));
            factory.Register("loot_furniture", reader => new global::Models.Model.SpellCustomScripts.LootFurnitureSpellCustomScriptDescription(reader.Id, reader.GetNode("type").AsString(), reader.GetNode("limit_resource").AsItem<global::Framework.Legacy.Ecs.Resource.IResourceDescription>("resources"), reader.GetNode("contract").AsItem<global::Models.Model.Contracts.Contract.IContractDescription>("contracts")));
            factory.Register("consume_furniture", reader => new global::Models.Model.SpellCustomScripts.ConsumeFurnitureSpellCustomScriptDescription(reader.Id, reader.GetNode("type").AsString(), reader.GetNode("need_resource").AsString(), reader.GetNode("need_threshold").AsInt()));
            factory.Register("occupy_furniture", reader => new global::Models.Model.SpellCustomScripts.OccupyFurnitureSpellCustomScriptDescription(reader.Id, reader.GetNode("type").AsString(), reader.GetNode("is_interact").AsBool()));
            factory.Register("multiple", reader => new global::Models.Model.SpellCustomScripts.MultipleSpellCustomScriptDescription(reader.Id, reader.GetNode("type").AsString(), reader.GetNode("scripts").BuildArray<global::Models.Model.SpellCustomScripts.ISpellCustomScriptDescription>()));
            factory.Register("urination_furniture", reader => new global::Models.Model.SpellCustomScripts.UrinationFurnitureSpellCustomScriptDescription(reader.Id, reader.GetNode("type").AsString(), reader.GetNode("urine_level_resource").AsString(), reader.GetNode("min_need_level").AsInt()));
        }

        // PORTED_RVA: 0x8ab2784
        private void SpellActionDescription(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.SpellCast.ExecutionActions.Descriptions.ISpellExecutionActionDescription> factory)
        {
            factory.Register("rotate_to_target", reader => new global::Models.SpellCast.ExecutionActions.Descriptions.RotateToTargetSpellExecutionActionDescription(reader));
            factory.Register("time_effect", reader => new global::Models.SpellCast.ExecutionActions.Descriptions.TimeEffectSpellExecutionActionDescription(reader));
            factory.Register("death", reader => new global::Models.SpellCast.ExecutionActions.Descriptions.DeathSpellExecutionActionDescription(reader));
            factory.Register("character_state", reader => new global::Models.SpellCast.ExecutionActions.Descriptions.CharacterStateSpellExecutionActionDescription(reader));
        }

        // PORTED_RVA: 0x8aa9a84
        private void TimeSpanDescriptionRegister(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Resources.ITimeSpanDescription> factory)
        {
            factory.Register("simple", reader => new global::Models.Resources.SimpleTimeSpanDescription(reader));
            factory.Register("global_timer", reader => new global::Models.Resources.GlobalTimerTimeSpanDescription(reader));
        }

        // PORTED_RVA: 0x8aa9810
        private void GlobalTimerDescriptionRegister(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Models.Model.GlobalTimers.IGlobalTimerDescription> factory)
        {
            factory.Register("fixed", reader => new global::Models.Model.GlobalTimers.FixedGlobalTimerDescription(reader));
            factory.Register("periodic", reader => new global::Models.Model.GlobalTimers.PeriodicGlobalTimerDescription(reader));
        }

        // PORTED_RVA: 0x8abc054
        public GameEcsConfig()
        {
        }
    }
}
