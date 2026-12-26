// PORTED_CLASS: Assets.Core.Game.Battle.Gui.TaskTip.ShowTutorialScenarioTipView
namespace Assets.Core.Game.Battle.Gui.TaskTip
{
    public class ShowTutorialScenarioTipView : TaskTipView<ShowTutorialScenarioTipDescription>
    {
        // PORTED_RVA: 0x4c9855c
        public ShowTutorialScenarioTipView(ShowTutorialScenarioTipDescription description, BattleController battleController)
            : base(description, battleController)
        {
        }

        // PORTED_RVA: 0x4c985bc
        protected override void OnShow()
        {
            Context.TutorialScenarioModelView.SetScenario(Description.Tutorial);
        }

        // PORTED_RVA: 0x4c985ec
        protected override void OnHide()
        {
        }

        // PORTED_RVA: 0x4c985f0
        protected override void OnDispose()
        {
        }
    }
}
