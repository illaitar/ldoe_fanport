// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.TaskViewLogicsVisibilityMediator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.QuestsNew.View.Logics;

namespace Assets.Core.Models.QuestsNew.View
{
    public class TaskViewLogicsVisibilityMediator
    {
        private readonly Dictionary<string, IQuestTaskViewLogic> _questTaskViewLogics;
        private readonly TaskViewContainer _container;
        private readonly bool _hasTitle;
        private const string PauseReasonsViewLogicType = "pause_reasons";

        // PORTED_RVA: 0x5c71e80
        public TaskViewLogicsVisibilityMediator(Dictionary<string, IQuestTaskViewLogic> questTaskViewLogics, TaskViewContainer container, bool hasTitle)
        {
            _questTaskViewLogics = questTaskViewLogics;
            _container = container;
            _hasTitle = hasTitle;
        }

        // PORTED_RVA: 0x5c71ed8
        public void Init()
        {
            foreach (IQuestTaskViewLogic logic in _questTaskViewLogics.Values)
            {
                ChangeVisibility(logic.VisibilityState.Item1, logic.VisibilityState.Item2);
            }
            Attach();
        }

        // PORTED_RVA: 0x5c72704
        private void Attach()
        {
            foreach (IQuestTaskViewLogic logic in _questTaskViewLogics.Values)
            {
                logic.VisibilityChangeRequested += ChangeVisibility;
            }
        }

        // PORTED_RVA: 0x5c725e0
        private void ChangeVisibility(string logicViewType, bool isVisible)
        {
            if (logicViewType == PauseReasonsViewLogicType)
            {
                ChangeContentVisibility(logicViewType, isVisible);
                return;
            }
            _questTaskViewLogics[logicViewType].ChangeVisibility(isVisible);
        }

        // PORTED_RVA: 0x5c72918
        private void ChangeContentVisibility(string logicViewType, bool pauseReasonsVisible)
        {
            if (pauseReasonsVisible)
            {
                _container.HideLogicExceptPauseReason();
                _container.TriggerPauseReasonVisibility(true);
                return;
            }

            foreach (KeyValuePair<string, IQuestTaskViewLogic> pair in _questTaskViewLogics.Where(pair => !pair.Key.Equals(logicViewType)))
            {
                pair.Value.ChangeVisibility(true);
            }

            if (_hasTitle)
            {
                _container.TriggerTitleVisibility(true);
            }
        }

        // PORTED_RVA: 0x5c72554
        public void Dispose()
        {
            Detach();
        }

        // PORTED_RVA: 0x5c72d6c
        private void Detach()
        {
            foreach (IQuestTaskViewLogic logic in _questTaskViewLogics.Values)
            {
                logic.VisibilityChangeRequested -= ChangeVisibility;
            }
        }
    }
}
