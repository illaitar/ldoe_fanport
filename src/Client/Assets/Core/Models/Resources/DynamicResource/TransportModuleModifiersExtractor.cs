// PORTED_CLASS: Assets.Core.Models.Resources.DynamicResource.TransportModuleModifiersExtractor
using System.Collections.Generic;
using Assets.Core.Models.Equip;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Items;
using Assets.Core.Models.Transport;

namespace Assets.Core.Models.Resources.DynamicResource
{
    public sealed class TransportModuleModifiersExtractor : IDynamicResourceModifiersExtractor
    {
        private readonly TransportModel _transportModel;

        // PORTED_RVA: 0x5c3cafc
        public TransportModuleModifiersExtractor(TransportModel transportModel)
        {
            _transportModel = transportModel;
        }

        // PORTED_RVA: 0x5c3cb2c
        public IEnumerable<DynamicResourceModifier> Extract(string dynamicResourceId)
        {
            IInventoryCell[] cells = _transportModel.ModuleBox.Cells;
            for (int i = 0; i < cells.Length; i++)
            {
                if (TryGetModifier(dynamicResourceId, cells[i], out DynamicResourceModifier modifier))
                {
                    yield return modifier;
                }
            }
        }

        // PORTED_RVA: 0x5c3cbfc
        public bool TryGetModifier(string dynamicResourceId, IInventoryCell cell, out DynamicResourceModifier modifier)
        {
            modifier = default;
            if (cell.IsEmpty())
            {
                return false;
            }

            if (_transportModel.Context.References.Items.TryGetValue(cell.Stack.Id, out ItemDescription itemDescription)
                && itemDescription is EquipItemDescription equipItemDescription
                && equipItemDescription.EquipBehaviour.ExtractEquipBehaviour(out StatesEquipBehaviour statesEquipBehaviour))
            {
                if (statesEquipBehaviour.AddModifiers.TryGetValue(dynamicResourceId, out float addValue))
                {
                    modifier = new DynamicResourceModifier(DynamicResourceModifier.Type.Additive, addValue);
                    return true;
                }

                if (statesEquipBehaviour.MultiplyModifiers.TryGetValue(dynamicResourceId, out float multValue))
                {
                    modifier = new DynamicResourceModifier(DynamicResourceModifier.Type.Multiplicative, multValue);
                    return true;
                }
            }

            return false;
        }
    }
}
