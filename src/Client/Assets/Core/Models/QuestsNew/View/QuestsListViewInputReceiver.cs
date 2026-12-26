// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.QuestsListViewInputReceiver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Manager;
using UnityEngine.EventSystems;

namespace Assets.Core.Models.QuestsNew.View
{
    public class QuestsListViewInputReceiver
    {
        private readonly List<IndexedQuestInputEventsInfo> _openCertainQuestEventsInfos = new List<IndexedQuestInputEventsInfo>(_questsButtonsCount);
        private readonly EventsInfo _openQuestsListEventsInfo;
        private const int _questsButtonsCount = 10;

        // PORTED_RVA: 0x5c6ce50
        // PORTED_RVA: 0x5c6d554
        public event Action QuestsListOpenRequested;

        // PORTED_RVA: 0x5c6ceec
        // PORTED_RVA: 0x5c6d5f0
        public event Action<int> QuestFocusRequested;

        // PORTED_RVA: 0x5c6c8b4
        public QuestsListViewInputReceiver(GameManager manager)
        {
            InputModel inputModel = manager.InputController.InputModel;
            _openQuestsListEventsInfo = inputModel.General.Quests;
            EventsInfo[] questEventsInfos = new EventsInfo[_questsButtonsCount]
            {
                inputModel.GlobalMap.Quest1,
                inputModel.GlobalMap.Quest2,
                inputModel.GlobalMap.Quest3,
                inputModel.GlobalMap.Quest4,
                inputModel.GlobalMap.Quest5,
                inputModel.GlobalMap.Quest6,
                inputModel.GlobalMap.Quest7,
                inputModel.GlobalMap.Quest8,
                inputModel.GlobalMap.Quest9,
                inputModel.GlobalMap.Quest10
            };

            for (int i = 0; i < questEventsInfos.Length; i++)
            {
                EventsInfo eventsInfo = questEventsInfos[i];
                if (eventsInfo == null)
                {
                    break;
                }
                _openCertainQuestEventsInfos.Add(new IndexedQuestInputEventsInfo(eventsInfo, i));
            }
        }

        // PORTED_RVA: 0x5c6cf9c
        public void Init()
        {
            _openQuestsListEventsInfo.ButtonUpEventSource.Callback += CallQuestsOpenRequested;
            foreach (IndexedQuestInputEventsInfo info in _openCertainQuestEventsInfos)
            {
                info.ButtonUp += OnQuestOpenButtonUp;
                info.Attach();
            }
        }

        // PORTED_RVA: 0x5c71104
        private void OnQuestOpenButtonUp(int zeroBasedIndex)
        {
            QuestFocusRequested?.Invoke(zeroBasedIndex);
        }

        // PORTED_RVA: 0x5c71120
        private void CallQuestsOpenRequested(PointerEventData _)
        {
            QuestsListOpenRequested?.Invoke();
        }

        // PORTED_RVA: 0x5c6d6a0
        public void Dispose()
        {
            _openQuestsListEventsInfo.ButtonUpEventSource.Callback -= CallQuestsOpenRequested;
            foreach (IndexedQuestInputEventsInfo info in _openCertainQuestEventsInfos)
            {
                info.ButtonUp -= OnQuestOpenButtonUp;
                info.Detach();
            }
        }
    }
}
