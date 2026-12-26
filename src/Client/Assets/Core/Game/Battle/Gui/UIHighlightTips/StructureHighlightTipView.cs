// PORTED_CLASS: Assets.Core.Game.Battle.Gui.UIHighlightTips.StructureHighlightTipView
namespace Assets.Core.Game.Battle.Gui.UIHighlightTips
{
    public class StructureHighlightTipView : global::Assets.Core.Game.Battle.Gui.UIHighlightTips.HighlightTipView<global::Assets.Core.Game.Battle.Gui.UIHighlightTips.StructureHighlightTipDescription>
    {
        private global::UnityEngine.GameObject _highlight;

        // PORTED_RVA: 0x4c878cc
        public StructureHighlightTipView(global::Assets.Core.Game.Battle.Gui.UIHighlightTips.StructureHighlightTipDescription highlightDescription, global::Assets.Core.Models.Entity.EntityContext context)
            : base(highlightDescription, context)
        {
        }

        // PORTED_RVA: 0x4c8792c
        // PORTED_RVA: 0x4c87a80
        protected override async void OnShow()
        {
            global::System.ValueTuple<global::Assets.Core.Game.Battle.Gui.UIHighlightTips.StructureHighlightTipModel, global::Assets.Core.Manager.StructureStorage.StructureElementObject> pair = _context.ModelView.BuilderModeModelView.HighlightedStructureElementObject;
            if (pair.Item1 == null)
            {
                return;
            }

            global::UnityEngine.GameObject prefab = await _context.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other).GetAsync<global::UnityEngine.GameObject>("prefab_StructureHighlight");
            _highlight = global::UnityEngine.Object.Instantiate(prefab, pair.Item2.transform);
            _highlight.GetComponent<global::Assets.Core.Game.Battle.Gui.UIHighlightTips.TutorialElementController>().SetViewType((int)HighlightDescription.HighlightType);
        }

        // PORTED_RVA: 0x4c879d4
        protected override void OnUpdate()
        {
        }

        // PORTED_RVA: 0x4c879d8
        private void InnerDispose()
        {
            if (_highlight == null)
            {
                return;
            }

            global::UnityEngine.Object.Destroy(_highlight);
            _highlight = null;
        }

        // PORTED_RVA: 0x4c87a78
        protected override void OnHide()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x4c87a7c
        protected override void OnDispose()
        {
            InnerDispose();
        }
    }
}
