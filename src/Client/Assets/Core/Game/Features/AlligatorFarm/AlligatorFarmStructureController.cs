// PORTED_CLASS: Assets.Core.Game.Features.AlligatorFarm.AlligatorFarmStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Features.AnimalFarm;
using UnityEngine;

namespace Assets.Core.Game.Features.AlligatorFarm
{
    public sealed class AlligatorFarmStructureController : AnimalFarmStructureControllerBase<AnimalFarmWorkbench, AnimalFarmStructureContainerBase>
    {
        // PORTED_RVA: 0x4875b24
        private static readonly int DoorOpen = Animator.StringToHash("DoorOpen");

        // PORTED_RVA: 0x48758a8
        protected override bool TrySpawnReady(Transform spawnTransform)
        {
            return FarmWorkbench != null && FarmWorkbench.TrySpawnByRecipe(spawnTransform);
        }

        // PORTED_RVA: 0x48758fc
        protected override void OnSpawnSucceeded()
        {
            base.OnSpawnSucceeded();
            if (FarmContainer?.FurnitureAnimator != null)
            {
                FarmContainer.FurnitureAnimator.SetTrigger(DoorOpen);
            }
        }

        // PORTED_RVA: 0x48759f8
        public override void SetDraft(bool value)
        {
            base.SetDraft(value);
            HideBlueprintElements(value);
        }

        // PORTED_RVA: 0x4875a24
        private void HideBlueprintElements(bool value)
        {
            var stateElement = FarmContainer != null ? FarmContainer.BlueprintStateElement : null;
            if (stateElement != null)
            {
                stateElement.State = value ? 0 : 1;
            }
        }

        // PORTED_RVA: 0x4875adc
        public AlligatorFarmStructureController()
        {
        }
    }
}
