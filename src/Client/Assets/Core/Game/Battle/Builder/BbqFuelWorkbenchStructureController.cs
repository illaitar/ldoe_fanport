// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BbqFuelWorkbenchStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class BbqFuelWorkbenchStructureController : global::Assets.Core.Game.Battle.Builder.FuelWorkbenchStructureController
    {
        private global::Assets.Core.Game.Battle.Builder.BbqFuelWorkbenchStructureContainer _bbqWorkbenchStructureContainer;

        // PORTED_RVA: 0x4befb40
        protected override void OnInit()
        {
            _bbqWorkbenchStructureContainer = (global::Assets.Core.Game.Battle.Builder.BbqFuelWorkbenchStructureContainer)Container;
            base.OnInit();
        }

        // PORTED_RVA: 0x4befc04
        protected override void OnStartFx()
        {
            base.OnStartFx();
            SetAdditionalObjectVisibility(true);
        }

        // PORTED_RVA: 0x4befd6c
        protected override void WorkbenchOnStopped(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            base.WorkbenchOnStopped(workbench);
            SetAdditionalObjectVisibility(false);
        }

        // PORTED_RVA: 0x4befc24
        private void SetAdditionalObjectVisibility(bool isVisible)
        {
            foreach (global::UnityEngine.GameObject additionalObject in _bbqWorkbenchStructureContainer.AdditionalObjects)
            {
                additionalObject.SetActive(isVisible);
            }
        }

        // PORTED_RVA: 0x4befd8c
        protected override void PlaySound()
        {
            _sound = Manager.SoundManager.PlaySound(_bbqWorkbenchStructureContainer.Sound, Container.Transform, 0f);
        }

        // PORTED_RVA: 0x4befde4
        public BbqFuelWorkbenchStructureController()
        {
        }
    }
}
