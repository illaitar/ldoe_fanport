// PORTED_CLASS: Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightTipModelView
namespace Assets.Core.Game.Battle.Gui.UIHighlightTips
{
    public class UIHighlightTipModelView
    {
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Manager.ModelViews.SecondsRateModelView _tickModel;
        private global::System.Action _restartTutorial;

        // PORTED_RVA: 0x4c88954
        // PORTED_RVA: 0x4c88a04
        public event global::System.Action<global::Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightTipModel> EventShowTutorial;

        // PORTED_RVA: 0x4c88ab4
        // PORTED_RVA: 0x4c88abc
        public global::Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightTipModel LastStartedUIHighlightTipModel { get; private set; } = new global::Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightTipModel();

        // PORTED_RVA: 0x4c88ac4
        public UIHighlightTipModelView(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.ModelViews.GameManagerModelView modelView)
        {
            _manager = manager;
            _tickModel = modelView.SecondsRate;
        }

        // PORTED_RVA: 0x4c88b64
        public void Init()
        {
            _tickModel.OnTick += Update;
        }

        // PORTED_RVA: 0x4c88bf4
        private void Update()
        {
            if (!LastStartedUIHighlightTipModel.TipDescription.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                ClearCurrentTip();
                _restartTutorial?.Invoke();
            }
        }

        // PORTED_RVA: 0x4c88d88
        public bool HighlightTip(global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IUIHighlightTipDescription tutorialTipDescription)
        {
            return TryToStartNewTutorial(tutorialTipDescription);
        }

        // PORTED_RVA: 0x4c88f5c
        public void HideCurrentHighlight()
        {
            ClearCurrentTip();
        }

        // PORTED_RVA: 0x4c88d8c
        // PORTED_RVA: 0x4c890f4
        private bool TryToStartNewTutorial(global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IUIHighlightTipDescription tutorialTipDescription)
        {
            bool ok = CheckTutorial(tutorialTipDescription);
            if (!ok)
            {
                return false;
            }

            LastStartedUIHighlightTipModel.Complete();
            LastStartedUIHighlightTipModel = tutorialTipDescription.BuildModel(_manager.EntityContext);
            _restartTutorial = () =>
            {
                _restartTutorial = null;
                TryToStartNewTutorial(tutorialTipDescription);
            };
            CallShowTutorial(LastStartedUIHighlightTipModel);
            return true;
        }

        // PORTED_RVA: 0x4c88f68
        private bool CheckTutorial(global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IUIHighlightTipDescription tutorialTipDescription)
        {
            return tutorialTipDescription.Check(_manager.Player, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x4c88d18
        private void ClearCurrentTip()
        {
            LastStartedUIHighlightTipModel.Complete();
            LastStartedUIHighlightTipModel = new global::Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightTipModel();
        }

        // PORTED_RVA: 0x4c89048
        private void CallShowTutorial(global::Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightTipModel uiHighlightTipModel)
        {
            EventShowTutorial?.Invoke(uiHighlightTipModel);
        }

        // PORTED_RVA: 0x4c89064
        public void Dispose()
        {
            _tickModel.OnTick -= Update;
        }
    }
}
