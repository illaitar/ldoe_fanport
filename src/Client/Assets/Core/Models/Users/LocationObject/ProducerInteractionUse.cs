// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.ProducerInteractionUse
using System.Collections.Generic;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.Users.LocationObject
{
    public static class ProducerInteractionUse
    {
        // PORTED_RVA: 0x607eac8
        private static readonly List<string> OverrideUseResolverIds = new List<string>
        {
            "move_to_bounds_path",
            "producer_interaction"
        };

        private static readonly List<string> OverrideUseSelectCheckers = new List<string>
        {
            "producer_interaction"
        };

        // PORTED_RVA: 0x6078cdc
        public static List<string> UseResolverIds(BattleContext context, ILocationObject target, LocationObjectDescription description)
        {
            return TryGetOverride(context, target, out _)
                ? OverrideUseResolverIds
                : description.UseResolverIds;
        }

        // PORTED_RVA: 0x607b0d0
        public static List<string> UseSelectCheckers(BattleContext context, ILocationObject target, LocationObjectDescription description)
        {
            return TryGetOverride(context, target, out _)
                ? OverrideUseSelectCheckers
                : description.UseSelectCheckers;
        }

        // PORTED_RVA: 0x607ea10
        public static bool TryGetUseIcon(BattleContext context, ILocationObject target, out string useIcon)
        {
            useIcon = TryGetOverride(context, target, out ProducerInteractionOverrides.InteractionOverride interactionOverride)
                ? interactionOverride.UseIcon
                : null;
            return !string.IsNullOrEmpty(useIcon);
        }

        // PORTED_RVA: 0x607e9c4
        private static bool TryGetOverride(
            BattleContext context,
            ILocationObject target,
            out ProducerInteractionOverrides.InteractionOverride interactionOverride)
        {
            ProducerInteractionOverrides overrides = context?.Player?.Context?.ProducerManager?.InteractionOverrides;
            if (overrides == null)
            {
                interactionOverride = null;
                return false;
            }

            return overrides.TryGet(target, out interactionOverride);
        }
    }
}
