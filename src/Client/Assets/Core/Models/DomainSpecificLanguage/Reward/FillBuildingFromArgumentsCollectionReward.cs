// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.FillBuildingFromArgumentsCollectionReward
using System.Collections.Generic;
using System.Diagnostics;
using Assets.Core.Exceptions;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.ShopInboxItem;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class FillBuildingFromArgumentsCollectionReward : Reward
    {
        private string _builderCollectionDescriptionId;
        private string _locationId;

        // PORTED_RVA: 0x46ee438
        public FillBuildingFromArgumentsCollectionReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _builderCollectionDescriptionId = descrNode.GetString("builder_collection_description_id", string.Empty);
            _locationId = descrNode.GetString("location_id", string.Empty);
        }

        // PORTED_RVA: 0x46ee518
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            string buildingId = arguments?.GetString("building_id", string.Empty) ?? string.Empty;
            if (string.IsNullOrEmpty(buildingId))
            {
                LogAndSendError("There isn't 'building_id' in arguments");
                CompensateAllResourcesToInbox(entity);
            }
            else if (entity.Context.GlobalMap.TryGetLocation(_locationId, out LocationModel location)
                && location.BuilderModel.Furnitures.TryGetBuilding(buildingId, out IBuilding building))
            {
                IBuildingCollection collection = ((ICollectionBuilding)building).Collection;
                collection.CompensateResourcesToInbox();
                collection.Fill(entity, arguments);
            }
            else
            {
                LogAndSendError($"There isn't building with uid: '{buildingId}' on location: '{_locationId}'");
                CompensateAllResourcesToInbox(entity);
            }
            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x46eeae4
        private void LogAndSendError(string message)
        {
            FirstCustomException exception = new FirstCustomException("[FillBuildingFromArgumentsCollectionReward]", message, new StackTrace().ToString());
            if (CrashlyticsManager.Enabled)
            {
                CrashlyticsManager.LogException(exception);
            }
        }

        // PORTED_RVA: 0x46eebd4
        private void CompensateAllResourcesToInbox(IEntity entity)
        {
            if (!entity.Context.References.BuilderCollections.TryGetValue(_builderCollectionDescriptionId, out IBuildingCollectionDescription description))
            {
                LogAndSendError($"There isn't building collection with id: '{_builderCollectionDescriptionId}'");
                return;
            }
            foreach (KeyValuePair<string, IntPrivate> item in description.Collections)
            {
                string key = item.Key;
                int count = item.Value.GetValue();
                if (!entity.Context.References.ShopInboxItemsDescription.Items.TryGetValue(key, out ShopInboxItemDescription itemDescription))
                {
                    LogAndSendError($"We are trying to compensate stack \"{key}\" but it isn't in inbox_items.json");
                    continue;
                }
                ShopInboxItemGroupDescription groupDescription = entity.Context.References.ShopInboxItemsDescription.Groups[itemDescription.GroupId];
                Dictionary<string, object> data = new Dictionary<string, object>();
                data.Add("count", count);
                data.Add("is_new", true);
                IShopInboxItem inboxItem = FactoryManager.Factory.Build<IShopInboxItem>(groupDescription.Type, data, groupDescription, itemDescription);
                entity.Context.Player.ShopInbox.Add(inboxItem, entity.Context.Player);
            }
        }
    }
}
