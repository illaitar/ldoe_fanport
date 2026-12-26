// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.DriveTimeDurabilityInventoryStack
using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.State;
using Assets.Core.Models.Transport;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class DriveTimeDurabilityInventoryStack : BaseDurabilityInventoryStack<DriveTimeDurabilityInventoryStackDescription>, IDriveDurabilityInventoryStack
    {
        private readonly bool _needCheckState;
        private double _time;
        private IState _necessaryState;

        // PORTED_RVA: 0x5d7b59c
        public DriveTimeDurabilityInventoryStack(string id, DriveTimeDurabilityInventoryStackDescription description, IDictionary<string, object> initNode)
            : base(id, description, initNode)
        {
            _needCheckState = !string.IsNullOrEmpty(Description.NecessaryState);
        }

        // PORTED_RVA: 0x5d7b640
        public void Drive(TransportModel transport, double deltaTime)
        {
            if (transport.Speed < 0.0001f)
            {
                return;
            }
            if (_needCheckState && !transport.Driver.States[Description.NecessaryState].Activated)
            {
                return;
            }
            if (!transport.ModuleBox.TryGetCell(this, out IInventoryCell cell))
            {
                return;
            }
            _time += deltaTime;
            if (_time >= Description.DecreaseTime)
            {
                int steps = (int)(_time / Description.DecreaseTime);
                _time -= Description.DecreaseTime * steps;
                ChangeDurability(-(steps * Description.DecreaseAmount));
                if (Durability < 1)
                {
                    cell.Clear();
                }
            }
        }
    }
}
