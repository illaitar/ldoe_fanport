// PORTED_CLASS: Assets.Core.Models.Transport.TransportModels
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.PaintPatterns;
using Extensions;

namespace Assets.Core.Models.Transport
{
    public class TransportModels : Entity.Entity
    {
        // PORTED_RVA: 0x5b8d6f8
        // PORTED_RVA: 0x5b8d794
        public event Action CurrentTransportChanged;

        // PORTED_RVA: 0x5b8d830
        // PORTED_RVA: 0x5b8d838
        public string Current { get; private set; }

        // PORTED_RVA: 0x5b8d840
        // PORTED_RVA: 0x5b8d848
        public TransportPatterns TransportPatterns { get; private set; }

        // PORTED_RVA: 0x5b8d850
        public bool IsDriveTransport => !string.IsNullOrEmpty(Current);

        // PORTED_RVA: 0x5b8d870
        public TransportModels(EntityContext context, Descriptions<TransportDescription> transportDescriptions, IDictionary<string, object> initNode)
            : base("transport", context)
        {
            foreach (KeyValuePair<string, TransportDescription> pair in transportDescriptions)
            {
                string key = pair.Key;
                AddProperty(key, new TransportModel(key, Context, transportDescriptions[key], initNode.TryGetNode(key), null, null, true));
            }
            TransportPatterns = new TransportPatterns(context);
            Current = initNode.GetString("current", string.Empty);
        }

        // PORTED_RVA: 0x5b8db4c
        public void SetCurrent(TransportModel transport)
        {
            Current = transport.TransportDescription.Id;
            CurrentTransportChanged?.Invoke();
        }

        // PORTED_RVA: 0x5b8db98
        public void ClearCurrent()
        {
            Current = string.Empty;
            CurrentTransportChanged?.Invoke();
        }

        // PORTED_RVA: 0x5b8dc08
        public void ResetRide()
        {
            foreach (IModel model in _properties.Values)
            {
                ((TransportModel)model).Reset();
            }
        }

        // PORTED_RVA: 0x5b8df68
        public void ResetDrivers()
        {
            foreach (IModel model in _properties.Values)
            {
                ((TransportModel)model).ResetDriver();
            }
        }

        // PORTED_RVA: 0x5b8e2c8
        public void StoreAll()
        {
            foreach (IModel model in _properties.Values)
            {
                ((TransportModel)model).StoreFuelResource();
            }
        }

        // PORTED_RVA: 0x5b8e628
        public void RestoreAll()
        {
            foreach (IModel model in _properties.Values)
            {
                TransportModel transport = (TransportModel)model;
                transport.FuelCached = transport.Fuel.GetAmount();
            }
        }

        // PORTED_RVA: 0x5b8e9bc
        public TransportModel GetGlobalMapTransport()
        {
            foreach (IModel model in _properties.Values)
            {
                TransportModel transport = (TransportModel)model;
                if (transport.ComeWithTransport())
                {
                    return transport;
                }
            }
            return null;
        }

        // PORTED_RVA: 0x5b8ed44
        public bool Contains(TransportModel transport)
        {
            foreach (IModel model in _properties.Values)
            {
                if (model == transport)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5b8f074
        public IEnumerable<TransportModel> GetAllTransport()
        {
            foreach (IModel model in _properties.Values)
            {
                if (model is TransportModel transport)
                {
                    yield return transport;
                }
            }
        }

        // PORTED_RVA: 0x5b8f128
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool hasPrevious = false;
            foreach (KeyValuePair<string, IModel> pair in _properties)
            {
                if (hasPrevious)
                {
                    writer.NextValue();
                }
                hasPrevious = true;
                writer.WriteKeyValue(pair.Key, pair.Value);
            }
            if (!string.IsNullOrEmpty(Current))
            {
                writer.NextValue();
                writer.WriteKeyValue("current", Current);
            }
            writer.WriteDictionaryEnd();
        }
    }
}
