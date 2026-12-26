// PORTED_CLASS: Assets.Core.Game.Battle.Gui.TaskTip.TaskTipView`1
using Assets.Core.Models.Entity;

namespace Assets.Core.Game.Battle.Gui.TaskTip
{
    public abstract class TaskTipView<TDescription> : ITaskTipView
        where TDescription : ITaskTipDescription
    {
        protected TDescription Description;
        protected EntityContext Context;

        // PORTED_RVA: 0x7bbd418
        public BattleController BattleController { get; }

        // PORTED_RVA: 0x7bbd420
        protected TaskTipView(TDescription description, BattleController battleController)
        {
            BattleController = battleController;
            Description = description;
            Context = battleController.Manager.EntityContext;
        }

        // PORTED_RVA: 0x7bbd49c
        public virtual void Update()
        {
        }

        // PORTED_RVA: 0x7bbd4a0
        public void Show()
        {
            OnShow();
        }

        // PORTED_RVA: 0x7bbd4ac
        public void Hide()
        {
            OnHide();
        }

        // PORTED_RVA: 0x7bbd4b8
        public bool Check() => Description.Check(Context.Player, Context.Arguments);

        protected abstract void OnShow();

        protected abstract void OnHide();

        // PORTED_RVA: 0x7bbd590
        public ITaskTipDescription GetDescription() => Description;

        // PORTED_RVA: 0x7bbd598
        public void Dispose()
        {
            OnDispose();
        }

        protected abstract void OnDispose();
    }
}
