// PORTED_CLASS: Assets.Core.Models.Minigames.FishingMinigameDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Minigames
{
    public class FishingMinigameDescription : MinigameDescription
    {
        public IAmount FishBehaviourMedian { get; private set; }
        public IAmount FishBehaviourNoise { get; private set; }
        public IAmount FishSpeedDamping { get; private set; }
        public IAmount FishMoveBias { get; private set; }
        public IAmount FishDirectionSpeedModifier { get; private set; }
        public IAmount StartFishHealthPart { get; private set; }
        public IAmount EscapeProbabilityPerSecond { get; private set; }
        public IAmount EscapeMaxProbability { get; private set; }
        public IAmount EscapeDuration { get; private set; }
        public IAmount EscapeFishSpeed { get; private set; }

        // PORTED_RVA: 0x5ccc75c
        public FishingMinigameDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            FishBehaviourMedian = BuildTypedDescription<IAmount>(descrNode.GetValue("fish_behaviour_median", 1));
            FishBehaviourNoise = BuildTypedDescription<IAmount>(descrNode.GetValue("fish_behaviour_noise", 1));
            FishSpeedDamping = BuildTypedDescription<IAmount>(descrNode.GetValue("fish_speed_damping", 1));
            FishMoveBias = BuildTypedDescription<IAmount>(descrNode.GetValue("fish_move_bias", 0.015f));
            FishDirectionSpeedModifier = BuildTypedDescription<IAmount>(descrNode.GetValue("fish_direction_speed_modifier", 1));
            StartFishHealthPart = BuildTypedDescription<IAmount>(descrNode.GetValue("start_fish_health_part", 0.75f));
            EscapeProbabilityPerSecond = BuildTypedDescription<IAmount>(descrNode.GetValue("escape_probability_per_second", 0.002f));
            EscapeMaxProbability = BuildTypedDescription<IAmount>(descrNode.GetValue("escape_max_probability", 0.1f));
            EscapeDuration = BuildTypedDescription<IAmount>(descrNode.GetValue("escape_duration", 5f));
            EscapeFishSpeed = BuildTypedDescription<IAmount>(descrNode.GetValue("escape_speed", 10));
        }
    }
}
