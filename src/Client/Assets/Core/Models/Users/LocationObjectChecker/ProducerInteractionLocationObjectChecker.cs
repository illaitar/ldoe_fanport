// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.ProducerInteractionLocationObjectChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class ProducerInteractionLocationObjectChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6063ad4
        public ProducerInteractionLocationObjectChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6063ad8
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            Player player = context.Player;
            if (owner is CharacterModel characterModel && owner != target && player.Character != characterModel)
            {
                return false;
            }
            ProducerInteractionOverrides interactionOverrides = player.Context.ProducerManager?.InteractionOverrides;
            if (interactionOverrides == null)
            {
                return false;
            }
            return interactionOverrides.TryGet(target, out _);
        }
    }
}
