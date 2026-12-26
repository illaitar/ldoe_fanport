// PORTED_CLASS: Models.UserEquipController.UserEquipController
using Models.Model.Inventory;

namespace Models.UserEquipController
{
    public class UserEquipController
    {
        private readonly IInventory _equipInventory;

        // PORTED_RVA: 0x8a882e0
        public int GearScore => _equipInventory.Description.GetGearScore(_equipInventory);

        // PORTED_RVA: 0x8a882b0
        public UserEquipController(IInventory equipInventory)
        {
            _equipInventory = equipInventory;
        }
    }
}
