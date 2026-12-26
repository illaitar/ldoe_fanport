// PORTED_CLASS: Client.Models.References.IClientReferences
namespace Client.Models.References
{
    public interface IClientReferences
    {
        global::System.Collections.Generic.IDictionary<string, object> PlayerNode { get; }
        global::Assets.Core.Game.Battle.Gui.Tooltip.WeaponModulesTooltipRarityViewDescription WeaponModulesTooltipRarityViewDescription { get; }
        global::Assets.Core.Game.Battle.Quests.QuestsTasksViewDescription QuestsTasksViewDescription { get; }
        global::Assets.Core.Game.Battle.Quests.QuestsCharacterUIViewDescription QuestsCharacterUiViewDescription { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Scene.View.GameSceneView> SceneViews { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Scenes.SceneUnloadResolver> SceneUnloadResolvers { get; }
        global::Assets.Core.Models.Audio.AudioViews AudioViews { get; }
        global::Assets.Core.Models.Video.VideoViews VideoViews { get; }
        global::Assets.Core.Models.Content.ContentViews ContentViews { get; }
        global::Assets.Core.Manager.RarityTermsDescription RarityTerms { get; }
        global::Assets.Core.Models.InventoryModels.Inventory.View.InventoryViews InventoryViews { get; }
        global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackViews InventoryStackViews { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.LootObjects.Views.LootObjectView> LootObjectViews { get; }
        global::Assets.Core.Models.DragBoxObjects.Views.DragBoxObjectViews DragBoxObjectViews { get; }
        global::Assets.Core.Models.ResourceObjects.Views.ResourceObjectViews ResourceObjectViews { get; }
        global::Assets.Core.Models.Weapon.Views.WeaponViews WeaponViews { get; }
        global::Assets.Core.Models.Builder.Building.Views.StructureViews GradesViews { get; }
        global::Assets.Core.Models.Builder.Building.Views.StructureViews FurnitureViews { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Building.Views.CommunicationView> CommunicationViews { get; }
        global::Assets.Core.Models.Avatar.View.DeathAnimationViews DeathAnimationViews { get; }
        global::Assets.Core.Models.Builder.Building.Views.CollectionViews CollectionViews { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.ShopViewDescription> ShopViews { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.Packs.ShopPackViewDescriptionBase> ShopPacks { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.Packs.ShopPackViewDescriptionBase> RfmPatchedPacks { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView> LocationDecorObjectViews { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DecorObjects.Views.RandomDecorView> RandomDecorViews { get; }
        global::Assets.Core.Models.Horde.View.HordeViews HordeViews { get; set; }
        global::Assets.Core.Models.Transport.View.TransportViews TransportViews { get; }
        global::Assets.Core.Game.Battle.Location.Generation.LocationTriggerObjectViews LocationTriggerObjectViews { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Avatar.View.AvatarViewDescription> AvatarsView { get; }
        global::Assets.Core.Models.Avatar.View.RareAvatarColorsViewDescription RareAvatarColors { get; }
        global::Assets.Core.Game.Dialogs.Inventory.Halloween.GraveDialogViewDescription GraveDialogViewDescription { get; }
        global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Tutorial.TutorialDescription TutorialDescription { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Recipe.RecipeViewDescription> RecipesView { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Tool.ToolViewDescription> ToolsView { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Location.LocationViewDescription> LocationsView { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Location.AutoPassingLocationViewDescription> AutopassingLocationViews { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.GlobalMap.Models.GlobalMapViewDescription> GlobalMapsView { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Generator.ObjectPriceViews> BunkerObjectViews { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Healer.View.HealerView> HealerViews { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Avatar.View.AvatarDeathAnimations.AvatarDeathAnimationsViewDescription> AvatarDeathAnimationViews { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Workbench.View.IWorkbenchView> WorkbenchesView { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Users.LocationObject.View.LocationObjectViewDescription> LocationObjectsViews { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Users.ObjectComponents.IObjectComponentDescription> LocationObjectComponents { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DeepLink.DeepLink> DeepLinks { get; }
        global::Assets.Core.Models.Location.PointOfInterestSpawnScenariosDescription PointOfInterestSpawnScenarios { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Location.LocationStructureDescription> LocationStructureDescriptions { get; }
        global::Assets.Core.Models.Location.LocationStructureSettingsDescription LocationStructureSettingsDescription { get; }
        global::System.Collections.Generic.IDictionary<string, global::Assets.Core.Models.Location.LocationDescription> Locations { get; }
        global::System.Collections.Generic.IDictionary<string, global::Assets.Core.Models.Location.LocationLiteDescription> LocationLites { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Dialogs.FurnitureSpecializationDialog.FurnitureSpecializationDescription> FurnitureSpecializationViews { get; set; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Battle.BehaviourTreeDescription> TutorialScenario { get; set; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Location.GroundSettingsDescription> GroundSettings { get; set; }
        global::Framework.Legacy.Core.Collection.IReadOnlyCollection<global::Models.Model.Transaction.IShopActionDescription> Transactions { get; }
        global::Framework.Legacy.Core.Collection.IReadOnlyCollection<global::Models.Model.Transaction.IStoreProductDescription> StoreProducts { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Resources.Description.IResourceDescription> ResourceDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Weapon.WeaponDescription> Weapons { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Tool.ToolDescription> Tools { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Tool.FishingRodDescription> FishingRods { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Items.ItemDescription> Items { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Avatar.AvatarDescription> Avatars { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Research.ResearchDescription> Researches { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Recipe.RecipeDescription> Recipes { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Actions.IActionDescription> Actions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Actions.ShopActionDescription> ShopActionDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonDescription> ButtonDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.InventoryModels.Inventory.InventoryDescription> Inventories { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.InventoryModels.Inventory.InventoryBlackListDescription> InventoriesBlackList { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.InventoryModels.InventoryStack.InventoryStackDescription> InventoryStacks { get; }
        global::Assets.Core.Models.InventoryModels.InventoryStack.ServerAssociatedStacks ServerAssociatedStacks { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.GlobalMap.Models.GlobalMapDescription> GlobalMaps { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Traps.TrapDescription> Traps { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Traps.View.TrapViewDescription> TrapsView { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Grade.IGradeDescription> Grades { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Client.Models.Builder.Building.UpgradeResolvers.IBuildingUpgraderDescription> BuildingUpgraders { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Building.IGradableBuildingDescription> BuilderFoundaments { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Building.IGradableBuildingDescription> BuilderWalls { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Building.ISupplyGradableBuildingDescription> BuilderSupply { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Building.IFurnitureBuildingDescription> BuilderFurnitures { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Workbench.WorkbenchSkipTimerDescription.IWorkbenchSkipTimerDescription> WorkbenchSkipTimers { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Workbench.IWorkbenchRecipeDescription> WorkbenchRecipes { get; }
        global::Assets.Core.Models.Builder.CookingWorkbench.CookingRulesDescription CookingRules { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Workbench.IWorkbenchDescription> Workbenches { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.PlayerInventories.PlayerWorkbenchDescription> PlayerWorkbenches { get; }
        global::Assets.Core.Models.DailyLogin.DailyLoginDescription DailyLogin { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DomainSpecificLanguage.Amount.AmountContainer.IAmountContainer> Amounts { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter.IInventoriesGetterContainer> InventoriesGetters { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DomainSpecificLanguage.Price.PriceContainer.IPriceContainer> Prices { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardContainer.IRewardContainer> Rewards { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementContainer.IRequirementContainer> Requirements { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Manager.GpgsAchievements.GpgsAchievementDescription> GpgsAchievements { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventDescription> GpgsGameStatEvents { get; }
        global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatsSettings GpgsGameStatsSettings { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Collections.IBuildingCollectionDescription> BuilderCollections { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.BuilderCategories.Descriptions.IBuilderCategoryDescription> BuilderCategories { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Horde.IHordeDescription> Hordes { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Trader.ITraderRecipeDescription> TraderRecipes { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Trader.ITraderDescription> Traders { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Effect.IEffectDescription> Effects { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Effect.Views.ViewDescriptions.IEffectViewDescription> EffectViews { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.State.IStateDescription> States { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Rfm.RfmDescription> Rfm { get; }
        global::Assets.Core.Models.Rfm.RfmOffersDescription RfmOffers { get; }
        global::System.Collections.Generic.IReadOnlyDictionary<string, global::Assets.Core.Models.DomainSpecificLanguage.BehaviourContainer.IBehaviourContainer> Behaviours { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Transport.TransportDescription> Transport { get; }
        global::System.Collections.Generic.IReadOnlyDictionary<string, global::Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.Container.IBehaviourTreeNodeDescriptionContainer> BehaviourTreeNodes { get; }
        global::System.Collections.Generic.IReadOnlyDictionary<string, global::Assets.Core.Models.DomainSpecificLanguage.Behaviour.Node.IBehaviourNodeDescription> ExternalBehaviourNodes { get; }
        global::System.Collections.Generic.IReadOnlyDictionary<string, global::Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.Container.IBehaviourNodeConditionDescriptionContainer> BehaviourTreeConditions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.LocationEvent.Container.ILocationEventDescriptionContainer> LocationEvents { get; set; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.LocationEventAction.Container.ILocationEventActionDescriptionContainer> LocationEventActions { get; set; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Healer.IHealerDescription> Healers { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Shop.ShopGacha.ShopGachaDescription> ShopGachasDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Randoms.RandomModelsDescription> RandomModelsDescription { get; }
        global::Assets.Core.Models.Shop.ShopInboxItem.ShopInboxItemsDescription ShopInboxItemsDescription { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Shop.ShopGacha.IShopDotaGachaDescription> ShopDotaGachasDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Shop.ShopGacha.ShopPoolGachaDescription> ShopPoolGachasDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Shop.ShopGacha.ShopSelectItemsPackDescription> ShopSelectItemsPackDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Shop.ShopCumulativeBox.ShopCumulativeBoxDescription> ShopCumulativeBoxDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Shop.ShopDefferedSet.ShopDefferedSetDescription> ShopDefferedSetDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Shop.ShopAbonement.IShopAbonementDescription> ShopAbonementsDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncGachaViewDescription> SyncGachaViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncCumulativePackViewDescription> SyncCumulativePackViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Users.LocationObjectChecker.ILocationObjectChecker> LocationObjectCheckers { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Versions.VersionDescription> Versions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.RaidGraph.RaidDescription> Raids { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.RaidGraph.RaidBreakPriceDescription> RaidBreakPrices { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.LocationActionDescriptionBase> LocationActions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.LocationActionViewDescriptionBase> LocationActionsView { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Users.LocationObject.LocationObjectDescription> LocationObjectDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Users.LocationObject.ILocationActionResolver> LocationActionResolversDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Manager.ModelViews.ButtonModelState> ButtonModelStates { get; set; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Manager.ModelViews.ButtonViewModelDescription> ButtonModelViews { get; set; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.PlayerInventories.PlayerInventoryDescription> PlayerInventoryDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.ResourceViewDescriptions.ResourceViewDescription> ResourceViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.Gacha.ShopGachaViewDescription> ShopGachasViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.Gacha.ShopDotaGachaViewDescription> ShopDotaGachasViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.Gacha.ShopPoolGachaViewDescription> ShopPoolGachasViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.Gacha.ShopSelectItemsPackViewDescription> ShopSelectItemsPackViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Shop.View.ShopInboxItemViewDescription> ShopInboxItemsViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.MysteryBoxes.IMysteryBoxViewDescription> ShopMysteryBoxViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.CumulativeBoxes.ShopCumulativeBoxViewDescription> ShopCumulativeBoxesViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.ShopDefferedSetViewDescription> ShopDefferedSetsViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.Abonement.SeasonLineAbonementViewDescription> ShopAbonementViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncCharacterViewDescription> SyncCharacterViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Sync.Controllers.Battle.Spells.SyncSpellViewDescription> SyncSpellViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Sync.Controllers.Battle.Spells.SyncAnimationsViewDescription> SyncAnimationsViewDescription { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncInventoryItemViewDescription> SyncInventoryItemViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncSlotViewDescription> SyncSlotViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncMapPointViewDescription> SyncMapPointsViewDescriptions { get; }
        global::Assets.Core.Models.InventoryModels.Inventory.View.InventoryViews SyncInventoryViews { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.ResourceViewDescriptions.ServerResourceViewDescription> ServerResourceViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncSquadLocationViewDescription> SyncSquadLocationViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.StackToResourceConverters.IStackToResourceExchange>> StackToResourceExchanges { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.PetColor.PetColorDescription> PetColors { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.ResourceObjects.ResourceObjectDescription> ResourceObjects { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.LootObjects.LootObjectDescription> LootObjects { get; }
        global::System.Collections.Generic.IDictionary<string, float> StackPrices { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Loot.StackDropListDescription> StackDropLists { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Loot.LootPoolDescription> LootPools { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Location.Spawners.SpawnerPoolBookDescription> SpawnerPools { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DragBoxObjects.DragBoxObjectDescription> DragBoxes { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.PetColor.View.PetColorViewDescription> PetColorsView { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.PetFeedItem.PetFeedItemDescription> PetFeedItems { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.PetPerks.PetPerkDescription> PetPerks { get; }
        global::Assets.Core.Models.PetNames.PetNamesViewDescription PetNamesView { get; }
        global::Assets.Core.Game.Dialogs.Inventory.Recycling.View.RecyclingViewDescription RecyclingView { get; }
        global::Assets.Core.Game.Dialogs.Inventory.Bioreactor.View.BioreactorViewDescription BioreactorView { get; }
        global::Assets.Core.Manager.AnalyticsDescription Analytics { get; }
        global::Assets.Core.Manager.AppsFlyerRulesDescription AppsFlyerRules { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Client.Manager.Analytics.InitAnalyticsEventParameterDescriptions.InitAnalyticsDescription> InitAnalytics { get; }
        global::System.Collections.Generic.IDictionary<string, object> Migrations { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Manager.Notifications.INotificationDescription> Notifications { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.LocationCampfires.LocationCampfireDescription> LocationCampfires { get; set; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Collections.IBuildingCollectionDescription> PlayerCollections { get; set; }
        global::Assets.Core.Models.PlayerPerks.PlayerPerkDescriptions PlayerPerks { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.PlayerPerks.PlayerPerkDescriptions> TransportPerks { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.PlayerPerks.PlayerPerkSlotDescription> PlayerPerkSlots { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.WeaponModules.WeaponModuleDescription> WeaponModules { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.WeaponSlots.WeaponSlotDescription> WeaponSlots { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.WeaponStats.WeaponStatDescription> WeaponStats { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.WeaponStatAmount.IWeaponStatAmount> WeaponStatAmounts { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.WeaponStatAmount.View.IWeaponStatAmountView> WeaponStatAmountsView { get; }
        global::Assets.Core.Models.PlayerPerks.Views.PlayerPerkViews PlayerPerkViews { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.PlayerPerks.Views.PlayerPerkViews> TransportPerkViews { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.BoolFlags.BoolFlagsDescription> BoolFlags { get; }
        global::Assets.Core.Models.Characters.Skins.Descriptions.CharacterSkinDescriptions CharacterSkinDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Characters.Skins.Descriptions.View.ICharacterSkinViewDescription> CharacterSkinViewDescriptions { get; }
        global::Assets.Core.Curves.CurvesReferences CurveReferences { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Actions.IActionDescription> Gifts { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.QuestsNew.QuestDescription> Quests { get; }
        global::Assets.Core.Models.QuestsNew.QuestCatalog QuestCatalog { get; }
        global::Assets.Core.Models.WeaponModules.View.WeaponModulesView WeaponModuleView { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.WeaponSlots.View.WeaponSlotView> WeaponSlotsView { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Battle.Location.Sounds.LocationSoundDescription> LocationSoundDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Resources.Description.IResourceDescription> Stats { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.ResourceViewDescriptions.ResourceViewDescription> StatsViewDescriptions { get; }
        global::Assets.Core.Game.Start.Tips Tips { get; set; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncLocationViewDescription> SyncLocationViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncBattleViewDescription> SyncBattleViewDescriptions { get; }
        global::System.Collections.Generic.IDictionary<string, global::System.Collections.Generic.HashSet<string>> ExternalBehaviorAvatars { get; }
        global::Assets.Core.Models.Pets.Breeds.DogBreeds DogBreeds { get; }
        global::Assets.Core.Models.Pets.DogsModelDescription DogsModelDescription { get; }
        global::Assets.Core.Game.Battle.Cats.FurnitureCatsDescription FurnitureCatsDescription { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Battle.Pets.DogSkinViewDescription> DogSkinViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Battle.Character.CharacterControllerGenerators.ICharacterControllerGenerator> CharacterControllerGenerators { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions.ILocationComponentDescription> LocationComponentDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions.ILocationBehaviourDescription> LocationBehaviours { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions.ILocationComponentViewDescription> LocationComponentViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions.ILocationBehaviourViewDescription> LocationViewBehaviours { get; }
        global::Assets.Core.Models.Location.SettlerJobs.SettlerJobs SettlerJobs { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncCraftRecipeViewDescription> SyncCraftRecipeViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncClientLocationDecorationViewDescription> SyncClientLocationDecorationViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncProceduralLocationStaticObstacleViewDescription> SyncProceduralLocationStaticObstacleViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncLocationThemeDecorationViewDescription> SyncLocationThemeDecorationViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncLocationThemeViewDescription> SyncLocationThemeViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncWorkbenchViewDescription> SyncWorkbenchViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncFuelWorkbenchViewDescription> SyncTimeFuelWorkbenchViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncFuelWorkbenchViewDescription> SyncConsumableFuelWorkbenchViewDescriptions { get; }
        global::Assets.Core.Models.Sync.SyncDeathAnimationViews SyncDeathAnimationViews { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.Rating.SyncBuffViewDescription> SyncBuffViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncSlotWorkbenchViewDescription> SyncSlotWorkbenchViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.Skins.SyncCharacterSkinGroupViewDescription> SyncCharacterSkinGroupViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.Appearance.SyncSkinSchemeViewDescription> SyncSkinSchemeViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncBusinessGradeViewDescription> SyncBusinessGradeViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncContractViewDescription> SyncContractViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.Mailbox.Templates.SyncMailboxLetterTemplate> SyncMailboxLetterTemplates { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.Mailbox.SyncMailboxLetterDescription> SyncMailboxLetterDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices.ISyncPriceAction> SyncActions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices.ISyncPrice> SyncPrices { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncSelfItemsCollectionViewDescription> SyncSelfItemsCollectionViewDescriptions { get; }
        global::Assets.Core.Models.Sync.Mailbox.Strings.SyncStringProviders SyncStringProviders { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Diaries.DiaryDescription> Diaries { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Diaries.DiaryViewDescription> DiaryViews { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Seasons.SeasonDescription> Seasons { get; }
        global::Assets.Core.Models.Sync.Mailbox.SyncInboxEventMessageDescriptions SyncMailboxEventLetterDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Dialogs.OverlayDialogDescription> OverlayDialogs { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Dialogs.DialogDescription> Dialogs { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Dialogs.InventoryPanelDescription> InventoryPanels { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Sync.Views.Tasks.TasksViewDescription> SlumsTasksViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Sync.Views.Tasks.TasksViewDescription> DormitoryTasksViewDescription { get; }
        global::Assets.Core.Models.Audio.SoundEnvironmentZones SoundEnvironmentZones { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.GameCache.PoolKeeperItemDescription> PoolKeeperItems { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncStorageRentalPlanViewDescription> SyncStorageRentalPlanViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncDeathReasonViewDescription> SyncDeathReasonViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncQuickTournamentViewDescription> SyncQuickTournamentViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Minigames.Views.MinigameViewDescription> MinigameViews { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Minigames.MinigameDescription> Minigames { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncQuickTournamentTierView> SyncQuickTournamentTierViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.Apartment.SyncApartmentGradeViewDescription> SyncApartmentGradeViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.BattlePass.SyncBattlePassDescription> SyncBattlePassDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.BattlePass.SyncBattlePassViewDescription> SyncBattlePassViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.FishingFacilities.FishingFacilityDescription> FishingFacilities { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Users.Migrations.MigrationReferences.IMigrationData> MigrationData { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.RoomSkins.SyncRoomSkinGroupViewDescription> SyncRoomSkinGroupViewDescription { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncTimeEffectViewDescription> SyncTimeEffectsViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncTimeEffectGroupViewDescription> SyncTimeEffectGroupViewDescriptions { get; }
        global::Assets.Core.Models.Cooking.Views.CookingGradeViews CookingGradeViews { get; }
        global::System.Collections.Generic.IDictionary<string, int> DeadInventories { get; }
        global::Assets.Core.Models.Items.ChristmasTreeToyRatingDescription ChristmasTreeToyRatingDescription { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Manager.GameLoader.GameLoadSteps.ServerResourcesMigration.ServerResourcesMigrationDescription> ServerResourcesMigrationDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Ratings.Descriptions.SingleRatingVariantsDescription> SingleRatings { get; }
        global::Assets.Core.Models.Challenges.Descriptions.SingleChallengesDescription SingleChallenges { get; }
        global::Assets.Core.Game.Dialogs.Challenges.Descriptions.SingleChallengesViewDescription SingleChallengesView { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncStallSkinsViewDescription> SyncStallSkinsViewDescription { get; }
        global::System.Collections.Generic.HashSet<string> HuaweiTransactionList { get; }
        global::System.Collections.Generic.HashSet<string> SamsungTransactionList { get; }
        global::System.Collections.Generic.HashSet<string> RustoreTransactionList { get; }
        global::System.Collections.Generic.HashSet<string> CatappultTransactionList { get; }
        global::System.Collections.Generic.HashSet<string> XiaomiTransactionList { get; }
        global::Assets.Core.Models.ZombieContracts.ZombieCatchingContracts.Descriptions.ZombieCatchingContractsDescription ZombieCatchingContracts { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.ZombieContracts.Descriptions.ZombieContractViewDescription> ZombieCatchingContractsView { get; }
        global::Assets.Core.Models.ZombieContracts.ZombieExplorationContracts.Descriptions.ZombieExplorationContractsDescription ZombieExplorationContracts { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.ZombieContracts.Descriptions.ZombieContractViewDescription> ZombieExplorationContractsView { get; }
        global::Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions.DeliveryContractsViewDescription DeliveryContractsView { get; }
        global::Assets.Core.Game.Dialogs.Laboratory.LaboratoryTerminalPerksDescription LaboratoryTerminalPerksDescription { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncRewardsBoxesViewDescription> SyncRewardsBoxesViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.Skins.SyncSkinGroupDescription> SyncSkinGroupDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.Furniture.SyncFurnitureViewDescription> SyncFurnitureViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.Furniture.SyncFurnitureGroupViewDescription> SyncFurnitureGroupViewDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.ZombieContracts.Descriptions.PreloadDialogsViewDescription> PreloadDialogsViewsDescription { get; }
        global::Assets.Core.Game.Dialogs.EventCalendar.Core.Descriptions.CalendarDescription CalendarDescription { get; }
        global::Assets.Core.Game.Battle.InputModule.GamepadSettings GamepadSettings { get; }
        global::Assets.Core.Game.Battle.Transport.TransportAssetsContainerSo TransportAssetsContainer { get; }
        global::Assets.Core.Game.Battle.Location.MiniMap.MinimapMeshesSO MinimapMeshesSO { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.LabelContainer.ILabelContainer> Labels { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats.PerkDescription> Perks { get; }
        global::Assets.Core.Game.Dialogs.ActsDialog.Descriptions.ActsAndBunkersDialogDescription ActsAndBunkersDialogDescription { get; }
        global::Assets.Core.Models.PcSettings.Descriptions.DefaultGraphicsQualitySettings DefaultGraphicsQuality { get; }
        global::Assets.Core.Models.PcSettings.Descriptions.PcSettingsConfigDescription PcSettingsConfigDescription { get; }
        global::Assets.Core.Game.Dialogs.PcVersion.Descriptions.PcPauseMenuDialogDescription PcPauseMenuDialogDescription { get; }
        global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenariesDescription NewMercenariesDescription { get; }
        global::Assets.Core.Game.Dialogs.Drones.DronesDescription DronesDescription { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.NewMercenaries.Battler.BattlerMissionDescription> BattlerMissions { get; }
        global::Assets.Core.Models.InventoryModels.SyncSynchronization.Description.SyncSynchronizationDescription SyncSynchronizationDescription { get; }
        global::Assets.Core.Game.Dialogs.Expeditions.ModesDescription Modes { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Dialogs.Inventory.IStackTagViewDescription> StackTagsViewDescriptions { get; }
        global::Assets.Core.Models.InventoryModels.InventoriesCheckers.IInventoriesChecker InventoriesChecker { get; set; }
        global::Assets.Core.Game.Dialogs.TrophyRoad.Descriptions.TrophyRoadDescription TrophyRoad { get; }
        global::Assets.Core.Game.Battle.Gui.TaskTip.TaskTipColorViews TaskTipColorViews { get; }
        global::Assets.Core.Models.Cats.CatsDescription CatsDescription { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.IPlayerShopDescription> PlayerShops { get; }
        global::Assets.Core.Models.FishingFacilities.FishRewards.FishRewardsCalculationDescription FishRewardsCalculationDescription { get; }
        global::Assets.Core.Models.ElementalDamageRules.ElementalDamageRulesDescription ElementalDamageRules { get; }
        global::Assets.Core.Models.CharacterImpacts.CharacterImpactsDescription CharacterImpacts { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Client.Models.Users.EventModel.IAvailabilityProviderDescription> ExternalAvailabilityProviders { get; }
        global::System.Collections.Generic.IDictionary<string, global::System.Collections.Generic.HashSet<string>> EventModelGroups { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Client.Models.Users.EventModel.EventModelRuleDescription> EventModelRules { get; }
        global::Framework.Legacy.Core.References.IReferences SyncReferences { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Location.LocationSpawnScenario> LocationSpawnScenarios { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.GlobalTimers.IGlobalTimerDescription> GlobalTimers { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.Payment.OfferPaymentDescription> ExternalOfferPaymentDescriptions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Client.Models.Sync.SpentSyncResources.SyncResourceEventActionDescription> SyncResourceEventActions { get; }
        global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.RegionalEncounters.RegionDescription> Regions { get; }
        global::Assets.Core.Game.Dialogs.Subscriptions.SubscriptionsDescription SubscriptionsDescription { get; }
        global::Assets.Core.Game.Dialogs.Subscriptions.SubscriptionsViewsDescription SubscriptionsViewDescription { get; }
        global::System.Collections.Generic.IDictionary<int, global::Assets.Core.Models.Avatar.TraceDescription> TraceDescriptions { get; }
        global::System.Collections.Generic.IDictionary<string, global::Assets.Core.Models.Transport.SurfaceDescription> SurfaceDescriptions { get; }
        global::Assets.Core.Models.Equip.EquipSetsDescription EquipSets { get; }
        global::Assets.Core.Models.Resources.ResourceBindings.ResourceBindingsDescription ResourceBindings { get; }
        global::Client.Models.Coop.Tournaments.CoopTournamentsDescription CoopTournaments { get; }
        global::Client.Models.Coop.CoopSettingsDescription CoopSettings { get; }
        global::Framework.Legacy.Core.Collection.IReadOnlyCollection<global::Models.Model.Ratings.Description.ClientTournamentRule> SyncClientTournamentRules { get; }
        void CreateReference(global::Assets.Core.Manager.IGameManagerContext context, global::System.Collections.Generic.IDictionary<string, object> repositories, global::Client.Models.References.ReferencesAssetsContainer referencesAssetsContainer);
        void UpdatePlayerNode(global::Assets.Core.Manager.IGameManagerContext context, global::System.Collections.Generic.IDictionary<string, object> repositories);
        global::Assets.Core.Models.Dialogs.DialogDescription GetDialogDescription(string dialogId);
        global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack GetInventoryStack(string stackId, int stackAmount = 1);
        global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack BuildInventoryStack(string stackId, global::System.Collections.Generic.IDictionary<string, object> initNode);
        void WarmUp();
    }
}
