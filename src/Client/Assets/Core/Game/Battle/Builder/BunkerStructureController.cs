// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BunkerStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class BunkerStructureController : global::Assets.Core.Game.Battle.Builder.CollectionStructureController
    {
        // PORTED_RVA: 0x4c1ebc4
        protected override void OnAttach()
        {
            base.OnAttach();
            UpdateDoor();
        }

        // PORTED_RVA: 0x4c1ebe0
        private void UpdateDoor()
        {
            CollectionContainer.CollectionObjects[0].SetActive(!BuildingCollection.IsCompleted);
            CollectionContainer.CollectionObjects[1].SetActive(BuildingCollection.IsCompleted);
        }

        // PORTED_RVA: 0x4c1ed70
        public override void UpdateView()
        {
        }

        // PORTED_RVA: 0x4c1ed74
        public override bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = null)
        {
            return BuildingCollection != null && !BuildingCollection.IsCompleted;
        }

        // PORTED_RVA: 0x4c1ee28
        public override void CompleteFx(bool isCompleted, global::System.Collections.Generic.List<string> completedItem)
        {
            UpdateDoor();
            Manager.SoundManager.PlaySound("sounds_other_bunker_unlock");
        }

        // PORTED_RVA: 0x4c1ee8c
        public BunkerStructureController()
        {
        }
    }
}
