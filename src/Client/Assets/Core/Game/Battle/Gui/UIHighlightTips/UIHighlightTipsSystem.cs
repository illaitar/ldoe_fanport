// PORTED_CLASS: Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightTipsSystem
namespace Assets.Core.Game.Battle.Gui.UIHighlightTips
{
    public class UIHighlightTipsSystem : global::Assets.Core.Game.Battle.Gui.UIHighlightTips.HighlightTipsSystem<global::Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightTipModel>
    {
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightTipModelView _uiHighlightTipModelView;

        // PORTED_RVA: 0x4c8a748
        public UIHighlightTipsSystem(global::Assets.Core.Manager.GameManager gameManager)
            : base("tutorial", 4f, 4)
        {
            _manager = gameManager;
            _uiHighlightTipModelView = _manager.ModelView.UIHighlightTipModelView;
            _uiHighlightTipModelView.EventShowTutorial += ShowUIHighlightTip;
            global::Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightTipModel lastModel = _uiHighlightTipModelView.LastStartedUIHighlightTipModel;
            if (lastModel != null && !lastModel.IsComplete)
            {
                ShowUIHighlightTip(lastModel);
            }
        }

        // PORTED_RVA: 0x4c8a880
        private void ShowUIHighlightTip(global::Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightTipModel uiHighlightTipModel)
        {
            global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IHighlightTipView view = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IHighlightTipView>(
                uiHighlightTipModel.TipDescription.Type,
                uiHighlightTipModel.TipDescription,
                _manager.EntityContext);
            ShowTip(uiHighlightTipModel, view);
        }

        // PORTED_RVA: 0x4c8aa7c
        protected override void OnDispose()
        {
            _uiHighlightTipModelView.EventShowTutorial -= ShowUIHighlightTip;
            _uiHighlightTipModelView.HideCurrentHighlight();
        }
    }
}
