// PORTED_CLASS: Assets.Core.Models.StackToResourceConverters.StackToExperienceResourceExchange
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.StackToResourceConverters
{
    public class StackToExperienceResourceExchange : StackToResourceExchange
    {
        private readonly bool _autoLevelUp;

        // PORTED_RVA: 0x5bc6500
        public StackToExperienceResourceExchange(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _autoLevelUp = descrNode.GetBool("auto_level_up", true);
        }

        // PORTED_RVA: 0x5bc6814
        public override double Make(IEntity entity, IInventoryCell cell)
        {
            IExperienceResource expResource = entity.Get<IResourceCollection>("resources").Get<IExperienceResource>(Resource);
            int currentLevelIndex = expResource.CurrentLevelIndex;
            double result = base.Make(entity, cell);
            int recountedLevelIndex = expResource.RecountedLevelIndex;
            if (_autoLevelUp && currentLevelIndex != recountedLevelIndex)
            {
                expResource.LevelUp(entity, recountedLevelIndex);
            }

            return result;
        }

        // PORTED_RVA: 0x5bc7324
        public override double Make(IEntity entity, IInventoryCell cell, int maxItems)
        {
            IExperienceResource expResource = entity.Get<IResourceCollection>("resources").Get<IExperienceResource>(Resource);
            int currentLevelIndex = expResource.CurrentLevelIndex;
            double result = base.Make(entity, cell, maxItems);
            int recountedLevelIndex = expResource.RecountedLevelIndex;
            if (_autoLevelUp && currentLevelIndex != recountedLevelIndex)
            {
                expResource.LevelUp(entity, recountedLevelIndex);
            }

            return result;
        }
    }
}
