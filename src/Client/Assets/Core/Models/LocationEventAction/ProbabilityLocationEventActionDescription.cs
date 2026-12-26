// PORTED_CLASS: Assets.Core.Models.LocationEventAction.ProbabilityLocationEventActionDescription
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Randoms;
using Extensions;

namespace Assets.Core.Models.LocationEventAction
{
    public class ProbabilityLocationEventActionDescription : WrappedLocationEventActionDescription
    {
        private readonly float _probability;
        private readonly string _random;

        // PORTED_RVA: 0x5cdede4
        public ProbabilityLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _probability = descrNode.GetFloat("probability", 0f);
            _random = descrNode.GetString("random", "probability_location_event_action");
        }

        // PORTED_RVA: 0x5cdeea8
        protected override void OnMake(IEntity player, IEntity location, IArguments arguments)
        {
            float num = player.Get<RandomModels>("randoms")[_random].FromRange(0f, 1f);
            if (num != 0f && num <= _probability)
            {
                Action.Make(player, location, arguments);
            }
        }
    }
}
