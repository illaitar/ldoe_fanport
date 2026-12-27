// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.DogsAbilities.DogRarityColorsViewDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Pets.DogsAbilities
{
    public class DogRarityColorsViewDescription
    {
        // PORTED_RVA: 0x4ef7a28, 0x4ef7a34
        public Color Title { get; private set; }

        // PORTED_RVA: 0x4ef7a40, 0x4ef7a4c
        public Color Ring { get; private set; }

        // PORTED_RVA: 0x4ef7a58, 0x4ef7a64
        public Color Background { get; private set; }

        // PORTED_RVA: 0x4ef7a70, 0x4ef7a7c
        public Color Icon { get; private set; }

        // PORTED_RVA: 0x4ef6a00
        public DogRarityColorsViewDescription(IDictionary<string, object> descrNode)
        {
            Title = descrNode.GetColor32("title");
            Ring = descrNode.GetColor32("ring");
            Background = descrNode.GetColor32("background");
            Icon = descrNode.GetColor32("icon");
        }
    }
}
