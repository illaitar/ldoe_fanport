// PORTED_CLASS: Assets.Core.Game.Battle.Gui.UIHighlightTips.SpawnPrefabHighlightTipsSystem
namespace Assets.Core.Game.Battle.Gui.UIHighlightTips
{
    public class SpawnPrefabHighlightTipsSystem : global::Assets.Core.Game.Battle.Gui.UIHighlightTips.HighlightTipsSystem<global::Assets.Core.Game.Battle.Gui.UIHighlightTips.StructureHighlightTipModel>
    {
        private readonly global::Assets.Core.Manager.GameManager _manager;

        // PORTED_RVA: 0x4c86c80
        public SpawnPrefabHighlightTipsSystem(global::Assets.Core.Manager.GameManager manager)
            : base("spawn_prefab_highlight", 1f, 2)
        {
            _manager = manager;
            _manager.ModelView.SpawnPrefabHighlightTipModelView.PrefabSpawned += PrefabSpawned;
            global::Assets.Core.Game.Battle.Gui.UIHighlightTips.SpawnPrefabHighlightTipModel model = _manager.ModelView.SpawnPrefabHighlightTipModelView.SpawnPrefabHighlightTipModel;
            if (model != null && !model.IsComplete)
            {
                PrefabSpawned(model);
            }
        }

        // PORTED_RVA: 0x4c86db4
        private void PrefabSpawned(global::Assets.Core.Game.Battle.Gui.UIHighlightTips.SpawnPrefabHighlightTipModel structureHighlightTipModel)
        {
            global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IHighlightTipView view = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IHighlightTipView>(
                structureHighlightTipModel.Description.Type,
                structureHighlightTipModel.Description,
                _manager.EntityContext);
            ShowTip(structureHighlightTipModel, view);
        }

        // PORTED_RVA: 0x4c86f40
        protected override void OnDispose()
        {
            _manager.ModelView.SpawnPrefabHighlightTipModelView.PrefabSpawned -= PrefabSpawned;
            _manager.ModelView.SpawnPrefabHighlightTipModelView.HideCurrentHighlight();
        }
    }
}
