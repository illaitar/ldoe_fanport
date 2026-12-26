// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter.LocationLootObjectsInventoriesGetter
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Users;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter
{
    public class LocationLootObjectsInventoriesGetter : TypedDescription, IInventoriesGetter, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly string _location;

        // PORTED_RVA: 0x4746f58
        public LocationLootObjectsInventoriesGetter(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _location = descrNode.GetString("location", "");
        }

        // PORTED_RVA: 0x4746ffc
        // PORTED_RVA: 0x47470e8
        public IEnumerable<CommonInventoriesContext> GetInventories(IEntity entity)
        {
            if (!entity.Context.GlobalMap.TryGetLocation(_location, out LocationModel location))
            {
                yield break;
            }
            foreach (LootObjectModel lootObject in location.LootObjects)
            {
                yield return CommonInventoriesContext.BuildLootObjectInventoriesContext(entity.Context, lootObject.Inventories, lootObject);
            }
        }
    }
}
