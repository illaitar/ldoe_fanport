// PORTED_CLASS: Assets.Core.Game.Battle.Gui.TaskTip.TraceTaskTipView
namespace Assets.Core.Game.Battle.Gui.TaskTip
{
    public class TraceTaskTipView : TaskTipView<TraceTaskTipDescription>
    {
        private readonly BattleController _battleController;

        // PORTED_RVA: 0x4c99eb0
        public TraceTaskTipView(TraceTaskTipDescription description, BattleController battleController)
            : base(description, battleController)
        {
            _battleController = battleController;
        }

        // PORTED_RVA: 0x4c99f20
        protected override void OnShow()
        {
        }

        // PORTED_RVA: 0x4c99f24
        protected override void OnHide()
        {
        }

        // PORTED_RVA: 0x4c99f28
        protected override void OnDispose()
        {
        }
    }
}
