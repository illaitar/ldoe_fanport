// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuildingCollectionStructureContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class BuildingCollectionStructureContainer : global::Assets.Core.Game.Battle.Builder.CollectionStructureContainer
    {
        public global::UnityEngine.Animator AnimatorController;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Laboratory.CurrentStateTriggerPair> CurrentStateTriggerPair;

        // PORTED_RVA: 0x4c1de20
        public void UpdateCollectionView(bool isComplete)
        {
            AnimatorController.SetTrigger(GetTriggerForCurrentState(isComplete ? 1 : 0).TriggerName);
        }

        // PORTED_RVA: 0x4c1de50
        private global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Laboratory.CurrentStateTriggerPair GetTriggerForCurrentState(int currentStateIndex)
        {
            return CurrentStateTriggerPair.Find(x => x.StateIndex == currentStateIndex);
        }

        // PORTED_RVA: 0x4c1df30
        public BuildingCollectionStructureContainer()
        {
        }
    }
}
