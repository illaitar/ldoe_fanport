// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuildingCollectionStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class BuildingCollectionStructureController : global::Assets.Core.Game.Battle.Builder.CollectionStructureController
    {
        private global::Assets.Core.Game.Battle.Builder.BuildingCollectionStructureContainer _container;

        // PORTED_RVA: 0x4c1df58
        protected override void OnInit()
        {
            base.OnInit();
            _container = (global::Assets.Core.Game.Battle.Builder.BuildingCollectionStructureContainer)Container;
        }

        // PORTED_RVA: 0x4c1e01c
        protected override void OnCollectionIsCompleted()
        {
            Manager.SoundManager.PlaySound("sounds_other_hard_craft_complete");
            _container.UpdateCollectionView(BuildingCollection.IsCompleted);
        }

        // PORTED_RVA: 0x4c1e104
        public override void UpdateView()
        {
            base.UpdateView();
            _container.UpdateCollectionView(BuildingCollection.IsCompleted);
        }

        // PORTED_RVA: 0x4c1e1c8
        public BuildingCollectionStructureController()
        {
        }
    }
}
