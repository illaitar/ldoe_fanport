// PORTED_CLASS: Assets.Core.Models.Users.LocationComponentsManager
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.SerializableModels;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Users
{
    public class LocationComponentsManager : ISerializableObject
    {
        private readonly References _references;
        private readonly LocationModel _location;
        private readonly Dictionary<string, ILocationComponent> _components;
        private readonly HashSet<string> _staticComponents;
        private readonly HashSet<string> _dynamicComponents;

        // PORTED_RVA: 0x5f751ec
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5f751f4
        public int Count => _components.Count;

        // PORTED_RVA: 0x5f75244
        public LocationComponentsManager(References references, LocationModel location, IDictionary<string, object> initNode)
        {
            _references = references;
            _location = location;
            _components = new Dictionary<string, ILocationComponent>();
            _staticComponents = new HashSet<string>();
            _dynamicComponents = new HashSet<string>();
            FillStaticComponents(initNode);
            FillDynamicComponents(initNode);
        }

        // PORTED_RVA: 0x5f76314
        public void InitComponentsFromDescription()
        {
            foreach (ILocationComponent component in _components.Values)
            {
                component.InitFromDescription();
            }
        }

        // PORTED_RVA: 0x5f75390
        private void FillStaticComponents(IDictionary<string, object> initNode)
        {
            HashSet<string> componentIds = new HashSet<string>(_location.Description.Components);
            foreach (string behaviourId in _location.Description.Behaviours)
            {
                foreach (string componentId in _references.LocationBehaviours[behaviourId].GetComponentIds())
                {
                    componentIds.Add(componentId);
                }
            }

            IDictionary<string, object> staticNode = initNode.TryGetNode("static_components");
            foreach (string componentId in componentIds)
            {
                ILocationComponentDescription description = _references.LocationComponentDescriptions[componentId];
                IDictionary<string, object> itemNode = staticNode.TryGetNode(componentId).TryGetNode("item");
                _staticComponents.Add(componentId);
                _components[componentId] = FactoryManager.Factory.Build<ILocationComponent>(description.Type, description, _location, itemNode);
            }
        }

        // PORTED_RVA: 0x5f75c9c
        private void FillDynamicComponents(IDictionary<string, object> initNode)
        {
            IDictionary<string, object> dynamicNode = initNode.TryGetNode("dynamic_components");
            if (dynamicNode == null)
            {
                return;
            }

            foreach (string key in dynamicNode.Keys)
            {
                IDictionary<string, object> entryNode = dynamicNode.GetNode(key);
                string type = entryNode.GetString("type", string.Empty);
                ILocationComponentDescription description = _references.LocationComponentDescriptions[type];
                IDictionary<string, object> itemNode = entryNode.TryGetNode("item");
                _dynamicComponents.Add(key);
                _components[key] = FactoryManager.Factory.Build<ILocationComponent>(description.Type, description, _location, itemNode);
            }
        }

        // PORTED_RVA: 0x672ddf8
        public T AddDynamicComponent<T>(string componentDescriptionId, string componentKey, IDictionary<string, object> componentNode) where T : ILocationComponent
        {
            ILocationComponentDescription description = _references.LocationComponentDescriptions[componentDescriptionId];
            _dynamicComponents.Add(componentKey);
            ILocationComponent component = FactoryManager.Factory.Build<ILocationComponent>(description.Type, description, _location, componentNode);
            _components.Add(componentKey, component);
            return (T)component;
        }

        // PORTED_RVA: 0x5f764d4
        public void RemoveDynamicComponent(string componentKey)
        {
            _dynamicComponents.Remove(componentKey);
            _components.Remove(componentKey);
        }

        // PORTED_RVA: 0x672e440
        public T GetLocationComponent<T>(string componentId) where T : ILocationComponent
        {
            return (T)_components[componentId];
        }

        // PORTED_RVA: 0x672e608
        public bool TryGetLocationComponent<T>(string componentId, out T component) where T : ILocationComponent
        {
            component = default;
            if (!_components.ContainsKey(componentId))
            {
                return false;
            }

            if (_components[componentId] is T typed)
            {
                component = typed;
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x5f76554
        public bool Contains(string componentId)
        {
            return _components.ContainsKey(componentId);
        }

        // PORTED_RVA: 0x5f765ac
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            if (_staticComponents.Count > 0)
            {
                writer.WriteKey("static_components");
                SerializeComponents(writer, _staticComponents);
            }
            if (_dynamicComponents.Count > 0)
            {
                writer.WriteKey("dynamic_components");
                SerializeComponents(writer, _dynamicComponents);
            }
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5f767f0
        private void SerializeComponents(ISerializeWriter writer, HashSet<string> componentKeys)
        {
            writer.WriteDictionaryStart();
            bool needNext = false;
            foreach (string componentKey in componentKeys)
            {
                ILocationComponent component = _components[componentKey];
                if (component.IsSerializable)
                {
                    if (needNext)
                    {
                        writer.NextValue();
                    }
                    needNext = true;
                    SerializeComponent(writer, componentKey, component);
                }
            }
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5f76b48
        private void SerializeComponent(ISerializeWriter writer, string componentKey, ILocationComponent component)
        {
            writer.WriteKey(componentKey);
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", component.GetDescription().Id);
            writer.NextValue();
            writer.WriteKeyValue("item", component);
            writer.WriteDictionaryEnd();
        }
    }
}
