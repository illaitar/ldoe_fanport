// PORTED_CLASS: Assets.Core.Game.Battle.Gui.UIHighlightTips.SpawnPrefabHighlightTipModel
namespace Assets.Core.Game.Battle.Gui.UIHighlightTips
{
    public class SpawnPrefabHighlightTipModel : global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IHighlightTipModel
    {
        // PORTED_RVA: 0x4c86990
        // PORTED_RVA: 0x4c86998
        public bool IsComplete { get; private set; }

        // PORTED_RVA: 0x4c869a0
        public global::Assets.Core.Game.Battle.BehaviourNodeSpawnPrefabActionDescription Description { get; }

        // PORTED_RVA: 0x4c869a8
        public SpawnPrefabHighlightTipModel(global::Assets.Core.Game.Battle.BehaviourNodeSpawnPrefabActionDescription description)
        {
            Description = description;
        }

        // PORTED_RVA: 0x4c869d8
        public void Complete()
        {
            IsComplete = true;
        }
    }
}
