// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterStatus.CharacterStatusCheckerBase`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.CharacterStatus
{
    public abstract class CharacterStatusCheckerBase<T> where T : global::Assets.Core.Models.Resources.IResource
    {
        protected readonly global::Assets.Core.Manager.GameManager Manager;
        protected readonly global::Assets.Core.Game.Battle.Character.CharacterController CharacterController;
        protected readonly T Resource;

        // PORTED_RVA: 0x813fa00
        // PORTED_RVA: 0x813fa08
        protected bool ChangeTrigger { get; private set; }

        // PORTED_RVA: 0x813fa10
        // PORTED_RVA: 0x813fa18
        protected bool ChangeCriticalTrigger { get; private set; }

        // PORTED_RVA: 0x813fa20
        protected CharacterStatusCheckerBase(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Character.CharacterController characterController, T resource)
        {
            Manager = manager;
            CharacterController = characterController;
            Resource = resource;
        }

        // PORTED_RVA: 0x813fa80
        public virtual void Init()
        {
            Resource.AmountChanged += ResourceAmountChanged;
            ChangeTrigger = CheсkTrigger();
            ChangeCriticalTrigger = CheсkCritical();
        }

        protected abstract bool CheсkTrigger();

        // PORTED_RVA: 0x813fb9c
        protected virtual bool CheсkCritical()
        {
            return false;
        }

        // PORTED_RVA: 0x813fba4
        private void ResourceAmountChanged(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            bool critical = CheсkCritical();
            if (critical != ChangeCriticalTrigger)
            {
                ChangeCriticalTrigger = critical;
                OnCriticalTriggerChange(critical);
            }

            bool trigger = CheсkTrigger();
            if (trigger != ChangeTrigger)
            {
                ChangeTrigger = trigger;
                OnTriggerChange(trigger);
            }
        }

        protected abstract void OnTriggerChange(bool changeTrigger);

        // PORTED_RVA: 0x813fc2c
        protected virtual void OnCriticalTriggerChange(bool criticalTrigger)
        {
        }

        // PORTED_RVA: 0x813fc30
        public virtual void Dispose()
        {
            Resource.AmountChanged -= ResourceAmountChanged;
        }
    }
}
