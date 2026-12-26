// PORTED_CLASS: Client.Models.References.References
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Location;
using Assets.Core.Models.Producers;
using Extensions;
using LocalPackages.Producer.Common.Descriptions;
using UnityEngine;

namespace Client.Models.References
{
    public class References : global::Client.Models.References.IClientReferences
    {
        private static global::Client.Models.References.References _referenceInstance;
        public global::System.Collections.Generic.List<string> Names;
        public global::System.Collections.Generic.HashSet<string> ClanBadwords;
        private readonly global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack> _inventoryStackPool;
        private readonly global::System.Collections.Generic.Dictionary<string, int> _materializedCounts;
        private readonly object _materializedCountsLock;
        private global::Assets.Core.Manager.IGameManagerContext _context;
        private global::System.Collections.Generic.IDictionary<string, object> _repositories;
        private global::Framework.Legacy.Core.Collection.IReadOnlyCollection<global::Models.Model.Transaction.IShopActionDescription> _transactions;
        private global::Framework.Legacy.Core.Collection.IReadOnlyCollection<global::Models.Model.Transaction.IStoreProductDescription> _storeProducts;
        private readonly global::System.Collections.Generic.IList<global::Assets.Core.Models.Description.IWarmUpDescription> _warmUpDescriptions;
        private global::Framework.Legacy.Core.Collection.IReadOnlyCollection<global::Models.Model.Ratings.Description.ClientTournamentRule> _clientTournamentRule;
        // PORTED_RVA: 0x4b2d9d8
        public static global::Client.Models.References.References Instance
        {
            get => _referenceInstance;
        }
        public global::System.Collections.Generic.IDictionary<string, object> PlayerNode { get; private set; }
        public global::Assets.Core.Game.Battle.Gui.Tooltip.WeaponModulesTooltipRarityViewDescription WeaponModulesTooltipRarityViewDescription { get; private set; }
        public global::Assets.Core.Game.Battle.Quests.QuestsTasksViewDescription QuestsTasksViewDescription { get; private set; }
        public global::Assets.Core.Game.Battle.Quests.QuestsCharacterUIViewDescription QuestsCharacterUiViewDescription { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Scene.View.GameSceneView> SceneViews { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Scenes.SceneUnloadResolver> SceneUnloadResolvers { get; private set; }
        public global::Assets.Core.Models.Audio.AudioViews AudioViews { get; private set; }
        public global::Assets.Core.Models.Video.VideoViews VideoViews { get; private set; }
        public global::Assets.Core.Models.Content.ContentViews ContentViews { get; private set; }
        public global::Assets.Core.Manager.RarityTermsDescription RarityTerms { get; private set; }
        public global::Assets.Core.Models.InventoryModels.Inventory.View.InventoryViews InventoryViews { get; private set; }
        public global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackViews InventoryStackViews { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.LootObjects.Views.LootObjectView> LootObjectViews { get; private set; }
        public global::Assets.Core.Models.DragBoxObjects.Views.DragBoxObjectViews DragBoxObjectViews { get; private set; }
        public global::Assets.Core.Models.ResourceObjects.Views.ResourceObjectViews ResourceObjectViews { get; private set; }
        public global::Assets.Core.Models.Weapon.Views.WeaponViews WeaponViews { get; private set; }
        public global::Assets.Core.Models.Builder.Building.Views.StructureViews GradesViews { get; private set; }
        public global::Assets.Core.Models.Builder.Building.Views.StructureViews FurnitureViews { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Building.Views.CommunicationView> CommunicationViews { get; private set; }
        public global::Assets.Core.Models.Avatar.View.DeathAnimationViews DeathAnimationViews { get; private set; }
        public global::Assets.Core.Models.Builder.Building.Views.CollectionViews CollectionViews { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.ShopViewDescription> ShopViews { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.Packs.ShopPackViewDescriptionBase> ShopPacks { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.Packs.IShopSaleDescription> ShopSales { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.Packs.ShopPackViewDescriptionBase> RfmPatchedPacks { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView> LocationDecorObjectViews { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DecorObjects.Views.RandomDecorView> RandomDecorViews { get; private set; }
        public global::Assets.Core.Models.Horde.View.HordeViews HordeViews { get; set; }
        public global::Assets.Core.Models.Transport.View.TransportViews TransportViews { get; private set; }
        public global::Assets.Core.Game.Battle.Location.Generation.LocationTriggerObjectViews LocationTriggerObjectViews { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Avatar.View.AvatarViewDescription> AvatarsView { get; private set; }
        public global::Assets.Core.Models.Avatar.View.RareAvatarColorsViewDescription RareAvatarColors { get; private set; }
        public global::Assets.Core.Game.Dialogs.Inventory.Halloween.GraveDialogViewDescription GraveDialogViewDescription { get; private set; }
        public global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Tutorial.TutorialDescription TutorialDescription { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Recipe.RecipeViewDescription> RecipesView { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Tool.ToolViewDescription> ToolsView { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Location.LocationViewDescription> LocationsView { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Location.AutoPassingLocationViewDescription> AutopassingLocationViews { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.GlobalMap.Models.GlobalMapViewDescription> GlobalMapsView { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Generator.ObjectPriceViews> BunkerObjectViews { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Healer.View.HealerView> HealerViews { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Avatar.View.AvatarDeathAnimations.AvatarDeathAnimationsViewDescription> AvatarDeathAnimationViews { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Workbench.View.IWorkbenchView> WorkbenchesView { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Users.LocationObject.View.LocationObjectViewDescription> LocationObjectsViews { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Users.ObjectComponents.IObjectComponentDescription> LocationObjectComponents { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DeepLink.DeepLink> DeepLinks { get; private set; }
        public global::Assets.Core.Models.Location.PointOfInterestSpawnScenariosDescription PointOfInterestSpawnScenarios { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Location.LocationStructureDescription> LocationStructureDescriptions { get; private set; }
        public global::Assets.Core.Models.Location.LocationStructureSettingsDescription LocationStructureSettingsDescription { get; private set; }
        public global::System.Collections.Generic.IDictionary<string, global::Assets.Core.Models.Location.LocationDescription> Locations { get; private set; }
        public global::System.Collections.Generic.IDictionary<string, global::Assets.Core.Models.Location.LocationLiteDescription> LocationLites { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Dialogs.FurnitureSpecializationDialog.FurnitureSpecializationDescription> FurnitureSpecializationViews { get; set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Battle.BehaviourTreeDescription> TutorialScenario { get; set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Location.GroundSettingsDescription> GroundSettings { get; set; }
        // PORTED_RVA: 0x4b2de40
        public global::Framework.Legacy.Core.Collection.IReadOnlyCollection<global::Models.Model.Transaction.IShopActionDescription> Transactions
        {
            get
            {
                if (_transactions != null)
                {
                    return _transactions;
                }
                _transactions = _context.SyncGameManager.UserEntityContext.References.Get<global::Models.Model.Transaction.IShopActionDescription>("shop_actions");
                return _transactions;
            }
        }
        // PORTED_RVA: 0x4b2e038
        public global::Framework.Legacy.Core.Collection.IReadOnlyCollection<global::Models.Model.Transaction.IStoreProductDescription> StoreProducts
        {
            get
            {
                if (_storeProducts != null)
                {
                    return _storeProducts;
                }
                _storeProducts = _context.SyncGameManager.UserEntityContext.References.Get<global::Models.Model.Transaction.IStoreProductDescription>("store_products");
                return _storeProducts;
            }
        }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Resources.Description.IResourceDescription> ResourceDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Weapon.WeaponDescription> Weapons { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Tool.ToolDescription> Tools { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Tool.FishingRodDescription> FishingRods { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Items.ItemDescription> Items { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Avatar.AvatarDescription> Avatars { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Research.ResearchDescription> Researches { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Recipe.RecipeDescription> Recipes { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Actions.IActionDescription> Actions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Actions.ShopActionDescription> ShopActionDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonDescription> ButtonDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.InventoryModels.Inventory.InventoryDescription> Inventories { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.InventoryModels.Inventory.InventoryBlackListDescription> InventoriesBlackList { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.InventoryModels.InventoryStack.InventoryStackDescription> InventoryStacks { get; private set; }
        public global::Assets.Core.Models.InventoryModels.InventoryStack.ServerAssociatedStacks ServerAssociatedStacks { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.GlobalMap.Models.GlobalMapDescription> GlobalMaps { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Traps.TrapDescription> Traps { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Traps.View.TrapViewDescription> TrapsView { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Grade.IGradeDescription> Grades { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Client.Models.Builder.Building.UpgradeResolvers.IBuildingUpgraderDescription> BuildingUpgraders { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Building.IGradableBuildingDescription> BuilderFoundaments { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Building.IGradableBuildingDescription> BuilderWalls { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Building.ISupplyGradableBuildingDescription> BuilderSupply { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Building.IFurnitureBuildingDescription> BuilderFurnitures { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Location.FurniturePoolDescription> BuilderFurniturePools { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Grid.IBuilderGridDescription> BuilderGrids { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Workbench.WorkbenchSkipTimerDescription.IWorkbenchSkipTimerDescription> WorkbenchSkipTimers { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Workbench.IWorkbenchRecipeDescription> WorkbenchRecipes { get; private set; }
        public global::Assets.Core.Models.Builder.CookingWorkbench.CookingRulesDescription CookingRules { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Workbench.IWorkbenchDescription> Workbenches { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.PlayerInventories.PlayerWorkbenchDescription> PlayerWorkbenches { get; private set; }
        public global::Assets.Core.Models.DailyLogin.DailyLoginDescription DailyLogin { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DomainSpecificLanguage.Amount.AmountContainer.IAmountContainer> Amounts { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter.IInventoriesGetterContainer> InventoriesGetters { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DomainSpecificLanguage.Price.PriceContainer.IPriceContainer> Prices { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardContainer.IRewardContainer> Rewards { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardWithChoiceTemplateDescription> RewardWithChoiceTemplates { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DomainSpecificLanguage.Reward.FrozenRewards.FrozenRewardDescription> FrozenRewards { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DomainSpecificLanguage.Reward.VirtualRewards.VirtualRewardViewDescription> VirtualRewardViews { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementContainer.IRequirementContainer> Requirements { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Manager.GpgsAchievements.GpgsAchievementDescription> GpgsAchievements { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventDescription> GpgsGameStatEvents { get; private set; }
        public global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatsSettings GpgsGameStatsSettings { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Collections.IBuildingCollectionDescription> BuilderCollections { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.BuilderCategories.Descriptions.IBuilderCategoryDescription> BuilderCategories { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Horde.IHordeDescription> Hordes { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Trader.ITraderRecipeDescription> TraderRecipes { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Trader.ITraderDescription> Traders { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Effect.IEffectDescription> Effects { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Effect.Views.ViewDescriptions.IEffectViewDescription> EffectViews { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.State.IStateDescription> States { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Rfm.RfmDescription> Rfm { get; private set; }
        public global::Assets.Core.Models.Rfm.RfmOffersDescription RfmOffers { get; private set; }
        public global::System.Collections.Generic.IReadOnlyDictionary<string, global::Assets.Core.Models.DomainSpecificLanguage.BehaviourContainer.IBehaviourContainer> Behaviours { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Transport.TransportDescription> Transport { get; private set; }
        public global::System.Collections.Generic.IReadOnlyDictionary<string, global::Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.Container.IBehaviourTreeNodeDescriptionContainer> BehaviourTreeNodes { get; private set; }
        public global::System.Collections.Generic.IReadOnlyDictionary<string, global::Assets.Core.Models.DomainSpecificLanguage.Behaviour.Node.IBehaviourNodeDescription> ExternalBehaviourNodes { get; private set; }
        public global::System.Collections.Generic.IReadOnlyDictionary<string, global::Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.Container.IBehaviourNodeConditionDescriptionContainer> BehaviourTreeConditions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.LocationEvent.Container.ILocationEventDescriptionContainer> LocationEvents { get; set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.LocationEventAction.Container.ILocationEventActionDescriptionContainer> LocationEventActions { get; set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Healer.IHealerDescription> Healers { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Shop.ShopGacha.ShopGachaDescription> ShopGachasDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Randoms.RandomModelsDescription> RandomModelsDescription { get; private set; }
        public global::Assets.Core.Models.Shop.ShopInboxItem.ShopInboxItemsDescription ShopInboxItemsDescription { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Shop.ShopGacha.IShopDotaGachaDescription> ShopDotaGachasDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Shop.ShopGacha.ShopPoolGachaDescription> ShopPoolGachasDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Shop.ShopGacha.ShopSelectItemsPackDescription> ShopSelectItemsPackDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Shop.ShopCumulativeBox.ShopCumulativeBoxDescription> ShopCumulativeBoxDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Shop.ShopDefferedSet.ShopDefferedSetDescription> ShopDefferedSetDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Shop.ShopAbonement.IShopAbonementDescription> ShopAbonementsDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncGachaViewDescription> SyncGachaViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncCumulativePackViewDescription> SyncCumulativePackViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Users.LocationObjectChecker.ILocationObjectChecker> LocationObjectCheckers { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Versions.VersionDescription> Versions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.RaidGraph.RaidDescription> Raids { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.RaidGraph.RaidBreakPriceDescription> RaidBreakPrices { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Grid.SellableBuilderPlotDescription> SellableBuilderPlots { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.LocationActionDescriptionBase> LocationActions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.LocationActionViewDescriptionBase> LocationActionsView { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Users.LocationObject.LocationObjectDescription> LocationObjectDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Users.LocationObject.ILocationActionResolver> LocationActionResolversDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Manager.ModelViews.ButtonModelState> ButtonModelStates { get; set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Manager.ModelViews.ButtonViewModelDescription> ButtonModelViews { get; set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.PlayerInventories.PlayerInventoryDescription> PlayerInventoryDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.ResourceViewDescriptions.ResourceViewDescription> ResourceViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.Gacha.ShopGachaViewDescription> ShopGachasViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.Gacha.ShopDotaGachaViewDescription> ShopDotaGachasViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.Gacha.ShopPoolGachaViewDescription> ShopPoolGachasViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.Gacha.ShopSelectItemsPackViewDescription> ShopSelectItemsPackViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Shop.View.ShopInboxItemViewDescription> ShopInboxItemsViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.MysteryBoxes.IMysteryBoxViewDescription> ShopMysteryBoxViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.CumulativeBoxes.ShopCumulativeBoxViewDescription> ShopCumulativeBoxesViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.ShopDefferedSetViewDescription> ShopDefferedSetsViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.Abonement.SeasonLineAbonementViewDescription> ShopAbonementViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncCharacterViewDescription> SyncCharacterViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Sync.Controllers.Battle.Spells.SyncSpellViewDescription> SyncSpellViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Sync.Controllers.Battle.Spells.SyncAnimationsViewDescription> SyncAnimationsViewDescription { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncInventoryItemViewDescription> SyncInventoryItemViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncSlotViewDescription> SyncSlotViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncMapPointViewDescription> SyncMapPointsViewDescriptions { get; private set; }
        public global::Assets.Core.Models.InventoryModels.Inventory.View.InventoryViews SyncInventoryViews { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.ResourceViewDescriptions.ServerResourceViewDescription> ServerResourceViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncSquadLocationViewDescription> SyncSquadLocationViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.StackToResourceConverters.IStackToResourceExchange>> StackToResourceExchanges { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.PetColor.PetColorDescription> PetColors { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.ResourceObjects.ResourceObjectDescription> ResourceObjects { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.LootObjects.LootObjectDescription> LootObjects { get; private set; }
        public global::System.Collections.Generic.IDictionary<string, float> StackPrices { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Loot.StackDropListDescription> StackDropLists { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Loot.LootPoolDescription> LootPools { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Location.Spawners.SpawnerPoolBookDescription> SpawnerPools { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DragBoxObjects.DragBoxObjectDescription> DragBoxes { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.PetColor.View.PetColorViewDescription> PetColorsView { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.PetFeedItem.PetFeedItemDescription> PetFeedItems { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.PetPerks.PetPerkDescription> PetPerks { get; private set; }
        public global::Assets.Core.Models.PetNames.PetNamesViewDescription PetNamesView { get; private set; }
        public global::Assets.Core.Game.Dialogs.Inventory.Recycling.View.RecyclingViewDescription RecyclingView { get; private set; }
        public global::Assets.Core.Game.Dialogs.Inventory.Bioreactor.View.BioreactorViewDescription BioreactorView { get; private set; }
        public global::Assets.Core.Manager.AnalyticsDescription Analytics { get; private set; }
        public global::Assets.Core.Manager.AppsFlyerRulesDescription AppsFlyerRules { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Client.Manager.Analytics.InitAnalyticsEventParameterDescriptions.InitAnalyticsDescription> InitAnalytics { get; private set; }
        public global::System.Collections.Generic.IDictionary<string, object> Migrations { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Manager.Notifications.INotificationDescription> Notifications { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.LocationCampfires.LocationCampfireDescription> LocationCampfires { get; set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Builder.Collections.IBuildingCollectionDescription> PlayerCollections { get; set; }
        public global::Assets.Core.Models.PlayerPerks.PlayerPerkDescriptions PlayerPerks { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.PlayerPerks.ItemsPerkDescription> ItemsPerks { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.PlayerPerks.Views.PlayerPerkView> ItemsPerksViews { get; private set; }
        public global::Assets.Core.Models.Builder.Workbench.ItemPerkBonusesDescription ItemPerkBonuses { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.PlayerPerks.PlayerPerkDescriptions> TransportPerks { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.PlayerPerks.PlayerPerkSlotDescription> PlayerPerkSlots { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.WeaponModules.WeaponModuleDescription> WeaponModules { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.WeaponSlots.WeaponSlotDescription> WeaponSlots { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.WeaponStats.WeaponStatDescription> WeaponStats { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.WeaponStatAmount.IWeaponStatAmount> WeaponStatAmounts { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.WeaponStatAmount.View.IWeaponStatAmountView> WeaponStatAmountsView { get; private set; }
        public global::Assets.Core.Models.PlayerPerks.Views.PlayerPerkViews PlayerPerkViews { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.PlayerPerks.Views.PlayerPerkViews> TransportPerkViews { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.BoolFlags.BoolFlagsDescription> BoolFlags { get; private set; }
        public global::Assets.Core.Models.Characters.Skins.Descriptions.CharacterSkinDescriptions CharacterSkinDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Characters.Skins.Descriptions.View.ICharacterSkinViewDescription> CharacterSkinViewDescriptions { get; private set; }
        public global::Assets.Core.Curves.CurvesReferences CurveReferences { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Actions.IActionDescription> Gifts { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.QuestsNew.QuestDescription> Quests { get; private set; }
        public global::Assets.Core.Models.QuestsNew.QuestCatalog QuestCatalog { get; private set; }
        public global::Assets.Core.Models.WeaponModules.View.WeaponModulesView WeaponModuleView { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.WeaponSlots.View.WeaponSlotView> WeaponSlotsView { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Battle.Location.Sounds.LocationSoundDescription> LocationSoundDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Resources.Description.IResourceDescription> Stats { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.ResourceViewDescriptions.ResourceViewDescription> StatsViewDescriptions { get; private set; }
        public global::Assets.Core.Game.Start.Tips Tips { get; set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncLocationViewDescription> SyncLocationViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncBattleViewDescription> SyncBattleViewDescriptions { get; private set; }
        public global::System.Collections.Generic.IDictionary<string, global::System.Collections.Generic.HashSet<string>> ExternalBehaviorAvatars { get; private set; }
        public global::Assets.Core.Models.Pets.Breeds.DogBreeds DogBreeds { get; private set; }
        public global::Assets.Core.Models.Users.NewPlayerBuffDescription NewPlayerBuffDescription { get; private set; }
        public global::Assets.Core.Models.Pets.DogsModelDescription DogsModelDescription { get; private set; }
        public global::Assets.Core.Models.Pets.RobodogModelDescription RobodogModelDescription { get; private set; }
        public global::Assets.Core.Game.Battle.Cats.FurnitureCatsDescription FurnitureCatsDescription { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Battle.Pets.DogSkinViewDescription> DogSkinViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Battle.Character.CharacterControllerGenerators.ICharacterControllerGenerator> CharacterControllerGenerators { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DomainSpecificLanguage.Behaviour.BlackboardDataDescription> Blackboards { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions.ILocationComponentDescription> LocationComponentDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions.ILocationBehaviourDescription> LocationBehaviours { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions.ILocationComponentViewDescription> LocationComponentViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions.ILocationBehaviourViewDescription> LocationViewBehaviours { get; private set; }
        public global::Assets.Core.Models.Location.SettlerJobs.SettlerJobs SettlerJobs { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncCraftRecipeViewDescription> SyncCraftRecipeViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncClientLocationDecorationViewDescription> SyncClientLocationDecorationViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncProceduralLocationStaticObstacleViewDescription> SyncProceduralLocationStaticObstacleViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncLocationThemeDecorationViewDescription> SyncLocationThemeDecorationViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncLocationThemeViewDescription> SyncLocationThemeViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncWorkbenchViewDescription> SyncWorkbenchViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncFuelWorkbenchViewDescription> SyncTimeFuelWorkbenchViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncFuelWorkbenchViewDescription> SyncConsumableFuelWorkbenchViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Sync.SyncDeathAnimationViews SyncDeathAnimationViews { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.Rating.SyncBuffViewDescription> SyncBuffViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncSlotWorkbenchViewDescription> SyncSlotWorkbenchViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.Skins.SyncCharacterSkinGroupViewDescription> SyncCharacterSkinGroupViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.Appearance.SyncSkinSchemeViewDescription> SyncSkinSchemeViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncBusinessGradeViewDescription> SyncBusinessGradeViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncContractViewDescription> SyncContractViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.Mailbox.Templates.SyncMailboxLetterTemplate> SyncMailboxLetterTemplates { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.Mailbox.SyncMailboxLetterDescription> SyncMailboxLetterDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices.ISyncPriceAction> SyncActions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices.ISyncPrice> SyncPrices { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncSelfItemsCollectionViewDescription> SyncSelfItemsCollectionViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Sync.Mailbox.Strings.SyncStringProviders SyncStringProviders { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Diaries.DiaryDescription> Diaries { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Diaries.DiaryViewDescription> DiaryViews { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Seasons.SeasonDescription> Seasons { get; private set; }
        public global::Assets.Core.Models.Sync.Mailbox.SyncInboxEventMessageDescriptions SyncMailboxEventLetterDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Dialogs.OverlayDialogDescription> OverlayDialogs { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Dialogs.DialogDescription> Dialogs { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Features.InfoView.InfoDialogDescription> InfoDialogs { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Dialogs.InventoryPanelDescription> InventoryPanels { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Sync.Views.Tasks.TasksViewDescription> SlumsTasksViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Sync.Views.Tasks.TasksViewDescription> DormitoryTasksViewDescription { get; private set; }
        public global::Assets.Core.Models.Audio.SoundEnvironmentZones SoundEnvironmentZones { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.GameCache.PoolKeeperItemDescription> PoolKeeperItems { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncStorageRentalPlanViewDescription> SyncStorageRentalPlanViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncDeathReasonViewDescription> SyncDeathReasonViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncQuickTournamentViewDescription> SyncQuickTournamentViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Minigames.Views.MinigameViewDescription> MinigameViews { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Minigames.MinigameDescription> Minigames { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncQuickTournamentTierView> SyncQuickTournamentTierViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.Apartment.SyncApartmentGradeViewDescription> SyncApartmentGradeViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.BattlePass.SyncBattlePassDescription> SyncBattlePassDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.BattlePass.SyncBattlePassViewDescription> SyncBattlePassViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.FishingFacilities.FishingFacilityDescription> FishingFacilities { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Users.Migrations.MigrationReferences.IMigrationData> MigrationData { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.RoomSkins.SyncRoomSkinGroupViewDescription> SyncRoomSkinGroupViewDescription { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncTimeEffectViewDescription> SyncTimeEffectsViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncTimeEffectGroupViewDescription> SyncTimeEffectGroupViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Cooking.Views.CookingGradeViews CookingGradeViews { get; private set; }
        public global::System.Collections.Generic.IDictionary<string, int> DeadInventories { get; private set; }
        public global::Assets.Core.Models.Items.ChristmasTreeToyRatingDescription ChristmasTreeToyRatingDescription { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Manager.GameLoader.GameLoadSteps.ServerResourcesMigration.ServerResourcesMigrationDescription> ServerResourcesMigrationDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Ratings.Descriptions.SingleRatingVariantsDescription> SingleRatings { get; private set; }
        public global::Assets.Core.Models.Challenges.Descriptions.SingleChallengesDescription SingleChallenges { get; private set; }
        public global::Assets.Core.Game.Dialogs.Challenges.Descriptions.SingleChallengesViewDescription SingleChallengesView { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncStallSkinsViewDescription> SyncStallSkinsViewDescription { get; private set; }
        public global::System.Collections.Generic.HashSet<string> GoogleTransactionList { get; private set; }
        public global::System.Collections.Generic.HashSet<string> IosTransactionList { get; private set; }
        public global::System.Collections.Generic.HashSet<string> HuaweiTransactionList { get; private set; }
        public global::System.Collections.Generic.HashSet<string> SamsungTransactionList { get; private set; }
        public global::System.Collections.Generic.HashSet<string> RustoreTransactionList { get; private set; }
        public global::System.Collections.Generic.HashSet<string> CatappultTransactionList { get; private set; }
        public global::System.Collections.Generic.HashSet<string> XiaomiTransactionList { get; private set; }
        public global::Assets.Core.Models.ZombieContracts.ZombieCatchingContracts.Descriptions.ZombieCatchingContractsDescription ZombieCatchingContracts { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.ZombieContracts.Descriptions.ZombieContractViewDescription> ZombieCatchingContractsView { get; private set; }
        public global::Assets.Core.Models.ZombieContracts.ZombieExplorationContracts.Descriptions.ZombieExplorationContractsDescription ZombieExplorationContracts { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.ZombieContracts.Descriptions.ZombieContractViewDescription> ZombieExplorationContractsView { get; private set; }
        public global::Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions.DeliveryContractsViewDescription DeliveryContractsView { get; private set; }
        public global::Assets.Core.Game.Dialogs.Laboratory.LaboratoryTerminalPerksDescription LaboratoryTerminalPerksDescription { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.SyncRewardsBoxesViewDescription> SyncRewardsBoxesViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.Skins.SyncSkinGroupDescription> SyncSkinGroupDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.Furniture.SyncFurnitureViewDescription> SyncFurnitureViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Sync.Furniture.SyncFurnitureGroupViewDescription> SyncFurnitureGroupViewDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.ZombieContracts.Descriptions.PreloadDialogsViewDescription> PreloadDialogsViewsDescription { get; private set; }
        public global::Assets.Core.Game.Dialogs.EventCalendar.Core.Descriptions.CalendarDescription CalendarDescription { get; private set; }
        public global::Assets.Core.Game.Battle.InputModule.GamepadSettings GamepadSettings { get; private set; }
        public global::Assets.Core.Game.Battle.Transport.TransportAssetsContainerSo TransportAssetsContainer { get; private set; }
        public global::Assets.Core.Game.Battle.Location.MiniMap.MinimapMeshesSO MinimapMeshesSO { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.LabelContainer.ILabelContainer> Labels { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats.PerkDescription> Perks { get; private set; }
        public global::Assets.Core.Game.Dialogs.ActsDialog.Descriptions.ActsAndBunkersDialogDescription ActsAndBunkersDialogDescription { get; private set; }
        public global::Assets.Core.Models.PcSettings.Descriptions.DefaultGraphicsQualitySettings DefaultGraphicsQuality { get; private set; }
        public global::Assets.Core.Models.PcSettings.Descriptions.PcSettingsConfigDescription PcSettingsConfigDescription { get; private set; }
        public global::Assets.Core.Game.Dialogs.PcVersion.Descriptions.PcPauseMenuDialogDescription PcPauseMenuDialogDescription { get; private set; }
        public global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenariesDescription NewMercenariesDescription { get; private set; }
        public global::Assets.Core.Game.Dialogs.Drones.DronesDescription DronesDescription { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.NewMercenaries.Battler.BattlerMissionDescription> BattlerMissions { get; private set; }
        public global::Assets.Core.Models.InventoryModels.SyncSynchronization.Description.SyncSynchronizationDescription SyncSynchronizationDescription { get; private set; }
        public global::Assets.Core.Game.Dialogs.Expeditions.ModesDescription Modes { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Dialogs.Inventory.IStackTagViewDescription> StackTagsViewDescriptions { get; private set; }
        public global::Assets.Core.Models.InventoryModels.InventoriesCheckers.IInventoriesChecker InventoriesChecker { get; set; }
        public global::Assets.Core.Game.Dialogs.TrophyRoad.Descriptions.TrophyRoadDescription TrophyRoad { get; private set; }
        public global::Assets.Core.Game.Battle.Gui.TaskTip.TaskTipColorViews TaskTipColorViews { get; private set; }
        public global::Assets.Core.Models.Cats.CatsDescription CatsDescription { get; private set; }
        public global::Assets.Core.Models.Companions.CompanionsDescription Companions { get; private set; }
        public global::Assets.Core.Models.Companions.CompanionsViewDescription CompanionsView { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.IPlayerShopDescription> PlayerShops { get; private set; }
        public global::Assets.Core.Models.FishingFacilities.FishRewards.FishRewardsCalculationDescription FishRewardsCalculationDescription { get; private set; }
        public global::Assets.Core.Models.ElementalDamageRules.ElementalDamageRulesDescription ElementalDamageRules { get; private set; }
        public global::Assets.Core.Models.CharacterImpacts.CharacterImpactsDescription CharacterImpacts { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Client.Models.Users.EventModel.IAvailabilityProviderDescription> ExternalAvailabilityProviders { get; private set; }
        public global::System.Collections.Generic.IDictionary<string, global::System.Collections.Generic.HashSet<string>> EventModelGroups { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Client.Models.Users.EventModel.EventModelRuleDescription> EventModelRules { get; private set; }
        public global::Framework.Legacy.Core.References.IReferences SyncReferences { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Location.LocationSpawnScenario> LocationSpawnScenarios { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.GlobalTimers.IGlobalTimerDescription> GlobalTimers { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.Payment.OfferPaymentDescription> ExternalOfferPaymentDescriptions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Client.Models.Sync.SpentSyncResources.SyncResourceEventActionDescription> SyncResourceEventActions { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.RegionalEncounters.RegionDescription> Regions { get; private set; }
        public global::Assets.Core.Game.Dialogs.Subscriptions.SubscriptionsDescription SubscriptionsDescription { get; private set; }
        public global::Assets.Core.Game.Dialogs.Subscriptions.SubscriptionsViewsDescription SubscriptionsViewDescription { get; private set; }
        public global::System.Collections.Generic.IDictionary<int, global::Assets.Core.Models.Avatar.TraceDescription> TraceDescriptions { get; private set; }
        public global::System.Collections.Generic.IDictionary<string, global::Assets.Core.Models.Transport.SurfaceDescription> SurfaceDescriptions { get; private set; }
        public global::Assets.Core.Models.Equip.EquipSetsDescription EquipSets { get; private set; }
        public global::Assets.Core.Models.Resources.ResourceBindings.ResourceBindingsDescription ResourceBindings { get; private set; }
        public global::Client.Models.Coop.Tournaments.CoopTournamentsDescription CoopTournaments { get; private set; }
        public global::Client.Models.Coop.CoopSettingsDescription CoopSettings { get; private set; }
        public global::System.Collections.Generic.List<string[]> LocalizationPatches { get; private set; }
        public global::Assets.Core.Models.Description.Descriptions<global::LocalPackages.Producer.Common.Descriptions.IProducerDescription> Producers { get; private set; }
        public global::System.Collections.Generic.IDictionary<string, object> IndependentEvents { get; private set; }
        // PORTED_RVA: 0x4b2fd00
        public global::Framework.Legacy.Core.Collection.IReadOnlyCollection<global::Models.Model.Ratings.Description.ClientTournamentRule> SyncClientTournamentRules
        {
            get => _clientTournamentRule ??= SyncReferences.Get<global::Models.Model.Ratings.Description.ClientTournamentRule>("tournaments_client");
        }
        public global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.ElementalDamageRules.HitProxy.IHitProxyDescription> HitProxyDescriptions { get; private set; }
        // PORTED_RVA: 0x4b2fe1c
        public References(global::Framework.Legacy.Core.References.IReferences syncReferences)
        {
            Names = new List<string>();
            ClanBadwords = new HashSet<string>();
            _inventoryStackPool = new Dictionary<string, IInventoryStack>();
            _materializedCounts = new Dictionary<string, int>();
            _materializedCountsLock = new object();
            _repositories = EmptyRaw.Default;
            _warmUpDescriptions = new List<IWarmUpDescription>();
            _referenceInstance = this;
            SyncReferences = syncReferences;
        }
        // PORTED_RVA: 0x4b300dc
        public virtual void CreateReference(global::Assets.Core.Manager.IGameManagerContext context, global::System.Collections.Generic.IDictionary<string, object> repositories, global::Client.Models.References.ReferencesAssetsContainer referencesAssetsContainer)
        {
            _context = context;
            _repositories = repositories;
            Names.AddRange(_repositories.TryGetNode("names").GetStringList("names"));
            Amounts = CreateInjectedDescriptions<global::Assets.Core.Models.DomainSpecificLanguage.Amount.AmountContainer.IAmountContainer>(GetNode("amounts", true));
            Prices = CreateInjectedDescriptions<global::Assets.Core.Models.DomainSpecificLanguage.Price.PriceContainer.IPriceContainer>(GetNode("prices", true));
            Rewards = CreateInjectedDescriptions<global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardContainer.IRewardContainer>(GetNode("rewards", true));
            RewardWithChoiceTemplates = CreateDescriptions<global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardWithChoiceTemplateDescription>(GetNode("reward_with_choice_templates", true));
            FrozenRewards = CreateDescriptions<global::Assets.Core.Models.DomainSpecificLanguage.Reward.FrozenRewards.FrozenRewardDescription>(GetNode("frozen_rewards", true));
            VirtualRewardViews = CreateDescriptions<global::Assets.Core.Models.DomainSpecificLanguage.Reward.VirtualRewards.VirtualRewardViewDescription>(GetNode("virtual_rewards_view", true));
            Requirements = CreateInjectedDescriptions<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementContainer.IRequirementContainer>(GetNode("requirements", true));
            GpgsAchievements = CreateDescriptions<global::Assets.Core.Manager.GpgsAchievements.GpgsAchievementDescription>(GetNode("gpgs_achievements", true));
            IDictionary<string, object> gpgsGameStatsNode = GetNode("gpgs_game_stats", true);
            GpgsGameStatsSettings = new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatsSettings(gpgsGameStatsNode.TryGetNode("settings"));
            GpgsGameStatEvents = CreateDescriptions<global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventDescription>(gpgsGameStatsNode.TryGetNode("events"));
            Actions = CreateInjectedDescriptions<global::Assets.Core.Models.Actions.IActionDescription>(GetNode("actions", true));
            Actions.Merge(CreateTypedDescriptions<global::Assets.Core.Models.Actions.AdsActionDescription, global::Assets.Core.Models.Actions.IActionDescription>(GetNode("ads_actions", true)));
            ShopActionDescriptions = CreateInjectedDescriptions<global::Assets.Core.Models.Actions.ShopActionDescription>(GetNode("shop_actions", true));
            InventoriesGetters = CreateInjectedDescriptions<global::Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter.IInventoriesGetterContainer>(GetNode("inventories_getters", true));
            LocationObjectComponents = CreateTypedDescriptions<global::Assets.Core.Models.Users.ObjectComponents.IObjectComponentDescription>(GetNode("location_object_components", true));
            Tips = new global::Assets.Core.Game.Start.Tips(GetNode("tips_view", true));
            SceneViews = CreateTypedDescriptions<global::Assets.Core.Models.Scene.View.GameSceneView>(GetNode("scene_views", true));
            SceneUnloadResolvers = CreateTypedDescriptions<global::Assets.Core.Game.Scenes.SceneUnloadResolver>(GetNode("scene_unload_resolvers", true));
            AudioViews = new global::Assets.Core.Models.Audio.AudioViews(GetNode("audio_views", true));
            VideoViews = new global::Assets.Core.Models.Video.VideoViews(GetNode("video_views", true));
            FurnitureCatsDescription = new global::Assets.Core.Game.Battle.Cats.FurnitureCatsDescription(GetNode("furniture_cats", true));
            FishRewardsCalculationDescription = new global::Assets.Core.Models.FishingFacilities.FishRewards.FishRewardsCalculationDescription(GetNode("fish_rewards_calculation", true));
            ContentViews = new global::Assets.Core.Models.Content.ContentViews(GetNode("content_view", true));
            InventoryStackViews = new global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackViews(GetNode("inventory_stack_view", true));
            InventoryViews = new global::Assets.Core.Models.InventoryModels.Inventory.View.InventoryViews(GetNode("inventories_view", true));
            LootObjectViews = CreateTypedDescriptions<global::Assets.Core.Models.LootObjects.Views.LootObjectView>(GetNode("loot_object_views", true));
            DragBoxObjectViews = new global::Assets.Core.Models.DragBoxObjects.Views.DragBoxObjectViews(GetNode("drag_box_object_views", true));
            ResourceObjectViews = new global::Assets.Core.Models.ResourceObjects.Views.ResourceObjectViews(GetNode("resource_object_views", true));
            WeaponViews = new global::Assets.Core.Models.Weapon.Views.WeaponViews(GetNode("weapon_views", true));
            GradesViews = new global::Assets.Core.Models.Builder.Building.Views.StructureViews(GetNode("grade_views", true));
            FurnitureViews = new global::Assets.Core.Models.Builder.Building.Views.StructureViews(GetNode("furniture_views", true));
            CollectionViews = new global::Assets.Core.Models.Builder.Building.Views.CollectionViews(GetNode("collection_views", true));
            LocationDecorObjectViews = CreateTypedDescriptions<global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView>(GetNode("location_decor_object_views", true));
            RandomDecorViews = CreateDescriptions<global::Assets.Core.Models.DecorObjects.Views.RandomDecorView>(GetNode("random_decor_views", true));
            HordeViews = new global::Assets.Core.Models.Horde.View.HordeViews(GetNode("horde_views", true));
            LocationEventActions = CreateInjectedDescriptions<global::Assets.Core.Models.LocationEventAction.Container.ILocationEventActionDescriptionContainer>(GetNode("location_event_actions", true));
            LocationEvents = CreateInjectedDescriptions<global::Assets.Core.Models.LocationEvent.Container.ILocationEventDescriptionContainer>(GetNode("location_events", true));
            BunkerObjectViews = CreateDescriptions<global::Assets.Core.Models.Generator.ObjectPriceViews>(GetNode("bunker_object_views", true));
            PointOfInterestSpawnScenarios = new global::Assets.Core.Models.Location.PointOfInterestSpawnScenariosDescription(GetNode("point_of_interest_spawn_scenarios", true));
            SpawnerPools = CreateDescriptions(GetNode("spawner_pools", true), (string key, IDictionary<string, object> node) => new global::Assets.Core.Models.Location.Spawners.SpawnerPoolBookDescription(key, node));
            IDictionary<string, object> locationsNode = GetNode("locations", true);
            Locations = CreateLazyDescriptions(locationsNode, (string id, IDictionary<string, object> rawData) => FactoryManager.Factory.SimpleBuild<LocationDescription>(id, rawData));
            LocationLites = CreateLazyDescriptions(locationsNode, (string id, IDictionary<string, object> rawData) => LocationLiteDescription.Create(id, rawData));
            LocationStructureDescriptions = CreateDescriptions<global::Assets.Core.Models.Location.LocationStructureDescription>(GetNode("location_structures", true));
            LocationStructureSettingsDescription = new global::Assets.Core.Models.Location.LocationStructureSettingsDescription(GetNode("location_structure_settings", true));
            ResourceDescriptions = CreateTypedDescriptions<global::Assets.Core.Models.Resources.Description.IResourceDescription>(GetNode("resources", true));
            Weapons = CreateDescriptions<global::Assets.Core.Models.Weapon.WeaponDescription>(GetNode("weapons", true));
            Tools = CreateDescriptions<global::Assets.Core.Models.Tool.ToolDescription>(GetNode("tools", true));
            FishingRods = CreateDescriptions<global::Assets.Core.Models.Tool.FishingRodDescription>(GetNode("fishing_rods", true));
            Items = CreateTypedDescriptions<global::Assets.Core.Models.Items.ItemDescription>(GetNode("items", true));
            Avatars = CreateDescriptions<global::Assets.Core.Models.Avatar.AvatarDescription>(GetNode("avatars", true));
            Researches = CreateDescriptions<global::Assets.Core.Models.Research.ResearchDescription>(GetNode("researches", true));
            Recipes = CreateDescriptions<global::Assets.Core.Models.Recipe.RecipeDescription>(GetNode("recipes", true));
            ButtonModelStates = CreateTypedDescriptions<global::Assets.Core.Manager.ModelViews.ButtonModelState>(GetNode("button_model_states", true));
            ButtonDescriptions = CreateDescriptions<global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonDescription>(GetNode("buttons_view", true));
            ButtonModelViews = CreateTypedDescriptions<global::Assets.Core.Manager.ModelViews.ButtonViewModelDescription>(GetNode("button_model_views", true));
            Raids = CreateDescriptions<global::Assets.Core.Models.Builder.RaidGraph.RaidDescription>(GetNode("raids", true));
            RaidBreakPrices = CreateDescriptions<global::Assets.Core.Models.Builder.RaidGraph.RaidBreakPriceDescription>(GetNode("raid_break_prices", true));
            SellableBuilderPlots = CreateDescriptions<global::Assets.Core.Models.Builder.Grid.SellableBuilderPlotDescription>(GetNode("sellable_builder_plots", true));
            LocationActions = CreateTypedDescriptions<global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.LocationActionDescriptionBase>(GetNode("location_actions", true));
            LocationActionsView = CreateTypedDescriptions<global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.LocationActionViewDescriptionBase>(GetNode("location_actions_view", true));
            LocationObjectDescriptions = CreateTypedDescriptions<global::Assets.Core.Models.Users.LocationObject.LocationObjectDescription>(GetNode("location_objects", true));
            LocationActionResolversDescriptions = CreateTypedDescriptions<global::Assets.Core.Models.Users.LocationObject.ILocationActionResolver>(GetNode("location_object_action_resolvers", true));
            MinigameViews = CreateTypedDescriptions<global::Assets.Core.Models.Minigames.Views.MinigameViewDescription>(GetNode("minigame_views", true));
            Minigames = CreateTypedDescriptions<global::Assets.Core.Models.Minigames.MinigameDescription>(GetNode("minigames", true));
            Inventories = CreateDescriptions<global::Assets.Core.Models.InventoryModels.Inventory.InventoryDescription>(GetNode("inventories", true));
            InventoriesBlackList = CreateDescriptions<global::Assets.Core.Models.InventoryModels.Inventory.InventoryBlackListDescription>(GetNode("inventories_black_list", true));
            InventoryStacks = CreateTypedDescriptions<InventoryStackDescription>(GetNode("inventory_stacks", true));
            ServerAssociatedStacks = new global::Assets.Core.Models.InventoryModels.InventoryStack.ServerAssociatedStacks(GetNode("server_associated_stacks", true));
            GlobalMaps = CreateDescriptions<global::Assets.Core.Game.GlobalMap.Models.GlobalMapDescription>(GetNode("global_maps", true));
            Traps = CreateTypedDescriptions<global::Assets.Core.Models.Traps.TrapDescription>(GetNode("traps", true));
            TrapsView = CreateTypedDescriptions<global::Assets.Core.Models.Traps.View.TrapViewDescription>(GetNode("traps_view", true));
            Grades = CreateTypedDescriptions<global::Assets.Core.Models.Builder.Grade.IGradeDescription>(GetNode("builder_grades", true));
            BuildingUpgraders = CreateTypedDescriptions<global::Client.Models.Builder.Building.UpgradeResolvers.IBuildingUpgraderDescription>(GetNode("building_upgraders", true));
            BuilderFoundaments = CreateInjectedDescriptions<global::Assets.Core.Models.Builder.Building.IGradableBuildingDescription>(GetNode("builder_foundaments", true));
            BuilderWalls = CreateInjectedDescriptions<global::Assets.Core.Models.Builder.Building.IGradableBuildingDescription>(GetNode("builder_walls", true));
            BuilderSupply = CreateInjectedDescriptions<global::Assets.Core.Models.Builder.Building.ISupplyGradableBuildingDescription>(GetNode("builder_supply", true));
            BuilderFurnitures = CreateTypedDescriptions<global::Assets.Core.Models.Builder.Building.IFurnitureBuildingDescription>(GetNode("builder_furnitures", true));
            BuilderFurniturePools = CreateFurniturePools(GetNode("builder_furniture_pools", true));
            BuilderGrids = CreateTypedDescriptions<global::Assets.Core.Models.Builder.Grid.IBuilderGridDescription>(GetNode("builder_grids", true));
            WorkbenchSkipTimers = CreateTypedDescriptions<global::Assets.Core.Models.Builder.Workbench.WorkbenchSkipTimerDescription.IWorkbenchSkipTimerDescription>(GetNode("workbench_skip_timers", true));
            WorkbenchRecipes = CreateTypedDescriptions<global::Assets.Core.Models.Builder.Workbench.IWorkbenchRecipeDescription>(GetNode("workbench_recipes", true));
            CookingRules = new global::Assets.Core.Models.Builder.CookingWorkbench.CookingRulesDescription(GetNode("cooking_rules", true));
            Workbenches = CreateTypedDescriptions<global::Assets.Core.Models.Builder.Workbench.IWorkbenchDescription>(GetNode("workbenches", true));
            PlayerWorkbenches = CreateDescriptions<global::Assets.Core.Models.PlayerInventories.PlayerWorkbenchDescription>(GetNode("player_workbenches", true));
            DailyLogin = new global::Assets.Core.Models.DailyLogin.DailyLoginDescription("daily_login", GetNode("daily_login", true));
            BuilderCollections = CreateTypedDescriptions<global::Assets.Core.Models.Builder.Collections.IBuildingCollectionDescription>(GetNode("builder_collections", true));
            BuilderCategories = CreateTypedDescriptions<global::Assets.Core.Models.Builder.BuilderCategories.Descriptions.IBuilderCategoryDescription>(GetNode("builder_categories", true));
            PlayerCollections = CreateInjectedDescriptions<global::Assets.Core.Models.Builder.Collections.IBuildingCollectionDescription>(GetNode("player_collections", true));
            Hordes = CreateInjectedDescriptions<global::Assets.Core.Models.Horde.IHordeDescription>(GetNode("hordes", true));
            TraderRecipes = CreateInjectedDescriptions<global::Assets.Core.Models.Trader.ITraderRecipeDescription>(GetNode("trader_recipes", true));
            Traders = CreateInjectedDescriptions<global::Assets.Core.Models.Trader.ITraderDescription>(GetNode("traders", true));
            Effects = CreateTypedDescriptions<global::Assets.Core.Models.Effect.IEffectDescription>(GetNode("effects", true));
            EffectViews = CreateTypedDescriptions<global::Assets.Core.Models.Effect.Views.ViewDescriptions.IEffectViewDescription>(GetNode("effect_views", true));
            States = CreateTypedDescriptions<global::Assets.Core.Models.State.IStateDescription>(GetNode("states", true));
            Rfm = CreateDescriptions<global::Assets.Core.Models.Rfm.RfmDescription>(GetNode("rfm", true));
            RfmOffers = new global::Assets.Core.Models.Rfm.RfmOffersDescription("", GetNode("rfm_offers", true));
            ExternalBehaviorAvatars = BuildExternalAvatars("external_behaviour_avatars", true);
            Blackboards = CreateDescriptions<global::Assets.Core.Models.DomainSpecificLanguage.Behaviour.BlackboardDataDescription>(GetNode("blackboards", true));
            Behaviours = new LazyMaterializedDictionary<global::Assets.Core.Models.DomainSpecificLanguage.BehaviourContainer.IBehaviourContainer>(GetNode("behaviours", true), (string key, IDictionary<string, object> rawData) => FactoryManager.Factory.SimpleBuild<global::Assets.Core.Models.DomainSpecificLanguage.BehaviourContainer.IBehaviourContainer>(key, rawData));
            Transport = CreateDescriptions<global::Assets.Core.Models.Transport.TransportDescription>(GetNode("transport", true));
            LocationCampfires = CreateDescriptions<global::Assets.Core.Models.LocationCampfires.LocationCampfireDescription>(GetNode("location_campfires", true));
            BehaviourTreeNodes = new LazyMaterializedDictionary<global::Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.Container.IBehaviourTreeNodeDescriptionContainer>(GetNode("behaviour_tree_nodes", true), (string key, IDictionary<string, object> rawData) => FactoryManager.Factory.SimpleBuild<global::Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.Container.IBehaviourTreeNodeDescriptionContainer>(key, rawData));
            ExternalBehaviourNodes = new LazyMaterializedDictionary<global::Assets.Core.Models.DomainSpecificLanguage.Behaviour.Node.IBehaviourNodeDescription>(GetNode("external_behaviour_nodes", true), (string key, IDictionary<string, object> rawData) => FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Behaviour.Node.IBehaviourNodeDescription>(rawData.GetString("type", ""), key, rawData));
            BehaviourTreeConditions = new LazyMaterializedDictionary<global::Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.Container.IBehaviourNodeConditionDescriptionContainer>(GetNode("behaviour_tree_conditions", true), (string key, IDictionary<string, object> rawData) => FactoryManager.Factory.SimpleBuild<global::Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.Container.IBehaviourNodeConditionDescriptionContainer>(key, rawData));
            Healers = CreateInjectedDescriptions<global::Assets.Core.Models.Healer.IHealerDescription>(GetNode("healers", true));
            ShopGachasDescriptions = CreateDescriptions<global::Assets.Core.Models.Shop.ShopGacha.ShopGachaDescription>(GetNode("shop_gachas", true));
            ShopDotaGachasDescriptions = CreateTypedDescriptions<global::Assets.Core.Models.Shop.ShopGacha.IShopDotaGachaDescription>(GetNode("shop_dota_gachas", true));
            ShopPoolGachasDescriptions = CreateDescriptions<global::Assets.Core.Models.Shop.ShopGacha.ShopPoolGachaDescription>(GetNode("shop_pool_gachas", true));
            ShopSelectItemsPackDescriptions = CreateDescriptions<global::Assets.Core.Models.Shop.ShopGacha.ShopSelectItemsPackDescription>(GetNode("shop_select_items_packs", true));
            RandomModelsDescription = CreateDescriptions<global::Assets.Core.Models.Randoms.RandomModelsDescription>(GetNode("randoms", true));
            ShopInboxItemsDescription = new global::Assets.Core.Models.Shop.ShopInboxItem.ShopInboxItemsDescription("0", GetNode("inbox_items", true));
            ShopCumulativeBoxDescriptions = CreateDescriptions<global::Assets.Core.Models.Shop.ShopCumulativeBox.ShopCumulativeBoxDescription>(GetNode("shop_cumulative_boxes", true));
            ShopDefferedSetDescriptions = CreateDescriptions<global::Assets.Core.Models.Shop.ShopDefferedSet.ShopDefferedSetDescription>(GetNode("shop_deffered_sets", true));
            ShopAbonementsDescriptions = CreateTypedDescriptions<global::Assets.Core.Models.Shop.ShopAbonement.IShopAbonementDescription>(GetNode("shop_abonements", true));
            LocationObjectCheckers = CreateTypedDescriptions<global::Assets.Core.Models.Users.LocationObjectChecker.ILocationObjectChecker>(GetNode("location_object_checkers", true));
            Versions = CreateDescriptions<global::Assets.Core.Models.Versions.VersionDescription>(GetNode("versions", true));
            PlayerInventoryDescriptions = CreateDescriptions<global::Assets.Core.Models.PlayerInventories.PlayerInventoryDescription>(GetNode("player_inventories", true));
            DeathAnimationViews = new global::Assets.Core.Models.Avatar.View.DeathAnimationViews(GetNode("death_animation_views", true));
            AvatarsView = CreateDescriptions<global::Assets.Core.Models.Avatar.View.AvatarViewDescription>(GetNode("avatars_view", true));
            WorkbenchesView = CreateTypedDescriptions<global::Assets.Core.Models.Builder.Workbench.View.IWorkbenchView>(GetNode("workbenches_view", true));
            RecipesView = CreateDescriptions<global::Assets.Core.Models.Recipe.RecipeViewDescription>(GetNode("recipes_view", true));
            ToolsView = CreateDescriptions<global::Assets.Core.Models.Tool.ToolViewDescription>(GetNode("tools_view", true));
            LocationsView = CreateDescriptions<global::Assets.Core.Models.Location.LocationViewDescription>(GetNode("locations_view", true));
            AutopassingLocationViews = CreateDescriptions<global::Assets.Core.Models.Location.AutoPassingLocationViewDescription>(GetNode("autopassing_location_views", true));
            GlobalMapsView = CreateDescriptions<global::Assets.Core.Game.GlobalMap.Models.GlobalMapViewDescription>(GetNode("global_maps_view", true));
            HealerViews = CreateDescriptions<global::Assets.Core.Models.Healer.View.HealerView>(GetNode("healer_views", true));
            AvatarDeathAnimationViews = CreateTypedDescriptions<global::Assets.Core.Models.Avatar.View.AvatarDeathAnimations.AvatarDeathAnimationsViewDescription>(GetNode("death_animation_associations", true));
            ShopPacks = CreateTypedDescriptions<global::Assets.Core.Game.Shop.Views.Packs.ShopPackViewDescriptionBase>(GetNode("shop_packs", true));
            ShopSales = CreateDescriptions<global::Assets.Core.Game.Shop.Views.Packs.IShopSaleDescription>(GetNode("shop_sales", true));
            RfmPatchedPacks = CreateTypedDescriptions<global::Assets.Core.Game.Shop.Views.Packs.ShopPackViewDescriptionBase>(GetNode("rfm_packs", true));
            ShopViews = CreateTypedDescriptions<global::Assets.Core.Game.Shop.Views.ShopViewDescription>(GetNode("shop_view", true));
            TransportViews = new global::Assets.Core.Models.Transport.View.TransportViews(GetNode("transport_views", true));
            LocationTriggerObjectViews = new global::Assets.Core.Game.Battle.Location.Generation.LocationTriggerObjectViews(GetNode("location_trigger_views", true));
            ResourceViewDescriptions = CreateDescriptions<global::Assets.Core.Game.Shop.ResourceViewDescriptions.ResourceViewDescription>(GetNode("resources_view", true));
            ServerResourceViewDescriptions = CreateDescriptions<global::Assets.Core.Game.Shop.ResourceViewDescriptions.ServerResourceViewDescription>(GetNode("server_resources_view", true));
            ShopGachasViewDescriptions = CreateDescriptions<global::Assets.Core.Game.Shop.Views.Gacha.ShopGachaViewDescription>(GetNode("shop_gachas_views", true));
            ShopDotaGachasViewDescriptions = CreateTypedDescriptions<global::Assets.Core.Game.Shop.Views.Gacha.ShopDotaGachaViewDescription>(GetNode("shop_dota_gachas_views", true));
            ShopPoolGachasViewDescriptions = CreateDescriptions<global::Assets.Core.Game.Shop.Views.Gacha.ShopPoolGachaViewDescription>(GetNode("shop_pool_gachas_views", true));
            ShopSelectItemsPackViewDescriptions = CreateDescriptions<global::Assets.Core.Game.Shop.Views.Gacha.ShopSelectItemsPackViewDescription>(GetNode("shop_select_items_packs_views", true));
            ShopInboxItemsViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Shop.View.ShopInboxItemViewDescription>(GetNode("inbox_items_view", true));
            ShopMysteryBoxViewDescriptions = CreateTypedDescriptions<global::Assets.Core.Game.Shop.Views.MysteryBoxes.IMysteryBoxViewDescription>(GetNode("shop_mystery_boxes_view", true));
            ShopCumulativeBoxesViewDescriptions = CreateDescriptions<global::Assets.Core.Game.Shop.Views.CumulativeBoxes.ShopCumulativeBoxViewDescription>(GetNode("shop_cumulative_boxes_view", true));
            ShopDefferedSetsViewDescriptions = CreateDescriptions<global::Assets.Core.Game.Shop.Views.ShopDefferedSetViewDescription>(GetNode("shop_deffered_sets_view", false));
            ShopAbonementViewDescriptions = CreateTypedDescriptions<global::Assets.Core.Game.Shop.Views.Abonement.SeasonLineAbonementViewDescription>(GetNode("shop_abonements_view", true));
            SyncCharacterViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncCharacterViewDescription>(GetNode("sync_characters_view", true));
            LocationObjectsViews = CreateTypedDescriptions<global::Assets.Core.Models.Users.LocationObject.View.LocationObjectViewDescription>(GetNode("location_objects_view", true));
            SyncSpellViewDescriptions = CreateDescriptions<global::Assets.Core.Sync.Controllers.Battle.Spells.SyncSpellViewDescription>(GetNode("sync_spells_view", true));
            SyncAnimationsViewDescription = CreateDescriptions<global::Assets.Core.Sync.Controllers.Battle.Spells.SyncAnimationsViewDescription>(GetNode("sync_animations_view", true));
            SyncInventoryItemViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncInventoryItemViewDescription>(GetNode("sync_inventory_items_view", true));
            SyncSlotViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncSlotViewDescription>(GetNode("sync_slots_view", true));
            SyncGachaViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncGachaViewDescription>(GetNode("sync_gachas_view", true));
            SyncCumulativePackViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncCumulativePackViewDescription>(GetNode("sync_cumulative_pack_views", true));
            SyncMapPointsViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncMapPointViewDescription>(GetNode("sync_map_points_view", true));
            SyncInventoryViews = new global::Assets.Core.Models.InventoryModels.Inventory.View.InventoryViews(GetNode("sync_inventories_view", true));
            ClanBadwords = GetNode("badwords", true).GetHashSetString("clan");
            StackToResourceExchanges = CreateDescriptionsTypedDescriptions<global::Assets.Core.Models.StackToResourceConverters.IStackToResourceExchange>(GetNode("stack_to_resource_converters", true));
            PetColors = CreateDescriptions<global::Assets.Core.Models.PetColor.PetColorDescription>(GetNode("pet_colors", true));
            ResourceObjects = CreateDescriptions<global::Assets.Core.Models.ResourceObjects.ResourceObjectDescription>(GetNode("resource_objects", true));
            LootObjects = CreateDescriptions<global::Assets.Core.Models.LootObjects.LootObjectDescription>(GetNode("loot_objects", true));
            StackPrices = GetNode("stack_prices", true).ToFloatDictionary();
            StackDropLists = CreateDescriptions(GetNode("stack_drop_lists", true), (string key, IDictionary<string, object> node) => new global::Assets.Core.Models.Loot.StackDropListDescription(key, node));
            LootPools = CreateDescriptions(GetNode("loot_pools", true), (string key, IDictionary<string, object> node) => new global::Assets.Core.Models.Loot.LootPoolDescription(key, node));
            DragBoxes = CreateDescriptions<global::Assets.Core.Models.DragBoxObjects.DragBoxObjectDescription>(GetNode("drag_box_objects", true));
            PetColorsView = CreateDescriptions<global::Assets.Core.Models.PetColor.View.PetColorViewDescription>(GetNode("pet_colors_view", true));
            PetFeedItems = CreateDescriptions<global::Assets.Core.Models.PetFeedItem.PetFeedItemDescription>(GetNode("pet_feed_items", true));
            PetPerks = CreateDescriptions<global::Assets.Core.Models.PetPerks.PetPerkDescription>(GetNode("pet_perks", true));
            PetNamesView = new global::Assets.Core.Models.PetNames.PetNamesViewDescription(GetNode("pet_names_view", true));
            RecyclingView = new global::Assets.Core.Game.Dialogs.Inventory.Recycling.View.RecyclingViewDescription(GetNode("recycling_view", true));
            BioreactorView = new global::Assets.Core.Game.Dialogs.Inventory.Bioreactor.View.BioreactorViewDescription(GetNode("bioreactor_view", true));
            PlayerPerks = new global::Assets.Core.Models.PlayerPerks.PlayerPerkDescriptions("player_perks", GetNode("player_perks", true));
            ItemsPerks = CreateDescriptions(GetNode("items_perks", true), (string id, IDictionary<string, object> node) => new global::Assets.Core.Models.PlayerPerks.ItemsPerkDescription(id, node));
            ItemPerkBonuses = new global::Assets.Core.Models.Builder.Workbench.ItemPerkBonusesDescription("item_perk_bonuses", GetNode("item_perk_bonuses", true));
            TransportPerks = CreateDescriptions<global::Assets.Core.Models.PlayerPerks.PlayerPerkDescriptions>(GetNode("transport_perks", true));
            PlayerPerkSlots = CreateDescriptions<global::Assets.Core.Models.PlayerPerks.PlayerPerkSlotDescription>(GetNode("player_perk_slots", true));
            BoolFlags = CreateDescriptions<global::Assets.Core.Models.BoolFlags.BoolFlagsDescription>(GetNode("bool_flags", true));
            WeaponModules = CreateDescriptions<global::Assets.Core.Models.WeaponModules.WeaponModuleDescription>(GetNode("weapon_modules", true));
            WeaponSlots = CreateDescriptions<global::Assets.Core.Models.WeaponSlots.WeaponSlotDescription>(GetNode("weapon_slots", true));
            WeaponStats = CreateTypedDescriptions<global::Assets.Core.Models.WeaponStats.WeaponStatDescription>(GetNode("weapon_stats", true));
            WeaponStatAmounts = CreateTypedDescriptions<global::Assets.Core.Models.WeaponStatAmount.IWeaponStatAmount>(GetNode("weapon_stat_amounts", true));
            WeaponStatAmountsView = CreateTypedDescriptions<global::Assets.Core.Models.WeaponStatAmount.View.IWeaponStatAmountView>(GetNode("weapon_stat_amounts_view", true));
            TransportPerkViews = CreateDescriptions<global::Assets.Core.Models.PlayerPerks.Views.PlayerPerkViews>(GetNode("transport_perks_view", true));
            PlayerPerkViews = new global::Assets.Core.Models.PlayerPerks.Views.PlayerPerkViews("player_perks_view", GetNode("player_perks_view", true));
            ItemsPerksViews = CreateDescriptions(GetNode("items_perks_view", true), (string id, IDictionary<string, object> node) => new global::Assets.Core.Models.PlayerPerks.Views.PlayerPerkView(id, node, null));
            WeaponModuleView = new global::Assets.Core.Models.WeaponModules.View.WeaponModulesView(GetNode("weapon_modules_view", true));
            WeaponSlotsView = CreateDescriptions<global::Assets.Core.Models.WeaponSlots.View.WeaponSlotView>(GetNode("weapon_slots_view", true));
            DeepLinks = CreateTypedDescriptions<global::Assets.Core.Models.DeepLink.DeepLink>(GetNode("deep_links", true));
            LocationSoundDescriptions = CreateDescriptions<global::Assets.Core.Game.Battle.Location.Sounds.LocationSoundDescription>(GetNode("location_sound_effect_views", true));
            Stats = CreateTypedDescriptions<global::Assets.Core.Models.Resources.Description.IResourceDescription>(GetNode("stats", true));
            StatsViewDescriptions = CreateDescriptions<global::Assets.Core.Game.Shop.ResourceViewDescriptions.ResourceViewDescription>(GetNode("stats_view", true));
            Gifts = CreateInjectedDescriptions<global::Assets.Core.Models.Actions.IActionDescription>(GetNode("gifts", true));
            Quests = CreateTypedDescriptions<global::Assets.Core.Models.QuestsNew.QuestDescription>(GetNode("quests", true));
            FurnitureSpecializationViews = CreateDescriptions<global::Assets.Core.Game.Dialogs.FurnitureSpecializationDialog.FurnitureSpecializationDescription>(GetNode("furniture_specialization_views", true));
            Migrations = RawNodeDetacher.DetachRawNode(GetNode("migrations", true));
            Notifications = CreateTypedDescriptions<global::Assets.Core.Manager.Notifications.INotificationDescription>(GetNode("notifications", true));
            Analytics = new global::Assets.Core.Manager.AnalyticsDescription(GetNode("analytics", true));
            AppsFlyerRules = new global::Assets.Core.Manager.AppsFlyerRulesDescription(GetNode("apps_flyer_rules", true));
            InitAnalytics = CreateDescriptions<global::Client.Manager.Analytics.InitAnalyticsEventParameterDescriptions.InitAnalyticsDescription>(GetNode("init_analytics", true));
            PlayerNode = RawNodeDetacher.DetachRawNode(GetNode("player", true));
            WeaponModulesTooltipRarityViewDescription = new global::Assets.Core.Game.Battle.Gui.Tooltip.WeaponModulesTooltipRarityViewDescription(ContentViews["weapon_module_rarity_color_set"].ParamsNode);
            DogBreeds = new global::Assets.Core.Models.Pets.Breeds.DogBreeds(GetNode("dog_breeds", true));
            DogsModelDescription = new global::Assets.Core.Models.Pets.DogsModelDescription(GetNode("dogs_model", true));
            NewPlayerBuffDescription = new global::Assets.Core.Models.Users.NewPlayerBuffDescription(GetNode("new_player_buff", true));
            RobodogModelDescription = new global::Assets.Core.Models.Pets.RobodogModelDescription(GetNode("robodog_model", true));
            CatsDescription = new global::Assets.Core.Models.Cats.CatsDescription(GetNode("cats", true));
            Companions = new global::Assets.Core.Models.Companions.CompanionsDescription(GetNode("companions", true));
            CompanionsView = new global::Assets.Core.Models.Companions.CompanionsViewDescription(GetNode("companions_view", true));
            DogSkinViewDescriptions = CreateDescriptions<global::Assets.Core.Game.Battle.Pets.DogSkinViewDescription>(GetNode("dog_skin_views", true));
            CharacterControllerGenerators = CreateTypedDescriptions<global::Assets.Core.Game.Battle.Character.CharacterControllerGenerators.ICharacterControllerGenerator>(GetNode("character_controller_generators", true));
            QuestsTasksViewDescription = new global::Assets.Core.Game.Battle.Quests.QuestsTasksViewDescription(ContentViews["quest_tasks"].ParamsNode);
            QuestsCharacterUiViewDescription = new global::Assets.Core.Game.Battle.Quests.QuestsCharacterUIViewDescription(ContentViews["quests_ui_monitor"].ParamsNode);
            SyncLocationViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncLocationViewDescription>(GetNode("sync_locations_view", true));
            SyncBattleViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncBattleViewDescription>(GetNode("sync_battles_view", true));
            LocationComponentDescriptions = CreateTypedDescriptions<global::Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions.ILocationComponentDescription>(GetNode("location_components", true));
            LocationBehaviours = CreateTypedDescriptions<global::Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions.ILocationBehaviourDescription>(GetNode("location_behaviours", true));
            LocationComponentViewDescriptions = CreateTypedDescriptions<global::Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions.ILocationComponentViewDescription>(GetNode("location_view_components", true));
            LocationViewBehaviours = CreateTypedDescriptions<global::Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions.ILocationBehaviourViewDescription>(GetNode("location_view_behaviours", true));
            TutorialScenario = CreateDescriptions<global::Assets.Core.Game.Battle.BehaviourTreeDescription>(GetNode("tutorial_scenario", true));
            SettlerJobs = new global::Assets.Core.Models.Location.SettlerJobs.SettlerJobs(GetNode("settler_jobs", true));
            SyncCraftRecipeViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncCraftRecipeViewDescription>(GetNode("sync_craft_recipes_view", true));
            SyncClientLocationDecorationViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncClientLocationDecorationViewDescription>(GetNode("sync_client_location_decorations_view", true));
            SyncProceduralLocationStaticObstacleViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncProceduralLocationStaticObstacleViewDescription>(GetNode("sync_procedural_location_static_obstacles_view", true));
            SyncLocationThemeDecorationViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncLocationThemeDecorationViewDescription>(GetNode("sync_location_theme_decorations_view", true));
            SyncLocationThemeViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncLocationThemeViewDescription>(GetNode("sync_location_themes_view", true));
            SyncDeathAnimationViews = new global::Assets.Core.Models.Sync.SyncDeathAnimationViews(GetNode("sync_death_animation_views", false));
            SyncBuffViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.Rating.SyncBuffViewDescription>(GetNode("sync_buff_views", false));
            SyncMailboxLetterTemplates = CreateTypedDescriptions<global::Assets.Core.Models.Sync.Mailbox.Templates.SyncMailboxLetterTemplate>(GetNode("sync_mailbox_letter_templates_view", false));
            SyncMailboxLetterDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.Mailbox.SyncMailboxLetterDescription>(GetNode("sync_mailbox_letters", false));
            SyncSquadLocationViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncSquadLocationViewDescription>(GetNode("sync_squad_location_view_descriptions", false));
            SyncWorkbenchViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncWorkbenchViewDescription>(GetNode("sync_workbenches_view", false));
            SyncTimeFuelWorkbenchViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncFuelWorkbenchViewDescription>(GetNode("sync_time_fuel_workbenches_view", false));
            SyncConsumableFuelWorkbenchViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncFuelWorkbenchViewDescription>(GetNode("sync_consumable_fuel_workbenches_view", false));
            SyncSelfItemsCollectionViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncSelfItemsCollectionViewDescription>(GetNode("sync_self_items_collections_view", false));
            SyncSlotWorkbenchViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncSlotWorkbenchViewDescription>(GetNode("sync_slot_workbenches_view", false));
            SyncCharacterSkinGroupViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.Skins.SyncCharacterSkinGroupViewDescription>(GetNode("sync_skin_group_views", true));
            SyncSkinSchemeViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.Appearance.SyncSkinSchemeViewDescription>(GetNode("sync_skin_scheme_views", true));
            SyncQuickTournamentViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncQuickTournamentViewDescription>(GetNode("sync_quick_tournament_views", false));
            SyncMailboxEventLetterDescriptions = new global::Assets.Core.Models.Sync.Mailbox.SyncInboxEventMessageDescriptions(GetNode("sync_mailbox_event_letters", false));
            DeadInventories = GetNode("dead_inventories", true).ToIntDictionary();
            SlumsTasksViewDescriptions = CreateDescriptions<global::Assets.Core.Sync.Views.Tasks.TasksViewDescription>(GetNode("sync_slums_tasks_view_descriptions", false));
            DormitoryTasksViewDescription = CreateDescriptions<global::Assets.Core.Sync.Views.Tasks.TasksViewDescription>(GetNode("sync_dormitory_tasks_view_descriptions", false));
            Diaries = CreateDescriptions<global::Assets.Core.Models.Diaries.DiaryDescription>(GetNode("diaries", true));
            DiaryViews = CreateDescriptions<global::Assets.Core.Models.Diaries.DiaryViewDescription>(GetNode("diary_views", true));
            Seasons = CreateDescriptions<global::Assets.Core.Models.Seasons.SeasonDescription>(GetNode("seasons", true));
            PoolKeeperItems = CreateDescriptions<global::Assets.Core.GameCache.PoolKeeperItemDescription>(GetNode("pool_keeper", true));
            SyncStorageRentalPlanViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncStorageRentalPlanViewDescription>(GetNode("sync_storage_rental_plan_views", true));
            SyncDeathReasonViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncDeathReasonViewDescription>(GetNode("sync_death_reason_views", true));
            OverlayDialogs = CreateDescriptions<global::Assets.Core.Models.Dialogs.OverlayDialogDescription>(GetNode("overlay_dialogs_view", true));
            Dialogs = CreateDescriptions<global::Assets.Core.Models.Dialogs.DialogDescription>(GetNode("dialogs_view", true));
            InfoDialogs = CreateDescriptions<global::Assets.Core.Game.Features.InfoView.InfoDialogDescription>(GetNode("info_dialogs_view", true));
            InventoryPanels = CreateDescriptions<global::Assets.Core.Models.Dialogs.InventoryPanelDescription>(GetNode("inventory_panels", true));
            SyncBusinessGradeViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncBusinessGradeViewDescription>(GetNode("sync_business_grade_views", true));
            SyncContractViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncContractViewDescription>(GetNode("sync_contract_views", true));
            SoundEnvironmentZones = new global::Assets.Core.Models.Audio.SoundEnvironmentZones(GetNode("sound_environments_view", true));
            SyncStallSkinsViewDescription = CreateDescriptions<global::Assets.Core.Models.Sync.SyncStallSkinsViewDescription>(GetNode("sync_stall_skins_view", true));
            RareAvatarColors = new global::Assets.Core.Models.Avatar.View.RareAvatarColorsViewDescription(ContentViews["rare_avatar_colors"].ParamsNode);
            GraveDialogViewDescription = new global::Assets.Core.Game.Dialogs.Inventory.Halloween.GraveDialogViewDescription(ContentViews["grave_dialog"].ParamsNode);
            TutorialDescription = new global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Tutorial.TutorialDescription(ContentViews["tutorial"].ParamsNode);
            RarityTerms = new global::Assets.Core.Manager.RarityTermsDescription(ContentViews["rarity_terms"].ParamsNode);
            SyncPrices = CreateTypedDescriptions<global::Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices.ISyncPrice>(GetNode("sync_prices", true));
            SyncActions = CreateTypedDescriptions<global::Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices.ISyncPriceAction>(GetNode("price_actions", true));
            SyncStringProviders = new global::Assets.Core.Models.Sync.Mailbox.Strings.SyncStringProviders(GetNode("sync_string_providers", true));
            ServerResourcesMigrationDescriptions = CreateDescriptions<global::Assets.Core.Manager.GameLoader.GameLoadSteps.ServerResourcesMigration.ServerResourcesMigrationDescription>(GetNode("server_resources_migrations", true));
            FishingFacilities = CreateDescriptions<global::Assets.Core.Models.FishingFacilities.FishingFacilityDescription>(GetNode("fishing_facilities", true));
            CookingGradeViews = new global::Assets.Core.Models.Cooking.Views.CookingGradeViews(GetNode("cooking_views", true));
            ChristmasTreeToyRatingDescription = new global::Assets.Core.Models.Items.ChristmasTreeToyRatingDescription(GetNode("christmas_tree_toy_rating", true));
            CharacterSkinDescriptions = new global::Assets.Core.Models.Characters.Skins.Descriptions.CharacterSkinDescriptions(GetNode("character_skins", true));
            CharacterSkinViewDescriptions = CreateTypedDescriptions<global::Assets.Core.Models.Characters.Skins.Descriptions.View.ICharacterSkinViewDescription>(GetNode("character_skin_views", true));
            SyncBattlePassDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.BattlePass.SyncBattlePassDescription>(GetNode("sync_battle_passes", true));
            SyncBattlePassViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.BattlePass.SyncBattlePassViewDescription>(GetNode("sync_battle_pass_views", true));
            SingleRatings = CreateDescriptions<global::Assets.Core.Models.Ratings.Descriptions.SingleRatingVariantsDescription>(GetNode("single_ratings", true));
            SingleChallenges = new global::Assets.Core.Models.Challenges.Descriptions.SingleChallengesDescription("single_challenges", GetNode("single_challenges", true));
            SingleChallengesView = new global::Assets.Core.Game.Dialogs.Challenges.Descriptions.SingleChallengesViewDescription(GetNode("single_challenges_view", true));
            ZombieCatchingContracts = new global::Assets.Core.Models.ZombieContracts.ZombieCatchingContracts.Descriptions.ZombieCatchingContractsDescription("zombie_catching_contracts", GetNode("zombie_catching_contracts", true));
            ZombieCatchingContractsView = CreateDescriptions<global::Assets.Core.Models.ZombieContracts.Descriptions.ZombieContractViewDescription>(GetNode("zombie_catching_contracts_view", true));
            ZombieExplorationContracts = new global::Assets.Core.Models.ZombieContracts.ZombieExplorationContracts.Descriptions.ZombieExplorationContractsDescription("zombie_exploration_contracts", GetNode("zombie_exploration_contracts", true));
            ZombieExplorationContractsView = CreateDescriptions<global::Assets.Core.Models.ZombieContracts.Descriptions.ZombieContractViewDescription>(GetNode("zombie_exploration_contracts_view", true));
            DeliveryContractsView = new global::Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions.DeliveryContractsViewDescription(GetNode("delivery_contracts_view", true));
            LaboratoryTerminalPerksDescription = new global::Assets.Core.Game.Dialogs.Laboratory.LaboratoryTerminalPerksDescription(GetNode("laboratory_terminal_perks", true));
            SyncRewardsBoxesViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncRewardsBoxesViewDescription>(GetNode("sync_rewards_boxes_view", true));
            MigrationData = CreateTypedDescriptions<global::Assets.Core.Models.Users.Migrations.MigrationReferences.IMigrationData>(GetNode("migration_data", true));
            SyncApartmentGradeViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.Apartment.SyncApartmentGradeViewDescription>(GetNode("sync_apartment_grade_views", true));
            SyncQuickTournamentTierViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncQuickTournamentTierView>(GetNode("sync_quick_tournament_tier_views", true));
            GoogleTransactionList = GetNode("google_transaction_list", true).GetHashSetString("transactions");
            IosTransactionList = GetNode("ios_transaction_list", true).GetHashSetString("transactions");
            HuaweiTransactionList = GetNode("huawei_transaction_list", true).GetHashSetString("transactions");
            SamsungTransactionList = GetNode("samsung_transaction_list", true).GetHashSetString("transactions");
            RustoreTransactionList = GetNode("rustore_transaction_list", true).GetHashSetString("transactions");
            CatappultTransactionList = GetNode("catappult_transaction_list", true).GetHashSetString("transactions");
            XiaomiTransactionList = GetNode("xiaomi_transaction_list", true).GetHashSetString("transactions");
            SyncSkinGroupDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.Skins.SyncSkinGroupDescription>(GetNode("sync_skin_groups", true));
            SyncFurnitureViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.Furniture.SyncFurnitureViewDescription>(GetNode("sync_furniture_views", true));
            SyncFurnitureGroupViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.Furniture.SyncFurnitureGroupViewDescription>(GetNode("sync_furniture_group_views", true));
            PreloadDialogsViewsDescription = CreateDescriptions<global::Assets.Core.Models.ZombieContracts.Descriptions.PreloadDialogsViewDescription>(GetNode("preload_dialogs_views", true));
            SyncRoomSkinGroupViewDescription = CreateDescriptions<global::Assets.Core.Models.Sync.RoomSkins.SyncRoomSkinGroupViewDescription>(GetNode("sync_room_skin_group_views", true));
            SyncTimeEffectGroupViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncTimeEffectGroupViewDescription>(GetNode("sync_time_effects_group_view", true));
            SyncTimeEffectsViewDescriptions = CreateDescriptions<global::Assets.Core.Models.Sync.SyncTimeEffectViewDescription>(GetNode("sync_time_effects_view", true));
            CalendarDescription = new global::Assets.Core.Game.Dialogs.EventCalendar.Core.Descriptions.CalendarDescription(GetNode("event_calendar", true));
            ActsAndBunkersDialogDescription = new global::Assets.Core.Game.Dialogs.ActsDialog.Descriptions.ActsAndBunkersDialogDescription(GetNode("acts_and_bunkers_dialog", true));
            NewMercenariesDescription = new global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenariesDescription(GetNode("new_mercenaries", true));
            DronesDescription = new global::Assets.Core.Game.Dialogs.Drones.DronesDescription(GetNode("drones", true));
            TrophyRoad = new global::Assets.Core.Game.Dialogs.TrophyRoad.Descriptions.TrophyRoadDescription(GetNode("trophy_road", true), GetNode("trophy_road_chains", true), GetNode("trophy_road_chapters", true));
            Labels = CreateInjectedDescriptions<global::Assets.Core.Models.LabelContainer.ILabelContainer>(GetNode("labels", true));
            IDictionary<string, object> defaultGraphicsQualityNode = _repositories.ContainsKey("default_graphics_quality") ? GetNode("default_graphics_quality", true) : new Dictionary<string, object>();
            DefaultGraphicsQuality = new global::Assets.Core.Models.PcSettings.Descriptions.DefaultGraphicsQualitySettings(defaultGraphicsQualityNode);
            PcSettingsConfigDescription = new global::Assets.Core.Models.PcSettings.Descriptions.PcSettingsConfigDescription("pc_settings_config", GetNode("pc_settings_config", true));
            PcPauseMenuDialogDescription = new global::Assets.Core.Game.Dialogs.PcVersion.Descriptions.PcPauseMenuDialogDescription("pc_pause_menu_view", GetNode("pc_pause_menu_view", true));
            Perks = CreateDescriptions<global::Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats.PerkDescription>(GetNode("perks_view", true));
            BattlerMissions = CreateDescriptions<global::Assets.Core.Models.NewMercenaries.Battler.BattlerMissionDescription>(GetNode("battler_missions", true));
            Modes = new global::Assets.Core.Game.Dialogs.Expeditions.ModesDescription(GetNode("modes", true));
            SyncSynchronizationDescription = new global::Assets.Core.Models.InventoryModels.SyncSynchronization.Description.SyncSynchronizationDescription(GetNode("sync_synchronization", true));
            StackTagsViewDescriptions = CreateDescriptions<global::Assets.Core.Game.Dialogs.Inventory.IStackTagViewDescription>(GetNode("stack_tags_views", true));
            InventoriesChecker = new global::Assets.Core.Models.InventoryModels.InventoriesCheckers.InventoriesChecker(GetNode("inventories_checkers", true));
            ElementalDamageRules = new global::Assets.Core.Models.ElementalDamageRules.ElementalDamageRulesDescription(GetNode("elemental_damage_rules", true));
            CharacterImpacts = new global::Assets.Core.Models.CharacterImpacts.CharacterImpactsDescription(GetNode("impacts", true));
            IDictionary<string, object> eventModelRulesNode = GetNode("event_model_rules", true);
            ExternalAvailabilityProviders = CreateExternalAvailabilityProviders(eventModelRulesNode.GetNode("external_availability_providers"));
            (IDictionary<string, HashSet<string>> groups, Descriptions<global::Client.Models.Users.EventModel.EventModelRuleDescription> rules) = CreateEventModelRules(eventModelRulesNode.GetNode("event_model_groups"));
            EventModelGroups = groups;
            EventModelRules = rules;
            GlobalTimers = CreateTypedDescriptions<global::Assets.Core.Models.GlobalTimers.IGlobalTimerDescription>(GetNode("global_timers", true));
            Regions = CreateDescriptions<global::Assets.Core.Models.RegionalEncounters.RegionDescription>(GetNode("regional_encounters", true));
            CommunicationViews = CreateDescriptions<global::Assets.Core.Models.Builder.Building.Views.CommunicationView>(GetNode("communication_views", true));
            TaskTipColorViews = new global::Assets.Core.Game.Battle.Gui.TaskTip.TaskTipColorViews(ContentViews["tip_colors"].ParamsNode);
            PlayerShops = CreateTypedDescriptions<global::Assets.Core.Game.Shop.Views.IPlayerShopDescription>(GetNode("player_shops", true));
            SyncResourceEventActions = CreateDescriptions<global::Client.Models.Sync.SpentSyncResources.SyncResourceEventActionDescription>(GetNode("sync_resource_event_actions", true));
            GamepadSettings = referencesAssetsContainer.GamepadSettings;
            CurveReferences = referencesAssetsContainer.CurveReferences;
            TransportAssetsContainer = referencesAssetsContainer.TransportAssetsContainer;
            MinimapMeshesSO = referencesAssetsContainer.MinimapMeshesSO;
            LocationSpawnScenarios = CreateDescriptions<global::Assets.Core.Models.Location.LocationSpawnScenario>(GetNode("location_spawn_scenarios", true));
            SubscriptionsDescription = new global::Assets.Core.Game.Dialogs.Subscriptions.SubscriptionsDescription(GetNode("subscriptions", true));
            SubscriptionsViewDescription = new global::Assets.Core.Game.Dialogs.Subscriptions.SubscriptionsViewsDescription(GetNode("subscriptions_views", true));
            ExternalOfferPaymentDescriptions = CreateOfferPaymentDescriptions();
            GroundSettings = CreateDescriptions<global::Assets.Core.Models.Location.GroundSettingsDescription>(GetNode("ground_settings", true));
            TraceDescriptions = CreateTraceDescriptions();
            SurfaceDescriptions = CreateSurfaceDescriptions();
            HitProxyDescriptions = CreateTypedDescriptions<global::Assets.Core.Models.ElementalDamageRules.HitProxy.IHitProxyDescription>(GetNode("hit_proxy", true));
            EquipSets = new global::Assets.Core.Models.Equip.EquipSetsDescription(GetNode("equip_sets", true));
            ResourceBindings = new global::Assets.Core.Models.Resources.ResourceBindings.ResourceBindingsDescription(GetNode("resource_bindings", true));
            CoopTournaments = new global::Client.Models.Coop.Tournaments.CoopTournamentsDescription(GetNode("tournaments", true));
            CoopSettings = new global::Client.Models.Coop.CoopSettingsDescription(GetNode("coop_settings", true));
            LoadLocalizationPatch();
            List<ProducerDescription> questGraphs = new List<ProducerDescription>();
            Producers = _repositories.ContainsKey("producers") ? CreateProducerDescriptions(GetNode("producers", true), questGraphs) : new Descriptions<IProducerDescription>();
            QuestCatalog = new global::Assets.Core.Models.QuestsNew.QuestCatalog(Quests, questGraphs, PreferQuestGraphsCheat.Load());
            IndependentEvents = _repositories.ContainsKey("independent_events") ? GetNode("independent_events", true) : null;
            DestroyRepositories();
        }
        // PORTED_RVA: 0x4b3a4e0
        private void LoadLocalizationPatch()
        {
            IDictionary<string, object> node = GetNode("localization_patches", true);
            LocalizationPatches = new List<string[]>();
            foreach (object item in node.GetObjectList("patch"))
            {
                IList<object> list = (IList<object>)item;
                string[] arr = new string[list.Count];
                for (int i = 0; i < list.Count; i++)
                {
                    arr[i] = list[i].ToString();
                }
                LocalizationPatches.Add(arr);
            }
        }
        // PORTED_RVA: 0x4b3b240
        public void UpdatePlayerNode(global::Assets.Core.Manager.IGameManagerContext context, global::System.Collections.Generic.IDictionary<string, object> repositories)
        {
            _context = context;
            _repositories = repositories;
            PlayerNode = RawNodeDetacher.DetachRawNode(GetNode("player", true));
            DestroyRepositories();
        }
        // PORTED_RVA: 0x4b3b2dc
        public global::Assets.Core.Models.Dialogs.DialogDescription GetDialogDescription(string dialogId)
        {
            if (!Dialogs.TryGetValue(dialogId, out global::Assets.Core.Models.Dialogs.DialogDescription desc))
            {
                return new global::Assets.Core.Models.Dialogs.DialogDescription(dialogId, global::Assets.Core.Any.Consts.EmptyNode);
            }
            return desc;
        }
        // PORTED_RVA: 0x4b3b3bc
        public global::Assets.Core.Game.Features.InfoView.InfoDialogDescription GetInfoDialogDescription(string infoDialogId)
        {
            if (string.IsNullOrEmpty(infoDialogId))
            {
                return null;
            }
            return InfoDialogs.TryGetValue(infoDialogId, out global::Assets.Core.Game.Features.InfoView.InfoDialogDescription desc) ? desc : null;
        }
        // PORTED_RVA: 0x4b3b188
        private void DestroyRepositories()
        {
            _repositories.Clear();
            _repositories = null;
        }
        // PORTED_RVA: 0x4b392b8
        private static global::Assets.Core.Models.Description.Descriptions<global::Client.Models.Users.EventModel.IAvailabilityProviderDescription> CreateExternalAvailabilityProviders(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            Descriptions<global::Client.Models.Users.EventModel.IAvailabilityProviderDescription> descriptions = new Descriptions<global::Client.Models.Users.EventModel.IAvailabilityProviderDescription>();
            foreach (string key in descrNode.Keys)
            {
                IDictionary<string, object> node = descrNode.GetNode(key);
                string type = node.GetString("type", "");
                descriptions.Add(key, FactoryManager.Factory.Build<global::Client.Models.Users.EventModel.IAvailabilityProviderDescription>(type, key, node));
            }
            return descriptions;
        }
        // PORTED_RVA: 0x4b39784
        private static global::System.ValueTuple<global::System.Collections.Generic.IDictionary<string, global::System.Collections.Generic.HashSet<string>>, global::Assets.Core.Models.Description.Descriptions<global::Client.Models.Users.EventModel.EventModelRuleDescription>> CreateEventModelRules(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            Dictionary<string, HashSet<string>> groups = new Dictionary<string, HashSet<string>>();
            Descriptions<global::Client.Models.Users.EventModel.EventModelRuleDescription> rules = new Descriptions<global::Client.Models.Users.EventModel.EventModelRuleDescription>();
            foreach (string groupKey in descrNode.Keys)
            {
                IDictionary<string, object> groupNode = descrNode.GetNode(groupKey);
                HashSet<string> ruleIds = new HashSet<string>();
                groups.Add(groupKey, ruleIds);
                foreach (string ruleKey in groupNode.Keys)
                {
                    IDictionary<string, object> ruleNode = groupNode.GetNode(ruleKey);
                    ruleIds.Add(ruleKey);
                    rules.Add(ruleKey, FactoryManager.Factory.SimpleBuild<global::Client.Models.Users.EventModel.EventModelRuleDescription>(ruleKey, ruleNode));
                }
            }
            return (groups, rules);
        }
        // PORTED_RVA: 0x680bf6c
        private global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Description.Descriptions<T>> CreateDescriptionsTypedDescriptions<T>(global::System.Collections.Generic.IDictionary<string, object> descrNode) where T : global::Assets.Core.Models.Description.IDescription
        {
            Descriptions<Descriptions<T>> descriptions = new Descriptions<Descriptions<T>>();
            foreach (string key in descrNode.Keys)
            {
                descriptions.Add(key, CreateTypedDescriptions<T>(descrNode.GetNode(key)));
            }
            return descriptions;
        }
        // PORTED_RVA: 0x4b3876c
        private global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Models.Location.FurniturePoolDescription> CreateFurniturePools(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            Descriptions<FurniturePoolDescription> descriptions = new Descriptions<FurniturePoolDescription>(descrNode.Count);
            foreach (string key in descrNode.Keys)
            {
                descriptions.Add(key, new FurniturePoolDescription(key, descrNode.GetNode(key)));
            }
            return descriptions;
        }
        // PORTED_RVA: 0x680b634
        private global::Assets.Core.Models.Description.Descriptions<T> CreateDescriptions<T>(global::System.Collections.Generic.IDictionary<string, object> descrNode, global::System.Func<string, global::System.Collections.Generic.IDictionary<string, object>, T> builder)
        {
            Descriptions<T> descriptions = new Descriptions<T>(descrNode.Count);
            foreach (string key in descrNode.Keys)
            {
                descriptions.Add(key, builder(key, descrNode.GetNode(key)));
            }
            return descriptions;
        }
        // PORTED_RVA: 0x680ab94
        private global::Assets.Core.Models.Description.Descriptions<T> CreateDescriptions<T>(global::System.Collections.Generic.IDictionary<string, object> descrNode) where T : global::Assets.Core.Models.Description.IDescription
        {
            Descriptions<T> descriptions = new Descriptions<T>();
            foreach (string key in descrNode.Keys)
            {
                IDictionary<string, object> node = descrNode.GetNode(key);
                descriptions.Add(key, FactoryManager.Factory.SimpleBuild<T>(key, node));
            }
            return descriptions;
        }
        // PORTED_RVA: 0x4b3aab4
        private global::Assets.Core.Models.Description.Descriptions<global::LocalPackages.Producer.Common.Descriptions.IProducerDescription> CreateProducerDescriptions(global::System.Collections.Generic.IDictionary<string, object> descrNode, global::System.Collections.Generic.List<global::LocalPackages.Producer.Common.Descriptions.ProducerDescription> questGraphs)
        {
            Descriptions<IProducerDescription> descriptions = new Descriptions<IProducerDescription>();
            foreach (string key in descrNode.Keys)
            {
                try
                {
                    IProducerDescription description = FactoryManager.Factory.SimpleBuild<IProducerDescription>(key, descrNode.GetNode(key));
                    descriptions.Add(key, description);
                    if (description is ProducerDescription producerDescription && producerDescription.Kind == ProducerGraphKind.Quest)
                    {
                        questGraphs.Add(producerDescription);
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogError("[Producer] '" + key + "' не зарегистрирован: его описание не собралось: " + ex.Message);
                }
            }
            return descriptions;
        }
        // PORTED_RVA: 0x680c6b4
        private global::Assets.Core.Models.Description.Descriptions<T> CreateInjectedDescriptions<T>(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            Descriptions<T> descriptions = new Descriptions<T>();
            foreach (string key in descrNode.Keys)
            {
                IDictionary<string, object> node = descrNode.GetNode(key);
                descriptions.Add(key, FactoryManager.Factory.SimpleBuild<T>(key, node));
            }
            return descriptions;
        }
        // PORTED_RVA: 0x680d154
        private global::System.Collections.Generic.IDictionary<string, T> CreateLazyDescriptions<T>(global::System.Collections.Generic.IDictionary<string, object> descrNode, global::System.Func<string, global::System.Collections.Generic.IDictionary<string, object>, T> materializer)
        {
            return new LazyMaterializedDictionary<T>(descrNode, materializer);
        }
        // PORTED_RVA: 0x4b3b44c
        public global::System.Collections.Generic.Dictionary<string, int> GetMaterializedCountsSnapshot()
        {
            lock (_materializedCountsLock)
            {
                return new Dictionary<string, int>(_materializedCounts);
            }
        }
        // PORTED_RVA: 0x4b3b568
        private void CountMaterialization(string category)
        {
            lock (_materializedCountsLock)
            {
                _materializedCounts.TryGetValue(category, out int count);
                _materializedCounts[category] = count + 1;
            }
        }
        // PORTED_RVA: 0x4b3b6ac
        private void ResetMaterializedCounts()
        {
            lock (_materializedCountsLock)
            {
                _materializedCounts.Clear();
            }
        }
        // PORTED_RVA: 0x680d228
        private global::Assets.Core.Models.Description.Descriptions<T> CreateTypedDescriptions<T>(global::System.Collections.Generic.IDictionary<string, object> descrNode) where T : global::Assets.Core.Models.Description.IDescription
        {
            Descriptions<T> descriptions = new Descriptions<T>();
            foreach (string key in descrNode.Keys)
            {
                IDictionary<string, object> node = descrNode.GetNode(key);
                string type = node.GetString("type", "");
                descriptions.Add(key, FactoryManager.Factory.Build<T>(type, key, node));
            }
            return descriptions;
        }
        // PORTED_RVA: 0x680dd70
        private global::Assets.Core.Models.Description.Descriptions<U> CreateTypedDescriptions<T, U>(global::System.Collections.Generic.IDictionary<string, object> descrNode) where T : global::Assets.Core.Models.Description.IDescription, U
        {
            Descriptions<U> descriptions = new Descriptions<U>();
            foreach (string key in descrNode.Keys)
            {
                IDictionary<string, object> node = descrNode.GetNode(key);
                string type = node.GetString("type", "");
                descriptions.Add(key, FactoryManager.Factory.Build<T>(type, key, node));
            }
            return descriptions;
        }
        // PORTED_RVA: 0x4b3a09c
        private global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Shop.Views.Payment.OfferPaymentDescription> CreateOfferPaymentDescriptions()
        {
            return GetNode("offer_payments", true).Aggregate(
                new Descriptions<global::Assets.Core.Game.Shop.Views.Payment.OfferPaymentDescription>(),
                (Descriptions<global::Assets.Core.Game.Shop.Views.Payment.OfferPaymentDescription> result, KeyValuePair<string, object> kvp) =>
                {
                    global::Assets.Core.Game.Shop.Views.Payment.OfferPaymentDescription description = new global::Assets.Core.Game.Shop.Views.Payment.OfferPaymentDescription(kvp.Key, (IDictionary<string, object>)kvp.Value);
                    result.Add(kvp.Key, description);
                    return result;
                });
        }
        // PORTED_RVA: 0x4b3a208
        private global::System.Collections.Generic.IDictionary<int, global::Assets.Core.Models.Avatar.TraceDescription> CreateTraceDescriptions()
        {
            return GetNode("traces", true).Aggregate(
                new Dictionary<int, global::Assets.Core.Models.Avatar.TraceDescription>(),
                (Dictionary<int, global::Assets.Core.Models.Avatar.TraceDescription> result, KeyValuePair<string, object> kvp) =>
                {
                    global::Assets.Core.Models.Avatar.TraceDescription description = new global::Assets.Core.Models.Avatar.TraceDescription(kvp.Key, (IDictionary<string, object>)kvp.Value);
                    result.Add(description.IntId, description);
                    return result;
                });
        }
        // PORTED_RVA: 0x4b3a374
        private global::System.Collections.Generic.IDictionary<string, global::Assets.Core.Models.Transport.SurfaceDescription> CreateSurfaceDescriptions()
        {
            return GetNode("surfaces", true).Aggregate(
                new Dictionary<string, global::Assets.Core.Models.Transport.SurfaceDescription>(),
                (Dictionary<string, global::Assets.Core.Models.Transport.SurfaceDescription> result, KeyValuePair<string, object> kvp) =>
                {
                    global::Assets.Core.Models.Transport.SurfaceDescription description = new global::Assets.Core.Models.Transport.SurfaceDescription(kvp.Key, (IDictionary<string, object>)kvp.Value);
                    result.Add(description.Id, description);
                    return result;
                });
        }
        // PORTED_RVA: 0x4b384ac
        private global::System.Collections.Generic.IDictionary<string, object> GetNode(string key, bool delete = false)
        {
            object raw = _repositories[key];
            if (raw is ILazyRepositoryNode lazyNode)
            {
                raw = lazyNode.Materialize();
            }
            if (raw is Func<IDictionary<string, object>> loader)
            {
                raw = loader();
            }
            IDictionary<string, object> result = (IDictionary<string, object>)raw;
            if (delete)
            {
                _repositories.Remove(key);
            }
            else
            {
                _repositories[key] = raw;
            }
            return result;
        }
        // PORTED_RVA: 0x4b38bc4
        private global::System.Collections.Generic.IDictionary<string, global::System.Collections.Generic.HashSet<string>> BuildExternalAvatars(string key, bool delete = false)
        {
            IDictionary<string, object> node = GetNode(key, delete);
            Dictionary<string, HashSet<string>> result = new Dictionary<string, HashSet<string>>(node.Count);
            foreach (KeyValuePair<string, object> kvp in node)
            {
                HashSet<string> set = new HashSet<string>();
                result[kvp.Key] = set;
                foreach (object item in (IEnumerable)kvp.Value)
                {
                    set.Add(item.ToString());
                }
            }
            return result;
        }
        // PORTED_RVA: 0x4b3b7a4
        public global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack GetInventoryStack(string stackId, int stackAmount = 1)
        {
            if (!_inventoryStackPool.TryGetValue(stackId, out IInventoryStack stack))
            {
                InventoryStackDescription description = InventoryStacks[stackId];
                stack = FactoryManager.Factory.Build<IInventoryStack>(description.Type, stackId, description, EmptyRaw.Default);
                _inventoryStackPool.Add(stackId, stack);
            }
            stack.SetAmount(stackAmount);
            return stack;
        }
        // PORTED_RVA: 0x4b3ba9c
        public global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack BuildInventoryStack(string stackId, global::System.Collections.Generic.IDictionary<string, object> initNode)
        {
            InventoryStackDescription description = InventoryStacks[stackId];
            return FactoryManager.Factory.Build<IInventoryStack>(description.Type, stackId, description, initNode);
        }
        // PORTED_RVA: 0x4b3bc40
        public void UpdateSyncReferences(global::Framework.Legacy.Core.References.IReferences syncReferences)
        {
            SyncReferences = syncReferences;
        }
        // PORTED_RVA: 0x4b3bc50
        public void WarmUp()
        {
            foreach (IWarmUpDescription description in _warmUpDescriptions)
            {
                description.WarmUp(this);
            }
        }
    }
}
