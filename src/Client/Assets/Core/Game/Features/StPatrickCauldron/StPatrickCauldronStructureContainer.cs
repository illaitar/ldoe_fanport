// PORTED_CLASS: Assets.Core.Game.Features.StPatrickCauldron.StPatrickCauldronStructureContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.Game.Features.StPatrickCauldron
{
    public class StPatrickCauldronStructureContainer : WorkbenchStructureContainer
    {
        [Space]
        public StateUnityEvent ViewState;
        [Header("Optional visuals (can be null)")]
        public GameObject DefaultVisual;
        public GameObject WorkingVisual;
        public GameObject LootVisual;
        [Header("Sounds")]
        public string StartSFX;
        public string MixingSFX;
        public string OpenDoorSFX;
        public string CloseDoorSFX;

        // PORTED_RVA: 0x485f1b4
        public StPatrickCauldronStructureContainer()
        {
        }
    }
}
