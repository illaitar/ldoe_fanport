// PORTED_CLASS: Assets.Core.Manager.ModelViews.ButtonStateController`1
using Assets.Core.Factory;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Assets.Core.Models.Users.Reasoner.View;

namespace Assets.Core.Manager.ModelViews
{
    public abstract class ButtonStateController<TState> : IButtonStateController where TState : ButtonModelState
    {
        public readonly BattleContext Context;
        public readonly ILocationObject LocationObject;
        protected readonly BattleController _battleController;
        private bool _inited;

        // PORTED_RVA: 0x80fb510
        public TState State { get; }

        // PORTED_RVA: 0x80fb518
        public PushButtonContainer Container { get; }

        // PORTED_RVA: 0x80fb520
        protected bool ReceivedPush { get; private set; }

        // PORTED_RVA: 0x80fb530
        protected ButtonStateController(TState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
        {
            Context = context;
            LocationObject = locationObject;
            _battleController = battleController;
            State = state;
            Container = container;
            Container.Changed += OnContainerChanged;
        }

        // PORTED_RVA: 0x80fb63c
        private void OnContainerChanged(bool value)
        {
            if (value)
            {
                OnSelfEnable();
            }
            else
            {
                OnSelfDisable();
            }
        }

        // PORTED_RVA: 0x80fb668
        protected virtual void OnSelfEnable()
        {
        }

        // PORTED_RVA: 0x80fb66c
        protected virtual void OnSelfDisable()
        {
        }

        protected abstract void OnPush();

        protected abstract void OnUp();

        protected abstract void OnUpdate();

        protected abstract void OnDispose();

        // PORTED_RVA: 0x80fb670
        public void Update(BattleContext context, ILocationObject characterModel)
        {
            State.Update(context, characterModel);
            OnUpdate();
        }

        // PORTED_RVA: 0x80fb6a4
        public void Init()
        {
            if (!_inited)
            {
                _inited = true;
                OnInit();
            }
        }

        // PORTED_RVA: 0x80fb6c8
        protected virtual void OnInit()
        {
        }

        // PORTED_RVA: 0x80fb6cc
        public void OnUp(BattleContext context, ILocationObject characterModel)
        {
            if (!CanHandleUp())
            {
                return;
            }

            ReceivedPush = false;
            if (!State.Up(context, characterModel))
            {
                ShowReasons(State.Reasoner);
            }

            OnUp();
        }

        // PORTED_RVA: 0x80fb75c
        public void Cancel(BattleContext context, ILocationObject characterModel)
        {
            if (!ReceivedPush)
            {
                return;
            }

            ReceivedPush = false;
            if (!State.Dispose(context, characterModel))
            {
                ShowReasons(State.Reasoner);
            }

            OnUp();
        }

        // PORTED_RVA: 0x80fb7c0
        public void OnPush(BattleContext context, ILocationObject characterModel)
        {
            ReceivedPush = true;
            if (!State.Push(context, characterModel))
            {
                ShowReasons(State.Reasoner);
            }

            OnPush();
        }

        // PORTED_RVA: 0x80fb818
        protected virtual bool CanHandleUp()
        {
            return true;
        }

        // PORTED_RVA: 0x80fb820
        private void ShowReasons(IReasoner reasoner)
        {
            if (!reasoner.HasReasons)
            {
                return;
            }

            var priorityReason = reasoner.GetPriorityReason();
            FactoryManager.Factory.Build<ReasonView>(priorityReason, priorityReason, reasoner, Context).Show(_battleController);
        }

        // PORTED_RVA: 0x80fba80
        public void Dispose()
        {
            if (!_inited)
            {
                return;
            }

            _inited = false;
            ReceivedPush = false;
            Container.Changed -= OnContainerChanged;
            State.Dispose(Context, LocationObject);
            OnDispose();
        }
    }
}
