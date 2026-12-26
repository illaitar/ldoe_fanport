// PORTED_CLASS: Assets.Core.Models.Characters.Levels.Views.CharacterLevelView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Characters.Levels.Views
{
    public class CharacterLevelView
    {
        // PORTED_RVA: 0x5e5be70
        // PORTED_RVA: 0x5e5be78
        public int Health { get; private set; }

        // PORTED_RVA: 0x5e5be80
        // PORTED_RVA: 0x5e5be88
        public int Attack { get; private set; }

        // PORTED_RVA: 0x5e5be90
        // PORTED_RVA: 0x5e5be98
        public int Speed { get; private set; }

        // PORTED_RVA: 0x5e5bea0
        // PORTED_RVA: 0x5e5bea8
        public string Id { get; private set; }

        // PORTED_RVA: 0x5e5beb0
        public CharacterLevelView(string id, IDictionary<string, object> descrNode)
        {
            Id = id;
            Health = descrNode.GetInt("health", 0);
            Attack = descrNode.GetInt("attack", 0);
            Speed = descrNode.GetInt("speed", 0);
        }
    }
}
