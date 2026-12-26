// PORTED_CLASS: Assets.Core.Models.EntitiesFinders.LootObjectsFinder
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.EntitiesFinders
{
    public class LootObjectsFinder : EntitiesFinder
    {
        private readonly string _lootObjectId;

        // PORTED_RVA: 0x5dddf98
        public LootObjectsFinder(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _lootObjectId = descrNode.GetString("loot_object_id", string.Empty);
        }

        // PORTED_RVA: 0x5dde024
        public override IEnumerable<IEntity> GetEntities(IEntity entity, IArguments arguments = null)
        {
            if (arguments != null && arguments.GetObject("location") is LocationModel location)
            {
                foreach (LootObjectModel lootObject in location.LootObjects)
                {
                    if (lootObject.Id == _lootObjectId)
                    {
                        yield return lootObject;
                    }
                }
            }
        }
    }
}
