// PORTED_CLASS: Models.Message.Apartment.SetApartmentPermissionsMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Apartment
{
    public class SetApartmentPermissionsMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly ByteProperty _permissions = new ByteProperty("permissions", 0);

        // PORTED_RVA: 0x8b2ac24
        public SetApartmentPermissionsMessage(ApartmentBattlePlayerType.ApartmentBattlePlayerType permissions)
            : base("set_apartment_permissions")
        {
            AddProperties();
            _permissions.Value = (byte)permissions;
        }

        // PORTED_RVA: 0x8b2ad10
        private void AddProperties()
        {
            _data.AddProperty(_permissions);
        }
    }
}
