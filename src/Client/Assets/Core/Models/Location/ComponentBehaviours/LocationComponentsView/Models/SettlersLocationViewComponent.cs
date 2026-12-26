// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models.SettlersLocationViewComponent
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.Context;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models
{
    public class SettlersLocationViewComponent : LocationComponentViewBase<SimpleLocationComponentViewDescription>
    {
        public Selection<SettlersItem> TakeSettler;
        public Selection<SettlersItem> DeleteSettler;
        private HashSet<SettlersItem> _incomingSettlers;
        private HashSet<SettlersItem> _settlers;

        // PORTED_RVA: 0x5d2eeb4
        public ICollection<SettlersItem> Incoming => _incomingSettlers;

        // PORTED_RVA: 0x5d2eebc
        public ICollection<SettlersItem> Busy => _settlers;

        // PORTED_RVA: 0x5d2eec4
        public SettlersLocationViewComponent(SimpleLocationComponentViewDescription description, LocationModelView locationView)
            : base(description, locationView)
        {
            _incomingSettlers = new HashSet<SettlersItem>();
            _settlers = new HashSet<SettlersItem>();
            TakeSettler = new Selection<SettlersItem>();
            DeleteSettler = new Selection<SettlersItem>();
        }

        // PORTED_RVA: 0x5d2f014
        public void AddIncomingSettler(SettlersItem settler)
        {
            _incomingSettlers.Add(settler);
            CallChanged();
        }

        // PORTED_RVA: 0x5d2f08c
        public void RemoveIncomingSettler(SettlersItem settler)
        {
            _incomingSettlers.Remove(settler);
            CallChanged();
        }

        // PORTED_RVA: 0x5d2f104
        public void AddSettler(SettlersItem settler)
        {
            _settlers.Add(settler);
            CallChanged();
        }

        // PORTED_RVA: 0x5d2f17c
        public void RemoveSettler(SettlersItem settler)
        {
            _settlers.Remove(settler);
            CallChanged();
        }

        // PORTED_RVA: 0x5d2f1f4
        public void Clear()
        {
            _incomingSettlers.Clear();
        }
    }
}
