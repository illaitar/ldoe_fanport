// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.SetModulesResult
using System.Collections.Generic;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public readonly struct SetModulesResult
    {
        // PORTED_RVA: 0x5d80d7c
        public bool Success { get; }

        // PORTED_RVA: 0x5d80d84
        public IEnumerable<string> OldModules { get; }

        // PORTED_RVA: 0x5d80d8c
        public IEnumerable<string> NewModules { get; }

        // PORTED_RVA: 0x5d80d94
        public SetModulesResult(bool success, IEnumerable<string> oldModules, IEnumerable<string> newModules)
        {
            Success = success;
            OldModules = oldModules;
            NewModules = newModules;
        }
    }
}
