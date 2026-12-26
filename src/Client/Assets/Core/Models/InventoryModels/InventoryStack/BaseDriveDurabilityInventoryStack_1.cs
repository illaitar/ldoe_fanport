// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.BaseDriveDurabilityInventoryStack`1
using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Transport;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class BaseDriveDurabilityInventoryStack<TDescription> : BaseDurabilityInventoryStack<TDescription>, IDriveDurabilityInventoryStack
        where TDescription : DriveDurabilityInventoryStackDescription
    {
        private double _distance;

        // PORTED_RVA: 0x7c0db24
        public BaseDriveDurabilityInventoryStack(string id, TDescription description, IDictionary<string, object> initNode)
            : base(id, description, initNode)
        {
        }

        // PORTED_RVA: 0x7c0db34
        public void Drive(TransportModel transport, double deltaTime)
        {
            if (transport.Speed < 0.0001f)
            {
                return;
            }
            if (!transport.ModuleBox.TryGetCell(this, out IInventoryCell cell))
            {
                return;
            }
            float surfaceModifier = GetSurfaceModifier(transport);
            _distance += (double)(surfaceModifier * transport.Speed) * deltaTime;
            if (_distance >= Description.DecreaseDistance)
            {
                int steps = (int)(_distance / Description.DecreaseDistance);
                _distance -= Description.DecreaseDistance * steps;
                ChangeDurability(-(steps * Description.DecreaseAmount));
                if (Durability < 1)
                {
                    cell.Clear();
                }
            }
        }

        // PORTED_RVA: 0x7c0dcc0
        private float GetSurfaceModifier(TransportModel transportModel)
        {
            string surfaceId = transportModel.SurfaceDescription == null ? "not_surface" : transportModel.SurfaceDescription.Id;
            return Description.SurfaceModifiers.TryGetValue(surfaceId, out float modifier) ? modifier : 1f;
        }
    }
}
