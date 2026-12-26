// PORTED_CLASS: Assets.Core.Models.Users.LocationModelView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Location;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Client.Models.References;

namespace Assets.Core.Models.Users
{
    public class LocationModelView
    {
        private readonly IDictionary<string, ILocationComponentView> _viewComponents;
        private readonly LocationViewDescription _viewDescription;
        private readonly References _references;

        // PORTED_RVA: 0x5f8f644
        public LocationViewDescription ViewDescription => _viewDescription;

        // PORTED_RVA: 0x5f8f64c
        public LocationModelView(LocationModel location)
        {
            _viewDescription = location.ViewDescription;
            _references = location.Context.References;
            HashSet<string> components = GetComponentsSet(location.Description, _viewDescription);
            _viewComponents = new Dictionary<string, ILocationComponentView>();
            FillLocationComponents(_references, components);
        }

        // PORTED_RVA: 0x5f8f734
        private HashSet<string> GetComponentsSet(LocationDescription locationDescription, LocationViewDescription locationViewDescription)
        {
            HashSet<string> result = new HashSet<string>(locationViewDescription.Components);
            foreach (string behaviourId in locationDescription.Behaviours)
            {
                foreach (string componentId in _references.LocationBehaviours[behaviourId].GetComponentViewIds())
                {
                    result.Add(componentId);
                }
            }
            foreach (string viewBehaviourId in locationViewDescription.Behaviours)
            {
                foreach (string componentId in _references.LocationViewBehaviours[viewBehaviourId].GetComponentViewIds())
                {
                    result.Add(componentId);
                }
            }
            return result;
        }

        // PORTED_RVA: 0x5f90040
        private void FillLocationComponents(References references, HashSet<string> components)
        {
            foreach (string componentId in components)
            {
                ILocationComponentViewDescription description = references.LocationComponentViewDescriptions[componentId];
                _viewComponents[componentId] = FactoryManager.Factory.Build<ILocationComponentView>(description.Type, description, this);
            }
        }

        // PORTED_RVA: 0x672eeac
        public T GetLocationViewComponent<T>(string componentId) where T : ILocationComponentView
        {
            return (T)_viewComponents[componentId];
        }

        // PORTED_RVA: 0x672f114
        public bool TryGetLocationViewComponent<T>(string componentId, out T value) where T : ILocationComponentView
        {
            if (_viewComponents.TryGetValue(componentId, out ILocationComponentView component))
            {
                value = (T)component;
            }
            else
            {
                value = default;
            }
            return true;
        }
    }
}
