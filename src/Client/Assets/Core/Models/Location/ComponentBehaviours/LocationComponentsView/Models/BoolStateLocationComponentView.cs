// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models.BoolStateLocationComponentView
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models
{
    public class BoolStateLocationComponentView : LocationComponentViewBase<BoolStateLocationComponentViewDescription>
    {
        private Dictionary<string, Selection<bool>> _states;

        // PORTED_RVA: 0x5d2c3ec
        public BoolStateLocationComponentView(BoolStateLocationComponentViewDescription description, LocationModelView location)
            : base(description, location)
        {
            _states = new Dictionary<string, Selection<bool>>();
            foreach (KeyValuePair<string, bool> kvp in Description.States)
            {
                Selection<bool> selection = new Selection<bool>();
                _states[kvp.Key] = selection;
                selection.Item = kvp.Value;
            }
        }

        // PORTED_RVA: 0x5d2c684
        public void ChangeState(string id, bool value)
        {
            _states[id].Item = value;
        }

        // PORTED_RVA: 0x5d2c70c
        public Selection<bool> GetState(string id)
        {
            return _states[id];
        }
    }
}
