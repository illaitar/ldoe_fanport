// PORTED_CLASS: Assets.Core.Game.Battle.Builder.ChristmasTreeChestController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class ChristmasTreeChestController : global::Assets.Core.Game.Battle.Builder.BuilderChestController
    {
        private global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement _renewRequirement;
        private global::Assets.Core.Game.Battle.Builder.ChristmasTreeStructureContainer _container;

        // PORTED_RVA: 0x4c237b4
        public override string ControllerTag => "chest_christmas_tree";

        // PORTED_RVA: 0x4c237f4
        protected override void OnInit()
        {
            base.OnInit();
            _container = (global::Assets.Core.Game.Battle.Builder.ChristmasTreeStructureContainer)Container;
            _renewRequirement = Manager.References.Requirements["chest_christmas_tree"].Requirement;
        }

        // PORTED_RVA: 0x4c23990
        protected override void OnAttach()
        {
            base.OnAttach();
            Chest.Inventories.InventoryChanged += OnInventoriesChanged;
            StartCoroutine(UpdateStateCoroutine());
        }

        // PORTED_RVA: 0x4c23b24
        private global::System.Collections.IEnumerator UpdateStateCoroutine()
        {
            while (true)
            {
                if (_renewRequirement.Check(Manager.Player, null))
                {
                    UpdateState(true);
                }

                yield return new global::UnityEngine.WaitForSeconds(1f);
            }
        }

        // PORTED_RVA: 0x4c23bb8
        protected override void UpdateChestIcon()
        {
        }

        // PORTED_RVA: 0x4c23bbc
        private void OnInventoriesChanged(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            UpdateState(!Chest.Inventories.IsEmpty());
        }

        // PORTED_RVA: 0x4c23ce8
        private void UpdateState(bool isUpdated)
        {
            _container.GiftsGo.SetActive(isUpdated);
        }

        // PORTED_RVA: 0x4c23d10
        public override void Dispose()
        {
            StopAllCoroutines();
            if (Chest != null)
            {
                Chest.Inventories.InventoryChanged -= OnInventoriesChanged;
            }

            base.Dispose();
        }

        // PORTED_RVA: 0x4c23e98
        public ChristmasTreeChestController()
        {
        }
    }
}
