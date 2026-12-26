// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.LocationActionBase`1
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public abstract class LocationActionBase<TDescription> : ILocationAction, ISerializableObject where TDescription : LocationActionDescriptionBase
    {
        private bool _inited;

        // PORTED_RVA: 0x7456588
        public event Action<double> OnUpdate;

        // PORTED_RVA: 0x74566e8
        public event Action<ILocationAction> OnComplete;

        public LocationActionStatus CurrentStatus { get; private set; }

        public bool IsSerializable
        {
            // PORTED_RVA: 0x7456858
            get => Description.Serialize;
        }

        public string Type
        {
            // PORTED_RVA: 0x7456870
            get => Description.Type;
        }

        public TDescription Description { get; }
        public BattleContext Context { get; }
        public ILocationObject Owner { get; }
        public ILocationObject Target { get; }

        // PORTED_RVA: 0x74568a8
        protected LocationActionBase(TDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
        {
            Description = description;
            Context = context;
            Owner = owner;
            Target = target;
            CurrentStatus = LocationActionStatus.None;
        }

        // PORTED_RVA: 0x7456924
        protected LocationActionBase(TDescription description, IDictionary<string, object> initNode)
        {
            Description = description;
            CurrentStatus = (LocationActionStatus)initNode.GetInt("status", 0);
        }

        // PORTED_RVA: 0x74569a8
        protected void Complete()
        {
            if (CurrentStatus != LocationActionStatus.Complete)
            {
                SetStatus(LocationActionStatus.Complete);
                Completed();
                OnComplete?.Invoke(this);
            }
        }

        // PORTED_RVA: 0x74569fc
        protected virtual void Completed()
        {
        }

        // PORTED_RVA: 0x7456a00
        public void Init()
        {
            if (!_inited)
            {
                _inited = true;
                SetStatus(LocationActionStatus.Running);
                OnInit();
            }
        }

        protected abstract void OnInit();

        // PORTED_RVA: 0x7456a28
        public void Start()
        {
            OnStart();
        }

        protected abstract void OnStart();

        public abstract void Update(double deltaTime);

        // PORTED_RVA: 0x7456a38
        protected void CallOnUpdate(double deltaTime)
        {
            OnUpdate?.Invoke(deltaTime);
        }

        // PORTED_RVA: 0x7456a54
        public LocationActionDescriptionBase GetDescription()
        {
            return Description;
        }

        // PORTED_RVA: 0x7456a5c
        public void Dispose()
        {
            if (_inited)
            {
                _inited = false;
                if (CurrentStatus != LocationActionStatus.Complete)
                {
                    SetStatus(LocationActionStatus.Complete);
                    Completed();
                }

                Disposed();
            }
        }

        protected abstract void Disposed();

        // PORTED_RVA: 0x7456ab4
        private void SetStatus(LocationActionStatus status)
        {
            CurrentStatus = status;
        }

        // PORTED_RVA: 0x7456abc
        public void Serialize(ISerializeWriter writer)
        {
        }
    }
}
