// PORTED_CLASS: Assets.Core.Manager.ModelViews.UseTargetButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Manager.ModelViews
{
    public class UseTargetButtonModelState : CharacterUseButtonModelStateBase
    {
        // PORTED_RVA: 0x5856a08
        public UseTargetButtonModelState(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5856a74
        protected override ILocationObject GetTarget(ILocationObject owner)
        {
            return ((CharacterModel)owner).UseTarget.Item;
        }

        // PORTED_RVA: 0x5856aec
        public override bool Check(BattleContext context, CharacterModel character)
        {
            ILocationObject target = GetTarget(character);
            if (target == null)
            {
                return false;
            }
            LocationObjectDescription locationObjectDescription = context.References.LocationObjectDescriptions[target.LocationObjectId];
            List<string> list = ProducerInteractionUse.UseSelectCheckers(context, target, locationObjectDescription);
            for (int i = 0; i < list.Count; i++)
            {
                if (context.References.LocationObjectCheckers[list[i]].Check(context, character, target, EmptyReasoner.Default))
                {
                    return true;
                }
            }
            return list.Count == 0;
        }
    }
}
