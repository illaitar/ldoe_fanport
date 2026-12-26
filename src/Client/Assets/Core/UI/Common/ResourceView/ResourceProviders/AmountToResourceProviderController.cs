using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using UnityEngine;

namespace Assets.Core.UI.Common.ResourceView.ResourceProviders
{
    public class AmountToResourceProviderController : BaseCoreController, IResourceProviderController
    {
        private readonly IEntity _entity;
        private readonly IAmount _amount;
        private readonly IArguments _arguments;
        private IAmountObserver _observer;
        private float _currentAmount;

        // PORTED_RVA: 0x53e58b0
        // PORTED_RVA: 0x53e594c
        public event ResourceProviderAmountHandler AmountChanged;

        // PORTED_RVA: 0x53e59e8
        public string Id { get; }

        // PORTED_RVA: 0x53e59f0
        public AmountToResourceProviderController(string id, IEntity entity, IAmount amount, IArguments arguments)
        {
            Id = id;
            _entity = entity;
            _amount = amount;
            _arguments = arguments;
            _currentAmount = GetAmount();
        }

        // PORTED_RVA: 0x53e5b2c
        protected override void OnActivate()
        {
            _observer = FactoryManager.Factory.Build<IAmountObserver>(_amount.Type, new object[] { _entity, _amount });
            _observer.Attach();
            _observer.Changed += OnChanged;
        }

        // PORTED_RVA: 0x53e5e14
        protected override void OnDeactivate()
        {
            _observer.Detach();
            _observer.Changed -= OnChanged;
        }

        // PORTED_RVA: 0x53e5f6c
        private void OnChanged(IAmountObserver observer)
        {
            float nextAmount = GetAmount();
            if (!Mathf.Approximately(_currentAmount, nextAmount))
            {
                float oldAmount = _currentAmount;
                _currentAmount = nextAmount;
                AmountChanged?.Invoke(this, oldAmount, nextAmount);
            }
        }

        // PORTED_RVA: 0x53e5a74
        public float GetAmount()
        {
            return (float)_amount.Generate(_entity, _arguments);
        }

        // PORTED_RVA: 0x66a031c
        public T GetInnerResource<T>() where T : IResource
        {
            return default;
        }

        // PORTED_RVA: 0x53e603c
        public Sprite GetIcon(LoadManager loadManager)
        {
            return null;
        }
    }
}
