// PORTED_CLASS: Assets.Core.Manager.IAPManagers.Models.TransactionPayloadConverter
using Extensions;

namespace Assets.Core.Manager.IAPManagers.Models
{
    public static class TransactionPayloadConverter
    {
        // PORTED_RVA: 0x5863208
        public static void FillPayload(global::System.Collections.Generic.IDictionary<string, string> payload, global::Assets.Core.Models.Shop.Model.IShopPackModel shopPackModel = default, string buildingId = "", string destinationTagName = "", long destinationTagIndex = -1L)
        {
            if (shopPackModel != null)
            {
                payload["pack_id"] = shopPackModel.Id;
                AddPoolPackData(payload, shopPackModel);
            }

            payload["building_id"] = buildingId;
            if (!string.IsNullOrEmpty(destinationTagName))
            {
                payload["destination_tag_name"] = destinationTagName;
            }

            if (destinationTagIndex != -1L)
            {
                payload["destination_tag_index"] = destinationTagIndex.ToString();
            }
        }

        // PORTED_RVA: 0x5864544
        private static void AddPoolPackData(global::System.Collections.Generic.IDictionary<string, string> payload, global::Assets.Core.Models.Shop.Model.IShopPackModel shopPackModel)
        {
            if (shopPackModel is global::Assets.Core.Models.Shop.Model.PoolShopPackModel poolShopPackModel)
            {
                payload["pool_iteration"] = $"{poolShopPackModel.PresentedDialogIteration}";
            }
        }

        // PORTED_RVA: 0x58646ac
        public static global::Assets.Core.Models.Arguments.IArguments GetPayloadArguments(global::System.Collections.Generic.IDictionary<string, string> payload, string packId, global::Assets.Core.Models.Entity.IEntity entity)
        {
            global::Assets.Core.Models.Arguments.Arguments arguments = global::Assets.Core.Models.Arguments.Arguments.GetFromPool();
            if (payload.ContainsKey("pack_id"))
            {
                arguments.AddString("pack_id", payload.GetString("pack_id", ""));
            }

            arguments.AddString("building_id", payload.GetString("building_id", ""));
            AddPoolPackArguments(payload, arguments, packId, entity);
            AddRewardWithChoiceArguments(payload, arguments);
            return arguments;
        }

        // PORTED_RVA: 0x58649a0
        private static void AddRewardWithChoiceArguments(global::System.Collections.Generic.IDictionary<string, string> payload, global::Assets.Core.Models.Arguments.Arguments arguments)
        {
            foreach (global::System.Collections.Generic.KeyValuePair<string, string> pair in payload)
            {
                if (global::Models.Model.RewardWithChoice.RewardWithChoiceHelper.IsSelectedOptionKey(pair.Key))
                {
                    arguments.AddString(pair.Key, pair.Value);
                }
            }
        }

        // PORTED_RVA: 0x586485c
        private static void AddPoolPackArguments(global::System.Collections.Generic.IDictionary<string, string> payload, global::Assets.Core.Models.Arguments.Arguments arguments, string packId, global::Assets.Core.Models.Entity.IEntity entity)
        {
            if (payload.TryGetValue("pool_iteration", out string value) && int.TryParse(value, out int iteration))
            {
                arguments.AddLong("pool_iteration", iteration);
            }
            else if (!string.IsNullOrEmpty(packId))
            {
                TrySetArgumentForOldUsers(arguments, packId, entity);
            }
        }

        // PORTED_RVA: 0x5864c88
        private static void TrySetArgumentForOldUsers(global::Assets.Core.Models.Arguments.Arguments arguments, string packId, global::Assets.Core.Models.Entity.IEntity entity)
        {
            global::Assets.Core.Models.Shop.Model.IShopPackModel packModel = GetPackModel(packId, entity);
            arguments.AddString("pack_id", string.IsNullOrEmpty(packId) ? packModel.Id : packId);
            AddRewardIndexForPoolPack(arguments, packModel);
        }

        // PORTED_RVA: 0x5864d98
        private static global::Assets.Core.Models.Shop.Model.IShopPackModel GetPackModel(string packId, global::Assets.Core.Models.Entity.IEntity entity)
        {
            return entity.Context.Player.ShopModel.GetPackModel<global::Assets.Core.Models.Shop.Model.IShopPackModel>(packId);
        }

        // PORTED_RVA: 0x5864e70
        private static void AddRewardIndexForPoolPack(global::Assets.Core.Models.Arguments.Arguments arguments, global::Assets.Core.Models.Shop.Model.IShopPackModel shopPackModel)
        {
            if (shopPackModel is global::Assets.Core.Models.Shop.Model.PoolShopPackModel poolShopPackModel)
            {
                int indexForAward = poolShopPackModel.GetIndexForAward();
                arguments.AddLong("pool_iteration", indexForAward < 0 ? 0 : indexForAward);
            }
        }
    }
}
