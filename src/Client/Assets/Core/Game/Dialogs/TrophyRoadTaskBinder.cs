// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadTaskBinder
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Models.QuestsNew;
using Client.UI.Common.QuestTaskView;
using I2.Loc;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadTaskBinder
    {
        private readonly TrophyRoadTaskContainer _view;

        // PORTED_RVA: 0x4d7221c
        public TrophyRoadTaskBinder(TrophyRoadTaskContainer view)
        {
            _view = view;
        }

        // PORTED_RVA: 0x4d7224c
        public void Bind(ITaskInfo info)
        {
            if (info == null)
            {
                return;
            }

            UiToolkitViewUtils.SetText(_view.TaskName, LocalizationManager.GetTranslation(info.Description.Title));
            ApplyCounter(info);
            _view.EnableInClassList("tr-task--done", info.State == TaskState.Completed);
        }

        // PORTED_RVA: 0x4d72718
        public void SetDisplayed(bool isDisplayed)
        {
            _view.EnableInClassList("tr-hidden", !isDisplayed);
        }

        // PORTED_RVA: 0x4d724a4
        private void ApplyCounter(ITaskInfo info)
        {
            (bool hasCounter, int maxCounter) = QuestTaskHelper.GetCounterLogicData(info.Description);
            bool showCounter = hasCounter && info.State == TaskState.InProcess;
            _view.EnableInClassList("tr-task--counter", showCounter);
            if (showCounter)
            {
                int current = Math.Min(info.TaskCounter, maxCounter);
                UiToolkitViewUtils.SetText(_view.TaskCounter, $"{current}/{maxCounter}");
            }
        }
    }
}
