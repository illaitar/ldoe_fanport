// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.Logics.TimerQuestTaskViewLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Utils;

namespace Assets.Core.Models.QuestsNew.View.Logics
{
    public class TimerQuestTaskViewLogic : QuestTaskViewLogicBase<TimerQuestTaskViewLogicDescription, ITimerQuestTaskViewLogicContainer>
    {
        private readonly IAmount _timerAmount;
        private readonly Arguments.Arguments _args;

        // PORTED_RVA: 0x5c766d8
        public TimerQuestTaskViewLogic(GameManager manager, ITask task, ITaskViewDescription taskDescription, TimerQuestTaskViewLogicDescription logicDescription, ITimerQuestTaskViewLogicContainer container)
            : base(manager, task, taskDescription, logicDescription, container)
        {
            _timerAmount = manager.References.Amounts[_logicDescription.TsAmountId].Amount;
            _args = new Arguments.Arguments();
            _args.AddEntity("player", _manager.Player);
            _args.AddEntity("location", _manager.EntityContext.Location);
            _args.Set<IEntity>("character", _manager.Player.Character);
        }

        // PORTED_RVA: 0x5c76928
        public override void OnInit()
        {
            RenderTimerValue();
            SetVisibilityState(Type, _task.State != TaskState.Paused);
        }

        // PORTED_RVA: 0x5c76b9c
        protected override void OnVisibilityChange(bool isVisible)
        {
            _container.TriggerPauseReasonVisibility(!isVisible);
            _container.TriggerTaskTimerVisibility(isVisible);
        }

        // PORTED_RVA: 0x5c76cbc
        protected override void OnUpdate()
        {
            RenderTimerValue();
        }

        // PORTED_RVA: 0x5c76a18
        private void RenderTimerValue()
        {
            double value = _timerAmount.Generate(_manager.Player, _args);
            _container.SetTimerText(TextHelper.ParsTime(value));
        }

        // PORTED_RVA: 0x5c76cc0
        protected override void OnDispose()
        {
        }
    }
}
