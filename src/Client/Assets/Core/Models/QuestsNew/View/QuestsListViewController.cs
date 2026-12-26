// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.QuestsListViewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.QuestsNew.View
{
    public class QuestsListViewController : ControllerBase
    {
        public enum QuestState
        {
            Active = 0,
            FinishAnimationRequested = 1,
            FailAnimationRequested = 2,
            Closed = 3,
        }

        [SerializeField]
        private QuestsListViewContainer _container;

        private const string _prefabAddressable = "prefab_quest_list_item";
        private const string _maxRenderedQuestsNewCount = "max_rendered_quests_new_count";

        private GameManager _manager;
        private GameObject _questPrefab;
        private readonly Dictionary<string, QuestViewController> _questViewControllers = new Dictionary<string, QuestViewController>();
        private readonly Dictionary<string, QuestState> _questsViewStates = new Dictionary<string, QuestState>();
        private readonly HashSet<IQuest> _unhandledRemovedQuests = new HashSet<IQuest>();
        private Coroutine _manageQuestsAnimationsCoroutine;
        private IAmount _questsToRenderQuantity;
        private IQuestsCalculator _questsCalculator;
        private QuestsListInputController _inputController;
        private int _preAnimationExpandState;
        private bool _unhandledQuests;

        // PORTED_RVA: 0x5c6d8bc
        public void Init(GameManager manager, QuestsListContext context)
        {
            if (InitedController)
            {
                return;
            }

            _manager = manager;
            _questPrefab = _manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>(_prefabAddressable);
            _questsToRenderQuantity = manager.References.Amounts[_maxRenderedQuestsNewCount].Amount;
            _questsCalculator = CreateQuestsCalculator(context);

            int quantity = (int)_questsToRenderQuantity.Generate(_manager.Player, _manager.EntityContext.Arguments);
            List<IQuest> quests = _questsCalculator.SelectQuests(quantity, _manager.Player.QuestsCollection, _manager).ToList();
            RenderQuests(quests);
            Attach();
            PrepareContainer();

            _inputController = new QuestsListInputController(manager, _container, _questViewControllers);
            _inputController.Init();
            CallInited();
        }

        // PORTED_RVA: 0x5c6e4d8
        private void PrepareContainer()
        {
            _container.SetActive(_questViewControllers.Count > 0);
            int expandState = _manager.Player.QuestsCollection.ViewControllerExpandState;
            _container.ExpandStateGroup.State = expandState;
            _container.Notify.SetSafeActive(expandState == 0);
        }

        // PORTED_RVA: 0x5c6e2fc
        private void Attach()
        {
            _manager.Player.QuestsCollection.QuestPinned += OnQuestPinned;
            _manager.Player.QuestsCollection.AddEvent += OnQuestAdd;
            _manager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
            _container.ExpandButton.onClick.AddListener(OnExpandButtonClick);
        }

        // PORTED_RVA: 0x5c6e5ac
        private void Detach()
        {
            _manager.Player.QuestsCollection.QuestPinned -= OnQuestPinned;
            _manager.Player.QuestsCollection.AddEvent -= OnQuestAdd;
            _manager.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;
            _container.ExpandButton.onClick.RemoveListener(OnExpandButtonClick);
        }

        // PORTED_RVA: 0x5c6e788
        private void OnQuestPinned(string questId, bool isPinned)
        {
            _unhandledQuests = true;
            if (!isPinned)
            {
                SetQuestRemoving(_manager.Player.QuestsCollection.GetActiveQuest(questId));
            }
        }

        // PORTED_RVA: 0x5c6e8f4
        private void OnQuestAdd(IQuestInfo addedQuestInfo)
        {
            if (_questsCalculator.IsAppropriate(addedQuestInfo, _manager))
            {
                _unhandledQuests = true;
            }
        }

        // PORTED_RVA: 0x5c6e9c0
        private void OnSecondsRateTick()
        {
            if (_unhandledRemovedQuests.Count != 0 || _unhandledQuests)
            {
                ProcessChangedQuests(_manager);
            }

            foreach (QuestViewController questViewController in _questViewControllers.Values)
            {
                questViewController.TickUpdate();
            }
        }

        // PORTED_RVA: 0x5c6eb3c
        private void ProcessChangedQuests(GameManager manager)
        {
            if (_manageQuestsAnimationsCoroutine != null)
            {
                return;
            }
            _manageQuestsAnimationsCoroutine = manager.StartCoroutine(ManageQuestsAnimations());
        }

        // PORTED_RVA: 0x5c6ec00
        private void OnQuestCancel(string questId)
        {
            IQuest quest = _manager.Player.QuestsCollection.GetActiveQuest(questId);
            if (_questsViewStates[questId] == QuestState.Active)
            {
                _questsViewStates[questId] = QuestState.FailAnimationRequested;
            }
            DetachQuestEvents(quest);
            SetQuestRemoving(quest);
        }

        // PORTED_RVA: 0x5c6e7ec
        private void SetQuestRemoving(IQuest quest)
        {
            if (_questViewControllers.ContainsKey(quest.Id))
            {
                _unhandledRemovedQuests.Add(quest);
            }
        }

        // PORTED_RVA: 0x5c6ddb0
        private void RenderQuests(List<IQuest> sortedQuests)
        {
            if (sortedQuests.Count == 0)
            {
                return;
            }

            _container.ExpandStateGroup.State = 1;
            foreach (IQuest quest in sortedQuests.Where(quest => !_questViewControllers.Keys.Contains(quest.Id)))
            {
                QuestViewController controller = CreateQuestViewController(quest, quest.Description);
                _questsViewStates.Add(quest.Id, QuestState.Active);
                _questViewControllers.Add(quest.Id, controller);
                AttachQuestEvents(quest);
            }

            SortQuestViewsInHierarchy(sortedQuests);
        }

        // PORTED_RVA: 0x5c6f290
        private void SortQuestViewsInHierarchy(List<IQuest> sortedQuests)
        {
            foreach (IQuest quest in sortedQuests)
            {
                _questViewControllers[quest.Id].transform.SetAsLastSibling();
            }
        }

        // PORTED_RVA: 0x5c6f4b0
        private void PrepareToAnimate()
        {
            _preAnimationExpandState = _container.ExpandStateGroup.State;
            _container.ExpandStateGroup.State = 1;
        }

        // PORTED_RVA: 0x5c6f500
        private void OnTaskAnimationComplete(string taskId)
        {
            bool keepExpanded = _unhandledQuests || _unhandledRemovedQuests.Count != 0;
            if (_preAnimationExpandState == _container.ExpandStateGroup.State)
            {
                keepExpanded = true;
            }

            if (!keepExpanded)
            {
                _container.ExpandStateGroup.State = _preAnimationExpandState;
            }
        }

        // PORTED_RVA: 0x5c6f5b4
        private void ClearRemovedQuests()
        {
            foreach (IQuest quest in _unhandledRemovedQuests)
            {
                DetachQuestEvents(quest);
                if (_questViewControllers.TryGetValue(quest.Id, out QuestViewController controller))
                {
                    DestroyQuestView(controller);
                    _questViewControllers.Remove(quest.Id);
                    _questsViewStates.Remove(quest.Id);
                }
            }
            _unhandledRemovedQuests.Clear();
        }

        // PORTED_RVA: 0x5c6f074
        private void AttachQuestEvents(IQuest quest)
        {
            quest.QuestRestartedEvent += OnQuestRestartedEvent;
            quest.QuestFinishedEvent += OnQuestFinishEvent;
            quest.QuestCanceledEvent += OnQuestCancel;
        }

        // PORTED_RVA: 0x5c6eccc
        private void DetachQuestEvents(IQuest quest)
        {
            quest.QuestRestartedEvent -= OnQuestRestartedEvent;
            quest.QuestFinishedEvent -= OnQuestFinishEvent;
            quest.QuestCanceledEvent -= OnQuestCancel;
        }

        // PORTED_RVA: 0x5c6f930
        private void DestroyQuestView(QuestViewController questView)
        {
            questView.Dispose();
            Destroy(questView.gameObject);
        }

        // PORTED_RVA: 0x5c6eee8
        private QuestViewController CreateQuestViewController(IQuest questModel, IQuestViewDescription questDescription)
        {
            QuestViewController controller = Instantiate(_questPrefab, _container.ItemsRoot).GetComponent<QuestViewController>();
            controller.Init(questModel, questDescription, _manager);
            controller.AnimationHandler.AddOnTaskAnimationStart(PrepareToAnimate);
            controller.AnimationHandler.AddOnTaskAnimationComplete(OnTaskAnimationComplete);
            return controller;
        }

        // PORTED_RVA: 0x5c6f9b4
        private void OnQuestFinishEvent(string questId)
        {
            if (_questsViewStates[questId] != QuestState.Active)
            {
                return;
            }

            IQuest quest = _manager.Player.QuestsCollection.GetActiveQuest(questId);
            DetachQuestEvents(quest);
            _questsViewStates[questId] = QuestState.FinishAnimationRequested;
            SetQuestRemoving(quest);
        }

        // PORTED_RVA: 0x5c6fa88
        private void OnQuestRestartedEvent(string questId)
        {
            if (_questsViewStates[questId] != QuestState.Active)
            {
                return;
            }

            IQuest quest = _manager.Player.QuestsCollection.GetActiveQuest(questId);
            DetachQuestEvents(quest);
            SetQuestRemoving(quest);
        }

        // PORTED_RVA: 0x5c6eb94
        private IEnumerator ManageQuestsAnimations()
        {
            PrepareToAnimate();
            string questIdToFinish = SelectQuestToFinish();
            while (!string.IsNullOrEmpty(questIdToFinish))
            {
                yield return _questViewControllers[questIdToFinish].AnimationHandler.AnimateQuestCoroutine(_questsViewStates[questIdToFinish]);
                _questsViewStates[questIdToFinish] = QuestState.Closed;
                questIdToFinish = SelectQuestToFinish();
            }

            ClearRemovedQuests();
            int quantity = (int)_questsToRenderQuantity.Generate(_manager.Player, _manager.EntityContext.Arguments);
            RefillQuestsList(quantity, _questsCalculator);
            _container.ExpandStateGroup.State = _preAnimationExpandState;
            _container.SetActive(_questViewControllers.Count > 0);
            _manageQuestsAnimationsCoroutine = null;
        }

        // PORTED_RVA: 0x5c6fb58
        private void RefillQuestsList(int questsToRenderQuantity, IQuestsCalculator questsCalculator)
        {
            int countToAdd = questsToRenderQuantity - _questViewControllers.Count;
            if (countToAdd > 0)
            {
                List<IQuest> quests = questsCalculator.SelectQuests(Math.Max(0, countToAdd), _manager.Player.QuestsCollection, _manager).ToList();
                RenderQuests(quests);
                _unhandledQuests = false;
            }
        }

        // PORTED_RVA: 0x5c6fc98
        private string SelectQuestToFinish()
        {
            foreach (KeyValuePair<string, QuestState> pair in _questsViewStates)
            {
                if (IsAnimationRequested(pair.Value) && _questViewControllers.ContainsKey(pair.Key))
                {
                    return pair.Key;
                }
            }
            return string.Empty;
        }

        // PORTED_RVA: 0x5c6fe40
        private bool IsAnimationRequested(QuestState state)
        {
            return state == QuestState.FinishAnimationRequested || state == QuestState.FailAnimationRequested;
        }

        // PORTED_RVA: 0x5c6fe50
        private void OnExpandButtonClick()
        {
            int previousState = _container.ExpandStateGroup.State;
            int nextState = previousState == 0 ? 1 : 0;
            _container.ExpandStateGroup.State = nextState;
            _manager.Player.QuestsCollection.ViewControllerExpandState = nextState;
            if (previousState == 0)
            {
                _container.Notify.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x5c6fef8
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            Detach();
            if (_manageQuestsAnimationsCoroutine != null)
            {
                _manager.StopCoroutine(_manageQuestsAnimationsCoroutine);
                _manageQuestsAnimationsCoroutine = null;
            }

            _unhandledQuests = false;
            foreach (string questId in _questViewControllers.Keys)
            {
                if (_manager.Player.QuestsCollection.ContainsQuest(questId))
                {
                    _unhandledRemovedQuests.Add(_manager.Player.QuestsCollection.GetActiveQuest(questId));
                }
            }

            ClearRemovedQuests();
            _inputController.Dispose();
            _questViewControllers.Clear();
            _questsViewStates.Clear();
            _container.SetActive(false);
            CallDisposed();
        }

        // PORTED_RVA: 0x5c6dc8c
        private IQuestsCalculator CreateQuestsCalculator(QuestsListContext context)
        {
            switch (context)
            {
                case QuestsListContext.Battle:
                    return new LocationQuestsCalculator();
                case QuestsListContext.GlobalMap:
                    return new GlobalMapQuestsCalculator();
                case QuestsListContext.SlotMachine:
                    return new SlotMachineQuestsCalculator();
                default:
                    throw new ArgumentOutOfRangeException(context.ToString(), context, string.Empty);
            }
        }

        // PORTED_RVA: 0x5c701cc
        public QuestsListViewController()
        {
        }
    }
}
