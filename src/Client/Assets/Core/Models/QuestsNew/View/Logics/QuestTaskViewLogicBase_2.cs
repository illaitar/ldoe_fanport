// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.Logics.QuestTaskViewLogicBase`2
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Manager;
using Core.Models.Typed;

namespace Assets.Core.Models.QuestsNew.View.Logics
{
    public abstract class QuestTaskViewLogicBase<TDescription, TContainer> : IQuestTaskViewLogic, ITyped, IChangeableVisibilityLogic
        where TDescription : IQuestTaskViewLogicDescription
        where TContainer : IQuestTaskViewContainer
    {
        protected readonly GameManager _manager;
        protected readonly ITask _task;
        protected readonly ITaskViewDescription _taskDescription;
        protected readonly TDescription _logicDescription;
        protected readonly TContainer _container;

        // PORTED_RVA: 0x77e19c0
        // PORTED_RVA: 0x77e1a70
        public event Action<string, bool> VisibilityChangeRequested;

        // PORTED_RVA: 0x77e1b20
        public virtual int InitOrder => 0;

        // PORTED_RVA: 0x77e1b28
        // PORTED_RVA: 0x77e1b34
        public ValueTuple<string, bool> VisibilityState { get; private set; }

        // PORTED_RVA: 0x77e1c74
        public string Type { get; }

        // PORTED_RVA: 0x77e1c7c
        // PORTED_RVA: 0x77e1c84
        public bool IsInited { get; private set; }

        // PORTED_RVA: 0x77e1b40
        protected QuestTaskViewLogicBase(GameManager manager, ITask task, ITaskViewDescription taskDescription, TDescription logicDescription, TContainer container)
        {
            _manager = manager;
            _task = task;
            _taskDescription = taskDescription;
            _logicDescription = logicDescription;
            _container = container;
            Type = _logicDescription.Type;
        }

        public abstract void OnInit();
        protected abstract void OnDispose();
        protected abstract void OnUpdate();
        protected abstract void OnVisibilityChange(bool isVisible);

        // PORTED_RVA: 0x77e1c8c
        protected void SetVisibilityState(string viewLogicType, bool isVisible)
        {
            VisibilityState = new ValueTuple<string, bool>(viewLogicType, isVisible);
            VisibilityChangeRequested?.Invoke(viewLogicType, isVisible);
        }

        // PORTED_RVA: 0x77e1d30
        public void Init()
        {
            if (IsInited)
            {
                return;
            }
            SetVisibilityState(Type, false);
            OnInit();
            IsInited = true;
        }

        // PORTED_RVA: 0x77e1d74
        public void Dispose()
        {
            SetVisibilityState(Type, false);
            OnDispose();
            IsInited = false;
        }

        // PORTED_RVA: 0x77e1da8
        public void Update()
        {
            if (IsInited)
            {
                OnUpdate();
            }
        }

        // PORTED_RVA: 0x77e1dc4
        public void ChangeVisibility(bool isVisible)
        {
            OnVisibilityChange(isVisible);
        }
    }
}
