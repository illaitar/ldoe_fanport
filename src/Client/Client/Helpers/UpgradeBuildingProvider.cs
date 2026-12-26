// PORTED_CLASS: Client.Helpers.UpgradeBuildingProvider
namespace Client.Helpers
{
    public sealed class UpgradeBuildingProvider
    {
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Extensions.IDebugLogger _logger;
        private readonly global::Client.Models.Builder.Building.UpgradeResolvers.IBuildingUpgraderDescription _upgrader;
        private readonly global::Assets.Core.Models.Builder.Building.IBuilding _building;
        private readonly global::Assets.Core.Models.Builder.IBuilderModel _builderModel;
        private readonly bool _initialized;

        // PORTED_RVA: 0x4ebb494
        public UpgradeBuildingProvider(string source, global::Assets.Core.Manager.GameManager manager, string locationId, string buildingId)
        {
            _manager = manager;
            global::System.ValueTuple<bool, global::Client.Models.Builder.Building.UpgradeResolvers.IBuildingUpgraderDescription> upgraderInfo = global::Client.Helpers.UpgradeBuildingHelper.GetBuildingUpgrader(manager, locationId, buildingId);
            if (upgraderInfo.Item1)
            {
                global::System.ValueTuple<bool, global::Assets.Core.Models.Builder.IBuilderModel, global::Assets.Core.Models.Builder.Building.IBuilding> builderInfo = global::Client.Helpers.UpgradeBuildingHelper.GetBuilderModelAndBuilding(manager, locationId, buildingId);
                _upgrader = upgraderInfo.Item2;
                _building = builderInfo.Item3;
                _builderModel = builderInfo.Item2;
            }

            _initialized = upgraderInfo.Item1;
        }

        // PORTED_RVA: 0x4ebb550
        public UpgradeBuildingProvider(string source, global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Builder.Building.IBuilding building, global::Assets.Core.Models.Builder.IBuilderModel builderModel)
        {
            _manager = manager;
            bool found = _manager.References.BuildingUpgraders.TryGetValue(building.Description.UpgraderId, out global::Client.Models.Builder.Building.UpgradeResolvers.IBuildingUpgraderDescription upgrader);
            if (found)
            {
                _upgrader = upgrader;
                _building = building;
                _builderModel = builderModel;
            }

            _initialized = found;
        }

        // PORTED_RVA: 0x4ebb734
        public void ShowUpgradeDialog()
        {
            if (!_initialized)
            {
                return;
            }

            global::Assets.Core.Models.Arguments.Arguments arguments = GetArguments(_building, _building.Context);
            global::System.ValueTuple<global::Client.Game.Dialogs.UpgradeNotifyDescription, bool, bool> info = GetUpgradeNotifyDescription(_manager, _upgrader, _building, _builderModel, arguments);
            global::Assets.Core.Models.DomainSpecificLanguage.Price.IPrice price = _upgrader.GetUpgradePrice(_building.Id);
            arguments.Release();
            global::Assets.Core.Game.Dialogs.ActionStacksPayDialogController dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<global::Assets.Core.Game.Dialogs.ActionStacksPayDialogController>("action_stacks_pay");
            dialog.Setup(_manager.Player.Character, price, info.Item1, info.Item2, info.Item3);
            dialog.AddOnConfirm(OnConfirmUpgradeClick);
            dialog.Show();

            static global::System.ValueTuple<global::Client.Game.Dialogs.UpgradeNotifyDescription, bool, bool> GetUpgradeNotifyDescription(
                global::Assets.Core.Manager.GameManager manager,
                global::Client.Models.Builder.Building.UpgradeResolvers.IBuildingUpgraderDescription upgrader,
                global::Assets.Core.Models.Builder.Building.IBuilding building,
                global::Assets.Core.Models.Builder.IBuilderModel builderModel,
                global::Assets.Core.Models.Arguments.IArguments args)
            {
                global::System.ValueTuple<global::Assets.Core.Models.Builder.ECheckBuilding, bool, bool> availability = CheckUpgradesAvailable(manager, upgrader, building, builderModel, args);
                global::Assets.Core.Models.Content.ContentView contentView = manager.References.ContentViews[upgrader.GetContentViewId(manager.Player)];
                string buttonLabel = availability.Item3 ? "ui_buy_button" : string.Empty;
                global::Client.Game.Dialogs.UpgradeNotifyDescription description = new global::Client.Game.Dialogs.UpgradeNotifyDescription(contentView, availability.Item1, buttonLabel);
                bool requirementCheck = availability.Item1 == global::Assets.Core.Models.Builder.ECheckBuilding.OK || availability.Item2;
                bool ignorePrice = availability.Item1 != global::Assets.Core.Models.Builder.ECheckBuilding.OK && availability.Item2;
                return new global::System.ValueTuple<global::Client.Game.Dialogs.UpgradeNotifyDescription, bool, bool>(description, requirementCheck, ignorePrice);
            }
        }

        // PORTED_RVA: 0x4ebbd18
        private async void OnConfirmUpgradeClick(bool result)
        {
            if (!result)
            {
                return;
            }

            global::Assets.Core.Models.Arguments.Arguments arguments = GetArguments(_building, _building.Context);
            global::System.ValueTuple<global::Assets.Core.Models.Builder.ECheckBuilding, bool, bool> availability = CheckUpgradesAvailable(_manager, _upgrader, _building, _builderModel, arguments);
            arguments.Release();
            if (availability.Item1 != global::Assets.Core.Models.Builder.ECheckBuilding.OK)
            {
                if (availability.Item2)
                {
                    ShowShopPackPrice(_upgrader);
                }

                return;
            }

            await UpgradeByStacks(_upgrader);
        }

        // PORTED_RVA: 0x4ebbdd0
        private static global::System.ValueTuple<global::Assets.Core.Models.Builder.ECheckBuilding, bool, bool> CheckUpgradesAvailable(global::Assets.Core.Manager.GameManager manager, global::Client.Models.Builder.Building.UpgradeResolvers.IBuildingUpgraderDescription upgrader, global::Assets.Core.Models.Builder.Building.IBuilding building, global::Assets.Core.Models.Builder.IBuilderModel builderModel, global::Assets.Core.Models.Arguments.IArguments arguments)
        {
            global::Assets.Core.Models.Builder.ECheckBuilding availability = upgrader.CheckUpgradeAvailability(building, manager.Player, builderModel, arguments, true);
            global::System.ValueTuple<bool, bool> packAvailability;
            if (availability == global::Assets.Core.Models.Builder.ECheckBuilding.ERROR_PRICE)
            {
                packAvailability = GetErrorPriceResult();
            }
            else
            {
                bool hasPack = availability != global::Assets.Core.Models.Builder.ECheckBuilding.OK
                    && global::Client.Helpers.OfferHelper.ThereIsAvailableShopPack(manager, upgrader.UpgradeShopPackId);
                packAvailability = new global::System.ValueTuple<bool, bool>(false, hasPack);
            }

            return new global::System.ValueTuple<global::Assets.Core.Models.Builder.ECheckBuilding, bool, bool>(availability, packAvailability.Item1, packAvailability.Item2);

            global::System.ValueTuple<bool, bool> GetErrorPriceResult()
            {
                bool hasPack = global::Client.Helpers.OfferHelper.ThereIsAvailableShopPack(manager, upgrader.UpgradeShopPackId);
                return new global::System.ValueTuple<bool, bool>(hasPack, hasPack);
            }
        }

        // PORTED_RVA: 0x4ebc0fc
        private async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Models.Unit.Unit> UpgradeByStacks(global::Client.Models.Builder.Building.UpgradeResolvers.IBuildingUpgraderDescription upgrader)
        {
            global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Assets.Core.Models.Builder.Building.IBuilding> result = await upgrader.Upgrade(_building, _builderModel, _manager.Player, false);
            if (result.IsLeft)
            {
                global::Assets.Core.Game.Dialogs.OverlayDialogs.WarningMessageDialog.ServerErrorNotifier.NotifyIfServerError(result, _manager);
            }

            return global::Models.Unit.Unit.unit;
        }

        // PORTED_RVA: 0x4ebc1e4
        private void ShowShopPackPrice(global::Client.Models.Builder.Building.UpgradeResolvers.IBuildingUpgraderDescription upgrader)
        {
            global::Assets.Core.Game.Shop.ShopDialogController shopDialog = _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.GetDialog<global::Assets.Core.Game.Shop.ShopDialogController>("shop");
            shopDialog.OpenShopPackDialog(upgrader.UpgradeShopPackId, "", "", _building.UId, null);
        }

        // PORTED_RVA: 0x4ebba34
        private static global::Assets.Core.Models.Arguments.Arguments GetArguments(global::Assets.Core.Models.Entity.IEntity building, global::Assets.Core.Models.Entity.EntityContext context)
        {
            global::Assets.Core.Models.Arguments.Arguments arguments = global::Assets.Core.Models.Arguments.Arguments.GetFromPool();
            arguments.AddEntity("building", building);
            arguments.AddEntity("location", context.Location);
            arguments.AddEntity("player", context.Player);
            return arguments;
        }
    }
}
