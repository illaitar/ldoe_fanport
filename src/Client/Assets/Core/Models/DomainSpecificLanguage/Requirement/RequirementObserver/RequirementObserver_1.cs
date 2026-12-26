// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.RequirementObserver`1
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public abstract class RequirementObserver<T> : IRequirementObserver where T : IRequirement
    {
        protected readonly IEntity _entity;
        protected readonly T _requirement;

        // PORTED_RVA: 0x7a69390
        // PORTED_RVA: 0x7a6942c
        public event RequirementObserverHandler Completed;

        // PORTED_RVA: 0x7a694c8
        // PORTED_RVA: 0x7a69564
        public event RequirementObserverHandler Incompleted;

        // PORTED_RVA: 0x7a69600
        // PORTED_RVA: 0x7a6969c
        public event RequirementObserverHandler Changed;

        // PORTED_RVA: 0x7a69738
        // PORTED_RVA: 0x7a69740
        public bool Attached { get; private set; }

        // PORTED_RVA: 0x7a69748
        protected RequirementObserver(IEntity entity, T requirement)
        {
            _entity = entity;
            _requirement = requirement;
        }

        // PORTED_RVA: 0x7a6978c
        public void Attach()
        {
            if (!Attached)
            {
                Attached = true;
                OnAttach();
            }
        }

        // PORTED_RVA: 0x7a697b0
        public void Detach()
        {
            if (Attached)
            {
                Attached = false;
                OnDetach();
            }
        }

        protected abstract void OnAttach();

        protected abstract void OnDetach();

        // PORTED_RVA: 0x7a697d0
        protected bool UpdateCompletedState()
        {
            bool completed = Check();
            if (completed)
            {
                CallCompleted();
            }
            else
            {
                CallIncompleted();
            }
            return completed;
        }

        // PORTED_RVA: 0x7a6980c
        protected void CallCompleted()
        {
            Changed?.Invoke(this);
            Completed?.Invoke(this);
        }

        // PORTED_RVA: 0x7a69858
        protected void CallIncompleted()
        {
            Changed?.Invoke(this);
            Incompleted?.Invoke(this);
        }

        // PORTED_RVA: 0x7a698a4
        protected void CallChanged(IRequirementObserver observer)
        {
            Changed?.Invoke(observer);
        }

        // PORTED_RVA: 0x7a698c0
        protected virtual IArguments GetArgs()
        {
            return _entity.Context.Arguments;
        }

        // PORTED_RVA: 0x7a6996c
        public bool Check()
        {
            return _requirement.Check(_entity, GetArgs());
        }
    }
}
