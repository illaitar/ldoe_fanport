// PORTED_CLASS: Assets.Core.Game.Battle.Gui.UIHighlightTips.StructureHighlightTipsSystem
namespace Assets.Core.Game.Battle.Gui.UIHighlightTips
{
    public class StructureHighlightTipsSystem : global::Assets.Core.Game.Battle.Gui.UIHighlightTips.HighlightTipsSystem<global::Assets.Core.Game.Battle.Gui.UIHighlightTips.StructureHighlightTipModel>
    {
        private readonly global::Assets.Core.Manager.GameManager _manager;

        // PORTED_RVA: 0x4c87f9c
        public StructureHighlightTipsSystem(global::Assets.Core.Manager.GameManager manager)
            : base("structure_highlight", 1f, 2)
        {
            _manager = manager;
            _manager.ModelView.BuilderModeModelView.StructureHighlighted += HighlightStructure;
            global::Assets.Core.Game.Battle.Gui.UIHighlightTips.StructureHighlightTipModel model = _manager.ModelView.BuilderModeModelView.HighlightedStructureElementObject.Item1;
            if (model != null && !model.IsComplete)
            {
                HighlightStructure(model);
            }
        }

        // PORTED_RVA: 0x4c880d4
        private void HighlightStructure(global::Assets.Core.Game.Battle.Gui.UIHighlightTips.StructureHighlightTipModel structureHighlightTipModel)
        {
            global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IHighlightTipView view = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IHighlightTipView>(
                structureHighlightTipModel.Description.Type,
                structureHighlightTipModel.Description,
                _manager.EntityContext);
            ShowTip(structureHighlightTipModel, view);
        }

        // PORTED_RVA: 0x4c88260
        protected override void OnDispose()
        {
            _manager.ModelView.BuilderModeModelView.StructureHighlighted -= HighlightStructure;
        }
    }
}
