// PORTED_CLASS: Assets.Core.Game.Battle.Cats.CatAnimationsDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;
using Assets.Core.Models.Description;

namespace Assets.Core.Game.Battle.Cats
{
    public class CatAnimationsDescription : Description
    {
        // PORTED_RVA: 0x4be7adc
        public int IdleMode { get; }

        // PORTED_RVA: 0x4be7ae4
        public List<string> AllowedTriggers { get; }

        // PORTED_RVA: 0x4be7aec
        public CatAnimationsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IdleMode = descrNode.GetInt("idle_mode", 0);
            AllowedTriggers = descrNode.GetStringList("allowed_triggers");
        }
    }
}
