// PORTED_CLASS: Assets.Core.Models.Builder.Building.CollectionFurnitureBuildingDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class CollectionFurnitureBuildingDescription : FurnitureBuildingDescription
    {
        private readonly string _collectionId;

        // PORTED_RVA: 0x5ee8e70
        public IReward CompleteCollectionReward { get; }

        // PORTED_RVA: 0x5ee8fa4
        public string CollectionId => _collectionId;

        // PORTED_RVA: 0x5ee8fac
        public string ReplaceFurnitureId { get; private set; }

        // PORTED_RVA: 0x5ee8e78
        public CollectionFurnitureBuildingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _collectionId = descrNode.GetString("collection", string.Empty);
            ReplaceFurnitureId = descrNode.GetString("replace_furniture_id", string.Empty);
            CompleteCollectionReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("complete_collection_reward"));
        }
    }
}
