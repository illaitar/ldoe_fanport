// PORTED_CLASS: Assets.Core.Manager.CrashlyticsManager
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Shop.Controllers;
using Assets.Core.Game.Shop.Controllers.InboxItems.DataProvider;
using Assets.Core.Game.Shop.Views.Packs;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.Recipe;
using Assets.Core.Models.Users.LocationObject;
using Assets.ThirdParty.NativeUtils;
using Firebase;
using UnityEngine;

namespace Assets.Core.Manager
{
    public static class CrashlyticsManager
    {
        private static bool _exceptionInvoked;
        private static bool _warmedUp;
        private static string _userUid;
        private static bool _inited;
        private static FirebaseApp _firebaseApp;

        // PORTED_RVA: 0x5790c5c
        private static readonly ICrashlyticsLogger _logger = BuildLogger();

        // PORTED_RVA: 0x578df14
        public static bool IsFirebaseInitialized => _firebaseApp != null;

        // PORTED_RVA: 0x578df74
        private static ICrashlyticsLogger BuildLogger()
        {
            if (AndroidNativeUtils.IsGooglePlayServicesAvailable)
            {
                return new RealCrashlytics();
            }

            return new EmptyCrashlytics();
        }

        // PORTED_RVA: 0x578dffc
        private static void Log(string message)
        {
            if (_inited)
            {
                _logger.Log(message);
            }
        }

        // PORTED_RVA: 0x578e0f4
        // PORTED_RVA: 0x5790cb0
        // PORTED_RVA: 0x579113c
        public static async Task WarmUp()
        {
            if (_warmedUp)
            {
                return;
            }

            Task<DependencyStatus> task = FirebaseApp.CheckAndFixDependenciesAsync();
            await task;
            DependencyStatus status = task.Result;
            _inited = status == DependencyStatus.Available;
            if (status == DependencyStatus.Available)
            {
                _firebaseApp = FirebaseApp.DefaultInstance;
            }

            _warmedUp = true;
            if (_inited)
            {
                Log("[system]crashlytics_warm_up");
            }
        }

        // PORTED_RVA: 0x578e1b8
        public static void SetKey(string key, string value)
        {
            if (_inited)
            {
                _logger.SetCustomKey(key, value);
            }
        }

        // PORTED_RVA: 0x578e2c8
        private static void SetUserActionLog(string actionParams)
        {
            Log("[user_action]" + actionParams);
        }

        // PORTED_RVA: 0x578e350
        public static void SetUserUid(string uid)
        {
            if (_inited)
            {
                Log("[system]set_uid(" + uid + ")");
                if (!string.IsNullOrEmpty(uid))
                {
                    _userUid = uid;
                    _logger.SetUserId(uid);
                }
            }
        }

        // PORTED_RVA: 0x578e4d0
        public static void LogFirstException(SystemException exc)
        {
            if (!_exceptionInvoked && _inited)
            {
                _exceptionInvoked = true;
                ApplicationExceptionInvokedLog();
                _logger.LogException(exc);
            }
        }

        // PORTED_RVA: 0x578e68c
        public static void LogException(SystemException exc)
        {
            if (_inited)
            {
                ApplicationExceptionInvokedLog();
                _logger.LogException(exc);
            }
        }

        // PORTED_RVA: 0x578e78c
        public static void SetSystemLog(string commandName)
        {
            Log("[system]" + commandName);
        }

        // PORTED_RVA: 0x578e814
        public static void SetMessageReceivedLog(string condition)
        {
            Log("[system]" + condition);
        }

        // PORTED_RVA: 0x578e89c
        public static void SetCoreActionLog(string action)
        {
            Log("[core_action]" + action);
        }

        // PORTED_RVA: 0x578e5fc
        private static void ApplicationExceptionInvokedLog()
        {
            Log("[exception] uid:'" + _userUid + "'");
        }

        // PORTED_RVA: 0x578e924
        public static void TryCompleteBuildingLog(StructureView structureView, BuilderCellCoords selectCoords)
        {
            string message;
            if (structureView.StructureType == StructureType.Wall)
            {
                message = string.Format("complete_building(building:wall, x:{0}, y:{1})", selectCoords.X, selectCoords.Z);
            }
            else if (structureView.StructureType == StructureType.Foundation)
            {
                message = string.Format("complete_building(building:foundation, x:{0}, y:{1})", selectCoords.X, selectCoords.Z);
            }
            else
            {
                message = string.Format("complete_building(building:{0}, x:{1}, y:{2}", structureView.Id, selectCoords.X, selectCoords.Z);
            }

            SetUserActionLog(message);
        }

        // PORTED_RVA: 0x578eab0
        public static void CompleteFurnitureTranslateLog(StructureView structureView, BuilderCellCoords selectCoords)
        {
            SetUserActionLog(string.Format("complete_furniture_translate(building:{0}, x:{1}, y:{2})", structureView.Id, selectCoords.X, selectCoords.Z));
        }

        // PORTED_RVA: 0x578eb90
        public static void TryDestroyBuildingLog(StructureView structureView, BuilderCellCoords selectCoords)
        {
            string format;
            if (structureView.StructureType == StructureType.Wall)
            {
                format = "try_destroy_building(building:wall, x:{0}, y:{1})";
            }
            else if (structureView.StructureType == StructureType.Foundation)
            {
                format = "try_destroy_building(building:foundation, x:{0}, y:{1})";
            }
            else
            {
                return;
            }

            SetUserActionLog(string.Format(format, selectCoords.X, selectCoords.Z));
        }

        // PORTED_RVA: 0x578ecb8
        public static void CancelBuilding()
        {
            SetUserActionLog("builder_cancel_building");
        }

        // PORTED_RVA: 0x578ed1c
        public static void CancelMoving()
        {
            SetUserActionLog("builder_cancel_moving");
        }

        // PORTED_RVA: 0x578ed80
        public static void TryPickUpFurniture(StructureView structureView, BuilderCellCoords selectCoords)
        {
            SetUserActionLog(string.Format("try_pickup_furniture(building:{0}, x:{1}, y:{2})", structureView.Id, selectCoords.X, selectCoords.Z));
        }

        // PORTED_RVA: 0x578ee60
        public static void TryUpgradeBuildingLog(StructureView structureView, BuilderCellCoords selectCoords)
        {
            string format;
            if (structureView.StructureType == StructureType.Wall)
            {
                format = "try_upgrade_building(building:wall, x:{0}, y:{1})";
            }
            else if (structureView.StructureType == StructureType.Foundation)
            {
                format = "try_upgrade_building(building:foundation, x:{0}, y:{1})";
            }
            else
            {
                return;
            }

            SetUserActionLog(string.Format(format, selectCoords.X, selectCoords.Z));
        }

        // PORTED_RVA: 0x578ef88
        public static void CloseButtonClickLog(string dialogId, string overlayDialogId)
        {
            SetUserActionLog("inventory_close_button_click(current_dialog:" + dialogId + ", current_overlay_dialog:" + overlayDialogId + ")");
        }

        // PORTED_RVA: 0x578f100
        public static void CloseDialogLog(string dialogId)
        {
            SetUserActionLog("close_dialog(dialog_id:" + dialogId + ")");
        }

        // PORTED_RVA: 0x578f1a0
        public static void TryToCraftLog(RecipeDescription recipe)
        {
            SetUserActionLog("try_to_craft_recipe(recipe:" + recipe.Id + ")");
        }

        // PORTED_RVA: 0x578f240
        public static void TryToLearnLog(RecipeDescription recipe)
        {
            SetUserActionLog("try_to_learn_recipe(recipe:" + recipe.Id + ")");
        }

        // PORTED_RVA: 0x578f2e0
        public static void InventoryItemDropLog(InventoryCellController slotFrom, InventoryCellController slotTo)
        {
            SetUserActionLog(
                "inventory_drop_item(item:" +
                slotFrom.CellModel.Stack.Id +
                ", from:" +
                slotFrom.Inventories.InventoryParts[slotFrom.InventoryIndex].Id +
                ", to:" +
                slotTo.Inventories.InventoryParts[slotTo.InventoryIndex].Id +
                ")");
        }

        // PORTED_RVA: 0x578f7b8
        public static void BattleScreenUseButtonLog(ILocationActionResolver resolver, ILocationObject target)
        {
            string targetId = target != null ? target.LocationObjectId : "null";
            string targetUid = target != null ? target.UId : "null";
            SetUserActionLog("battle_screen_use_button(resolver:" + resolver.Id + ", target:" + targetId + ", uid:" + targetUid + ")");
        }

        // PORTED_RVA: 0x578faf4
        public static void BattleScreenUseButtonLog(string buttonId)
        {
            SetUserActionLog("battle_screen_use_button(" + buttonId + ")");
        }

        // PORTED_RVA: 0x578fb94
        public static void InventoryUseButtonLog(InventoryCellController cellController)
        {
            if (cellController != null && !cellController.CellModel.IsEmpty())
            {
                IInventoryCell cellModel = cellController.CellModel;
                IInventoryStack stack = cellController.CellModel.Stack;
                SetUserActionLog(
                    "inventory_use_button(inventory:" +
                    cellController.Inventories.InventoryParts[cellModel.InventoryIndex].Description.Id +
                    ", stack:" +
                    stack.Id +
                    ")");
                return;
            }

            SetUserActionLog("inventory_use_button(empty)");
        }

        // PORTED_RVA: 0x579007c
        public static void ShopCategorySelected(ShopCategoryControllerBase shopCategory)
        {
            string categoryId = shopCategory != null ? shopCategory.Description.Id : "null";
            SetUserActionLog("shop_category_selected(category:" + categoryId + ")");
        }

        // PORTED_RVA: 0x5790140
        public static void ShopItemBuy(ShopPackViewDescription shopPackViewDescription)
        {
            string itemId = shopPackViewDescription != null ? shopPackViewDescription.Id : "null";
            SetUserActionLog("shop_item_buy(item:" + itemId + ")");
        }

        // PORTED_RVA: 0x5790208
        public static void TryToTakeItemLog(IInboxItemControllerDataProvider itemDataProvider)
        {
            string itemId = itemDataProvider != null ? itemDataProvider.ItemId : "null";
            SetUserActionLog("inbox_item_take(item:" + itemId + ")");
        }

        // PORTED_RVA: 0x5790338
        public static void ClaimBattlePassReward(int level)
        {
            SetUserActionLog(string.Format("claim_battle_pass_reward(level:{0})", level));
        }

        // PORTED_RVA: 0x57903e0
        public static void GetPerk(PlayerPerk perk)
        {
            SetUserActionLog(string.Format("perk_get(perk:{0}, current_grade:{1})", perk.Description.Id, perk.CurrentGradeIndex));
        }

        // PORTED_RVA: 0x57904a4
        public static void UsePerk(string currentPerkId)
        {
            SetUserActionLog("use_perk(perk:" + currentPerkId + ")");
        }

        // PORTED_RVA: 0x5790544
        public static void SpendGold(string action)
        {
            SetUserActionLog("spend_gold(action:" + action + ")");
        }

        // PORTED_RVA: 0x57905e4
        public static void ShowAds(string placementId)
        {
            SetUserActionLog("show_ads(placement:" + placementId + ")");
        }

        // PORTED_RVA: 0x5790684
        public static void GlobalMapMovement(string from, string to, string moveType)
        {
            SetUserActionLog("global_map_move(from:" + from + ", to:" + to + ", move_type:" + moveType + ")");
        }

        // PORTED_RVA: 0x5790854
        public static void GlobalMapEventsLog(List<KeyValuePair<string, string>> eventsList)
        {
            HashSet<string> eventsSet = new HashSet<string>();
            foreach (KeyValuePair<string, string> pair in eventsList)
            {
                eventsSet.Add(pair.Key);
            }

            string joined = "[" + string.Join(",", eventsSet) + "]";
            SetUserActionLog("global_map_events(events:" + joined + ")");
        }

        // PORTED_RVA: 0x5790adc
        public static void LogWeaponGenerationControllerMessage(string message)
        {
            Log("[weapon_generation_controller] " + message);
        }

        // PORTED_RVA: 0x5790b64
        public static void LogPayments(string message)
        {
            Log("[payments] " + message);
        }

        // PORTED_RVA: 0x578da84
        public static void LogCustom(string message)
        {
            Log(message);
        }

        // PORTED_RVA: 0x5790bec
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _exceptionInvoked = false;
            _warmedUp = false;
            _userUid = null;
            _inited = false;
        }
    }
}
