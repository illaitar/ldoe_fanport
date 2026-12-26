// PORTED_CLASS: LdoeClient.Models.Fields.GenericField`2
using System;
using System.Collections.Generic;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;

namespace LdoeClient.Models.Fields
{
    public class GenericField<TEntityKey, TValue> : Field<TValue>
    {
        private readonly Action<Action<TEntityKey, TValue, TValue>> _subscriberDelegate;
        private readonly Action<Action<TEntityKey, TValue, TValue>> _unsubscriberDelegate;
        private readonly Func<TValue> _getValueDelegate;

        // PORTED_RVA: 0x6c06c88
        public override TValue Value => _getValueDelegate();

        // PORTED_RVA: 0x6c06a88
        public GenericField(
            IUpdater<IEntity> updater,
            Action<Action<TEntityKey, TValue, TValue>> subscriberDelegate,
            Action<Action<TEntityKey, TValue, TValue>> unsubscriberDelegate,
            Func<TValue> getValueDelegate) : base(updater)
        {
            _subscriberDelegate = subscriberDelegate;
            _unsubscriberDelegate = unsubscriberDelegate;
            _getValueDelegate = getValueDelegate;
        }

        // PORTED_RVA: 0x6c06af0
        private void ValueChangeHandler(TEntityKey entityKey, TValue oldValue, TValue newValue)
        {
            if (!EqualityComparer<TValue>.Default.Equals(oldValue, newValue))
            {
                MarkDirty(oldValue);
            }
        }

        // PORTED_RVA: 0x6c06b78
        public override void AddListener()
        {
            base.AddListener();
            _subscriberDelegate(ValueChangeHandler);
        }

        // PORTED_RVA: 0x6c06c00
        public override void RemoveListener()
        {
            base.RemoveListener();
            _unsubscriberDelegate(ValueChangeHandler);
        }
    }
}
