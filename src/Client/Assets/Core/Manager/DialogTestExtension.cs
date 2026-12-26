// PORTED_CLASS: Assets.Core.Manager.DialogTestExtension
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Battle;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Trader;
using Assets.Core.Models.Transport;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Manager
{
    public static class DialogTestExtension
    {
        // PORTED_RVA: 0x579c240
        // PORTED_RVA: 0x579e640
        // PORTED_RVA: 0x579ea68
        public static async IAwaiter<bool> ShowDialogAsync(DialogParams dialogParams, bool ignorePreinitializedDialogs = false)
        {
            PrepareTestParamsFor(dialogParams);
            return await GameManager.Instance.ModelView.DialogsModel.ShowDialogAsync(dialogParams);
        }

        // PORTED_RVA: 0x579c318
        private static void PrepareTestParamsFor(DialogParams? dialogParams)
        {
            if (!dialogParams.HasValue)
            {
                return;
            }

            if (dialogParams.Value.Param == null)
            {
                dialogParams = new DialogParams(dialogParams.Value.IdDialog, dialogParams.Value.Param);
            }

            switch (dialogParams.Value.IdDialog)
            {
                case "transport_repair":
                {
                    GameManager manager = GameManager.Instance;
                    if (!manager.PlayersManager.Self.Transport.Has("motorcycle"))
                    {
                        AddBike(manager.GameSceneManager.CurrentScene.SceneController as BattleController, manager);
                    }
                    break;
                }
                case "cooking":
                {
                    GameManager manager = GameManager.Instance;
                    Dictionary<string, object> initNode = new Dictionary<string, object>
                    {
                        ["input_inventories"] = GenerateWorkbenchInventory("workbench_input"),
                        ["output_inventories"] = GenerateWorkbenchInventory("workbench_output")
                    };

                    WorkbenchFurnitureBuildingDescription buildingDescription =
                        manager.Context.References.BuilderFurnitures["workbench_kitchen_stove"] as WorkbenchFurnitureBuildingDescription;
                    WorkbenchFurnitureBuilding building = new WorkbenchFurnitureBuilding(
                        "workbench_kitchen_stove",
                        manager.Context.EntityContext,
                        buildingDescription,
                        manager.Context.TsNow,
                        initNode);
                    building.SetUId("131");

                    KitchenWorkbenchDescription workbenchDescription =
                        GameManager.Instance.Context.References.Workbenches["workbench_kitchen_stove"] as KitchenWorkbenchDescription;
                    KitchenWorkbench workbench = new KitchenWorkbench(
                        "",
                        GameManager.Instance.Context.EntityContext,
                        workbenchDescription,
                        GameManager.Instance.Context.TsNow,
                        initNode);

                    dialogParams.Value.Param.Add("target_object", building);
                    dialogParams.Value.Param.Add("workbench", workbench);
                    dialogParams.Value.Param.Add("battle_context", ((BattleController)manager.GameSceneManager.CurrentScene.SceneController).BattleContext);
                    break;
                }
                case "janitor":
                {
                    ITraderDescription traderDescription = GameManager.Instance.Context.References.Traders["1"];
                    GameManager.Instance.PlayersManager.Self.PlayerTraderModels.SetTrader(
                        "janitor",
                        traderDescription,
                        GameManager.Instance.PlayersManager.Self);
                    dialogParams.Value.Param.Add("janitor_dialog_content_view", "janitor_dialog");
                    break;
                }
                case "weapon_stand":
                {
                    FuelWorkbenchDescription workbenchDescription =
                        GameManager.Instance.Context.References.Workbenches["workbench_weapon_stand"] as FuelWorkbenchDescription;
                    Dictionary<string, object> initNode = new Dictionary<string, object>
                    {
                        ["fuel"] = 0.0,
                        ["fuel_max"] = 86400.0,
                        ["input_inventories"] = GenerateWorkbenchInventory("weapon_stand"),
                        ["output_inventories"] = GenerateWorkbenchInventory("workbench_output")
                    };
                    Dictionary<string, object> fuelInventory = GenerateWorkbenchInventory("weapon_stand_batteries");
                    AddCellsDataToWorkbenchInventory(fuelInventory, "cells", new Dictionary<string, object>());
                    initNode["fuel_inventories"] = fuelInventory;

                    FuelWorkbench workbench = new FuelWorkbench(
                        "",
                        GameManager.Instance.Context.EntityContext,
                        workbenchDescription,
                        GameManager.Instance.Context.TsNow,
                        initNode);

                    dialogParams.Value.Param.Add("workbench", workbench);
                    dialogParams.Value.Param.Add("uid", "59");
                    dialogParams.Value.Param.Add("location", "home");
                    break;
                }
                case "repair_dialog":
                {
                    RepairWorkbenchDescription workbenchDescription =
                        GameManager.Instance.Context.References.Workbenches["repair_stand"] as RepairWorkbenchDescription;
                    Dictionary<string, object> initNode = new Dictionary<string, object>
                    {
                        ["input_inventories"] = GenerateWorkbenchInventory("repair_stand"),
                        ["output_inventories"] = GenerateWorkbenchInventory("repair_stand_output")
                    };

                    RepairWorkbench workbench = new RepairWorkbench(
                        "",
                        GameManager.Instance.Context.EntityContext,
                        workbenchDescription,
                        GameManager.Instance.Context.TsNow,
                        initNode);

                    dialogParams.Value.Param.Add("workbench", workbench);
                    dialogParams.Value.Param.Add("uid", "60");
                    dialogParams.Value.Param.Add("location", "home");
                    break;
                }
                case "trade":
                {
                    ITraderDescription traderDescription = GameManager.Instance.Context.References.Traders["0"];
                    GameManager.Instance.PlayersManager.Self.PlayerTraderModels.SetTrader(
                        "common",
                        traderDescription,
                        GameManager.Instance.PlayersManager.Self);
                    dialogParams.Value.Param.Add("trader_name", "common");
                    break;
                }
                case "trophy":
                {
                    FuelWorkbenchDescription workbenchDescription =
                        GameManager.Instance.Context.References.Workbenches["trophy"] as FuelWorkbenchDescription;
                    Dictionary<string, object> initNode = new Dictionary<string, object>
                    {
                        ["fuel"] = 0.0,
                        ["fuel_max"] = 86400.0,
                        ["input_inventories"] = GenerateWorkbenchInventory("trophy_stand"),
                        ["output_inventories"] = GenerateWorkbenchInventory("workbench_output")
                    };
                    Dictionary<string, object> fuelInventory = GenerateWorkbenchInventory("weapon_stand_batteries");
                    AddCellsDataToWorkbenchInventory(fuelInventory, "cells", new Dictionary<string, object>());
                    initNode["fuel_inventories"] = fuelInventory;

                    TotemWorkbench workbench = new TotemWorkbench(
                        "",
                        GameManager.Instance.Context.EntityContext,
                        workbenchDescription,
                        GameManager.Instance.Context.TsNow,
                        initNode);

                    dialogParams.Value.Param.Add("workbench", workbench);
                    dialogParams.Value.Param.Add("uid", "59");
                    dialogParams.Value.Param.Add("location", "home");
                    break;
                }
            }
        }

        // PORTED_RVA: 0x579d86c
        private static Dictionary<string, object> GenerateWorkbenchInventory(string id)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> entry = new Dictionary<string, object>();
            Dictionary<string, object> inventory = new Dictionary<string, object>();
            entry["id"] = id;
            entry["inventory"] = inventory;
            result["0"] = entry;
            return result;
        }

        // PORTED_RVA: 0x579d9a8
        private static void AddCellsDataToWorkbenchInventory(Dictionary<string, object> inventory, string key, object cell)
        {
            Dictionary<string, object> entry = (Dictionary<string, object>)inventory["0"];
            Dictionary<string, object> innerInventory = (Dictionary<string, object>)entry["inventory"];
            innerInventory[key] = cell;
        }

        // PORTED_RVA: 0x579daf4
        private static void AddBike(BattleController battleController, GameManager manager)
        {
            manager.PlayersManager.Self.Resources.Get<StaticResource>("motorcycle").SetAmount(1.0);
            TransportModel transport = manager.PlayersManager.Self.Transport.Get<TransportModel>("motorcycle");
            transport.FuelCached = (float)transport.Fuel.Maximum;
            transport.Health.SetAmount(100.0);
            if (transport.DragBoxInventories.FreeCellsCount() >= 1)
            {
                InventoryStackDescription stackDescription = manager.PlayersManager.Self.References.InventoryStacks["watch_tower_generator"];
                IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(
                    stackDescription.Type,
                    stackDescription.Id,
                    stackDescription,
                    new Dictionary<string, object>());
                transport.DragBoxInventories.Add(stack);
            }

            CreatePlayerTransport(battleController, manager, "motorcycle");
            SetCurrentPlayerTransport(manager.PlayersManager.Self.Transport, transport.Id);
        }

        // PORTED_RVA: 0x579dff8
        private static void CreatePlayerTransport(BattleController battleController, GameManager manager, string transportId)
        {
            Arguments arguments = new Arguments();
            arguments.AddEntity("player", manager.PlayersManager.Self);
            arguments.AddEntity("location", manager.LocationsManager.Current);
            TransportModel transport = manager.PlayersManager.Self.Transport.Get<TransportModel>(transportId);
            if (transport.TransportDescription.AvailableRequirement.Check(transport, arguments))
            {
                PlayerAndTransportPositionCalculator.Data positions = battleController.PositionsCalculator.CalculatePositions();
                if (positions.TransportData.TryGetValue(transportId, out PlayerAndTransportPositionCalculator.Data.TransportPositionData data))
                {
                    battleController.BattleTransportsController.CreatePlayerTransport(transport, data.Position, data.Rotation, false);
                }
            }
        }

        // PORTED_RVA: 0x579e210
        private static void SetCurrentPlayerTransport(TransportModels transportModels, string transportId)
        {
            foreach (TransportModel transport in transportModels.GetAllTransport())
            {
                if (transport.Resources.TryGetValue("motorcycle_ride", out IResource rideResource))
                {
                    rideResource.SetAmount(transport.Id == transportId ? 1.0 : 0.0);
                }
            }
        }
    }
}
