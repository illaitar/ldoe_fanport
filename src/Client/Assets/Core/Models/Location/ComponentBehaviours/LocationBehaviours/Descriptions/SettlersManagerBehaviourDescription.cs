// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions.SettlersManagerBehaviourDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.Context;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions
{
    public class SettlersManagerBehaviourDescription : LocationBehaviourDescriptionBase
    {
        private readonly string _incomingSettlersComponentId;
        private readonly string _settlersComponentId;
        private readonly string _settlersViewComponentId;

        // PORTED_RVA: 0x5d48658
        public SettlersManagerBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _incomingSettlersComponentId = descrNode.GetString("cid_incoming_settlers", string.Empty);
            _settlersComponentId = descrNode.GetString("cid_settlers", string.Empty);
            _settlersViewComponentId = descrNode.GetString("vcid_settlers", string.Empty);
        }

        // PORTED_RVA: 0x5d48770
        public override IEnumerable<string> GetComponentIds()
        {
            yield return _incomingSettlersComponentId;
            yield return _settlersComponentId;
        }

        // PORTED_RVA: 0x5d48824
        public override IEnumerable<Tuple<string, string>> GetDynamicComponentIds(string uid)
        {
            throw new Exception("Not using dynamic components");
        }

        // PORTED_RVA: 0x5d48870
        public override IEnumerable<string> GetComponentViewIds()
        {
            yield return _settlersViewComponentId;
        }

        // PORTED_RVA: 0x5d48924
        public SettlersLocationComponent GetIncomingSettlersComponent(LocationModel locationModel)
        {
            return locationModel.GetLocationComponent<SettlersLocationComponent>(_incomingSettlersComponentId);
        }

        // PORTED_RVA: 0x5d4897c
        public SettlersLocationComponent GetSettlersComponent(LocationModel locationModel)
        {
            return locationModel.GetLocationComponent<SettlersLocationComponent>(_settlersComponentId);
        }

        // PORTED_RVA: 0x5d489d4
        public SettlersLocationViewComponent GetSettlersViewComponent(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<SettlersLocationViewComponent>(_settlersViewComponentId);
        }

        // PORTED_RVA: 0x5d48a2c
        public void RemoveSettler(SettlersLocationComponent settlersComponent, SettlersItem settler)
        {
            settlersComponent.RemoveSettler(settler.Uid);
        }

        // PORTED_RVA: 0x5d48a54
        public void TakeSettler(SettlersLocationComponent settlersComponent, SettlersLocationComponent incomingSettlersComponent, SettlersItem newSettler)
        {
            SettlersItem removed = incomingSettlersComponent.RemoveSettler(newSettler.Uid);
            settlersComponent.AddSettler(removed);
        }

        // PORTED_RVA: 0x5d48a90
        public void FillSettlersView(SettlersLocationComponent incomingSettlersComponent, SettlersLocationComponent settlersComponent, SettlersLocationViewComponent settlersViewComponent)
        {
            foreach (SettlersItem item in incomingSettlersComponent.SettlersCollection)
            {
                settlersViewComponent.AddIncomingSettler(item);
            }

            foreach (SettlersItem item in settlersComponent.SettlersCollection)
            {
                settlersViewComponent.AddSettler(item);
            }
        }

        // PORTED_RVA: 0x5d48f80
        public void ClearSettlersView(SettlersLocationViewComponent settlersViewComponent)
        {
            settlersViewComponent.Clear();
        }

        // PORTED_RVA: 0x5d48f98
        public void OnIncomingSettlerAdded(SettlersLocationViewComponent settlersViewComponent, SettlersItem settler)
        {
            settlersViewComponent.AddIncomingSettler(settler);
        }

        // PORTED_RVA: 0x5d48fb4
        public void OnIncomingSettlerRemoved(SettlersLocationViewComponent settlersViewComponent, SettlersItem settler)
        {
            settlersViewComponent.RemoveIncomingSettler(settler);
        }

        // PORTED_RVA: 0x5d48fd0
        public void OnSettlerAdded(SettlersLocationViewComponent settlersViewComponent, SettlersItem settler)
        {
            settlersViewComponent.AddSettler(settler);
        }

        // PORTED_RVA: 0x5d48fec
        public void OnSettlerRemoved(SettlersLocationViewComponent settlersViewComponent, SettlersItem settler)
        {
            settlersViewComponent.RemoveSettler(settler);
        }
    }
}
