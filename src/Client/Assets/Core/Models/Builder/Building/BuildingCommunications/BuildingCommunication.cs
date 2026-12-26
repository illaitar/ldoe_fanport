// PORTED_CLASS: Assets.Core.Models.Builder.Building.BuildingCommunications.BuildingCommunication
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Builder.Building.BuildingCommunications.CommunicationExtensions;
using Assets.Core.Models.Builder.Building.BuildingCommunications.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.Property;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Builder.Building.BuildingCommunications
{
    public class BuildingCommunication : IModel, ISerializableObject, IBuildingCommunication
    {
        private readonly IBuilding _building;
        private readonly EntityContext _context;
        private readonly ICollection<ICommunicationExtensionController> _extensions;
        private readonly BoolProperty _isEnabled;
        private bool _inited;

        // PORTED_RVA: 0x5f015f8
        public event Action<IBuildingCommunication> Changed;

        // PORTED_RVA: 0x5f01730
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5f01738
        public ICommunicationBuildingDescription Description { get; }

        // PORTED_RVA: 0x5f01740
        public bool IsEnabled => _isEnabled.Value;

        // PORTED_RVA: 0x5f0175c
        public ValueTuple<bool, int> OverLoadState { get; private set; }

        // PORTED_RVA: 0x5f0176c
        public string Id => Description.SupplyId;

        // PORTED_RVA: 0x5f0180c
        public BuildingCommunication(
            IBuilding building,
            EntityContext context,
            ICommunicationBuildingDescription communicationDescription,
            IDictionary<string, object> initNode)
        {
            _building = building;
            _context = context;
            Description = communicationDescription;
            _isEnabled = new BoolProperty(initNode.GetBool("enabled", true));
            _isEnabled.Changed += OnEnabledChanged;
            _extensions = Description.BuildExtensions(building, this);
        }

        // PORTED_RVA: 0x5f01a04
        public void InitExtensions()
        {
            _inited = true;
            if (_extensions.Count == 0)
            {
                return;
            }

            foreach (ICommunicationExtensionController extension in _extensions)
            {
                extension.Activate();
            }

            UpdateExtensions();
        }

        // PORTED_RVA: 0x5f0213c
        public void DisposeExtensions()
        {
            _inited = false;
            if (_extensions.Count == 0)
            {
                return;
            }

            foreach (ICommunicationExtensionController extension in _extensions)
            {
                extension.Deactivate();
            }
        }

        // PORTED_RVA: 0x5f01db0
        private void UpdateExtensions()
        {
            if (!_inited || _extensions.Count == 0)
            {
                return;
            }

            foreach (ICommunicationExtensionController extension in _extensions)
            {
                extension.UpdateState();
            }
        }

        // PORTED_RVA: 0x5f024c4
        public bool SetToDefault()
        {
            bool defaultState = Description.DefaultState;
            bool current = _isEnabled.Value;
            if (!defaultState)
            {
                if (current)
                {
                    _isEnabled.Value = false;
                    return true;
                }

                return false;
            }

            if (!current)
            {
                _isEnabled.Value = true;
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x5f025d8
        public bool Enable()
        {
            bool current = _isEnabled.Value;
            if (!current)
            {
                _isEnabled.Value = true;
            }

            return !current;
        }

        // PORTED_RVA: 0x5f02584
        public bool Disable()
        {
            bool current = _isEnabled.Value;
            if (current)
            {
                _isEnabled.Value = false;
            }

            return current;
        }

        // PORTED_RVA: 0x5f02630
        private void OnEnabledChanged(IProperty property)
        {
            (_isEnabled.Value ? Description.ConnectReward : Description.DisconnectReward).Award(_building, _context.Arguments);
            UpdateExtensions();
            CallChanged();
        }

        // PORTED_RVA: 0x5f028ac
        public bool SetCommunicationOverload(int overLoadAmount)
        {
            ValueTuple<bool, int> prev = OverLoadState;
            OverLoadState = new ValueTuple<bool, int>(overLoadAmount > 0, overLoadAmount);
            return prev.Item1 != OverLoadState.Item1 || prev.Item2 != OverLoadState.Item2;
        }

        // PORTED_RVA: 0x5f0292c
        public double GetConsumeAmount()
        {
            return ((ConsumerCommunicationBuildingDescription)Description).ConsumeAmount.Generate(_context.Player, _context.Arguments);
        }

        // PORTED_RVA: 0x5f02a50
        public double GetProduceAmount()
        {
            return ((ProducerCommunicationBuildingDescription)Description).ProduceAmount.Generate(_context.Player, _context.Arguments);
        }

        // PORTED_RVA: 0x5f0288c
        private void CallChanged()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x5f02b74
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("enabled", _isEnabled.Value);
            writer.WriteDictionaryEnd();
        }
    }
}
