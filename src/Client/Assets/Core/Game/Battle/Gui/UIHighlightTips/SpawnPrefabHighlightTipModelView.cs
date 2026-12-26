// PORTED_CLASS: Assets.Core.Game.Battle.Gui.UIHighlightTips.SpawnPrefabHighlightTipModelView
namespace Assets.Core.Game.Battle.Gui.UIHighlightTips
{
    public class SpawnPrefabHighlightTipModelView
    {
        // PORTED_RVA: 0x4c869e4
        // PORTED_RVA: 0x4c86a94
        public event global::System.Action<global::Assets.Core.Game.Battle.Gui.UIHighlightTips.SpawnPrefabHighlightTipModel> PrefabSpawned;

        // PORTED_RVA: 0x4c86b44
        // PORTED_RVA: 0x4c86b4c
        public global::Assets.Core.Game.Battle.Gui.UIHighlightTips.SpawnPrefabHighlightTipModel SpawnPrefabHighlightTipModel { get; private set; }

        // PORTED_RVA: 0x4c86b54
        public void HighlightTip(global::Assets.Core.Game.Battle.BehaviourNodeSpawnPrefabActionDescription description)
        {
            ClearCurrentTip();
            SpawnPrefabHighlightTipModel = new global::Assets.Core.Game.Battle.Gui.UIHighlightTips.SpawnPrefabHighlightTipModel(description);
            CallShowCurrentHighlight();
        }

        // PORTED_RVA: 0x4c86c5c
        public void HideCurrentHighlight()
        {
            ClearCurrentTip();
        }

        // PORTED_RVA: 0x4c86c3c
        private void CallShowCurrentHighlight()
        {
            PrefabSpawned?.Invoke(SpawnPrefabHighlightTipModel);
        }

        // PORTED_RVA: 0x4c86c20
        private void ClearCurrentTip()
        {
            if (SpawnPrefabHighlightTipModel != null)
            {
                SpawnPrefabHighlightTipModel.Complete();
            }

            SpawnPrefabHighlightTipModel = null;
        }

        // PORTED_RVA: 0x4c86c78
        public SpawnPrefabHighlightTipModelView()
        {
        }
    }
}
