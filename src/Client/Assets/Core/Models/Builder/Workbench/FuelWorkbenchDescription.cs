// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.FuelWorkbenchDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench
{
    public class FuelWorkbenchDescription : WorkbenchDescription
    {
        private readonly string _fuelInventory;
        private readonly Dictionary<string, int> _fuel = new Dictionary<string, int>();

        // PORTED_RVA: 0x5e82ac0
        public string FuelInventory => _fuelInventory;

        // PORTED_RVA: 0x5e82ac8
        public IReadOnlyDictionary<string, int> Fuel => _fuel;

        // PORTED_RVA: 0x5e82ad0
        public FuelWorkbenchDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _fuelInventory = descrNode.GetString("fuel_inventory");
            IDictionary<string, object> fuelNode = descrNode.GetNode("fuel");
            foreach (string key in fuelNode.Keys)
            {
                _fuel.Add(key, fuelNode.GetInt(key));
            }
        }
    }
}
