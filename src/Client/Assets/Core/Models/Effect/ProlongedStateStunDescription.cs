// PORTED_CLASS: Assets.Core.Models.Effect.ProlongedStateStunDescription
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Effect
{
    public sealed class ProlongedStateStunDescription
    {
        // PORTED_RVA: 0x5df0a00
        public float Duration { get; }

        // PORTED_RVA: 0x5df0a08
        public string RandomId { get; }

        // PORTED_RVA: 0x5df0a10
        public float MinDelay { get; }

        // PORTED_RVA: 0x5df0a18
        public float MaxDelay { get; }

        // PORTED_RVA: 0x5df08dc
        public ProlongedStateStunDescription(IDictionary<string, object> descrNode)
        {
            Duration = descrNode.GetFloat("duration", 0f);
            RandomId = descrNode.GetString("random_id", "");
            MinDelay = descrNode.GetFloat("min_delay", 0f);
            MaxDelay = descrNode.GetFloat("max_delay", 0f);
        }

        // PORTED_RVA: 0x5df0a20
        public float CalculateRandomDelay(IEntity entity)
        {
            if (string.IsNullOrEmpty(RandomId))
            {
                return Random.Range(MinDelay, MaxDelay);
            }
            return entity.Context.Player.RandomModels[RandomId].FromRange(MinDelay, MaxDelay);
        }
    }
}
