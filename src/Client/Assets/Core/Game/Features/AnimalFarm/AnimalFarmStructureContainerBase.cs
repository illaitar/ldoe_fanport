// PORTED_CLASS: Assets.Core.Game.Features.AnimalFarm.AnimalFarmStructureContainerBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.Game.Features.AnimalFarm
{
    public class AnimalFarmStructureContainerBase : WorkbenchStructureContainer
    {
        [Space]
        public StateUnityEvent ViewState;

        [Space]
        public Transform SpawnTransform;

        public Animator FurnitureAnimator;
        public StateElementBase BlueprintStateElement;

        [Space]
        public string[] WorkingSfxIds;

        public float WorkingSfxPeriod = 3f;

        // PORTED_RVA: 0x4868bf8
        public Transform GetSpawnTransformOrDefault()
        {
            return SpawnTransform != null ? SpawnTransform : transform;
        }

        // PORTED_RVA: 0x486bd78
        public AnimalFarmStructureContainerBase()
        {
        }
    }
}
