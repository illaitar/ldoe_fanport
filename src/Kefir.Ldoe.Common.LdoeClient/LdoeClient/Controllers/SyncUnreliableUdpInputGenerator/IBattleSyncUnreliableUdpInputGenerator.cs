// PORTED_CLASS: LdoeClient.Controllers.SyncUnreliableUdpInputGenerator.IBattleSyncUnreliableUdpInputGenerator
using Models.Maths;

namespace LdoeClient.Controllers.SyncUnreliableUdpInputGenerator
{
    public interface IBattleSyncUnreliableUdpInputGenerator : ISyncUnreliableUdpInputGenerator
    {
        void SetAirSpellCastInput(string spellId);
        void SetUidSpellCastInput(string spellId, int target);
        void SetInventorySlotUidSpellCastInput(string spellId, int target, string inventoryId, string slotId);
        void SetInventorySlotPointSpellCastInput(string spellId, Vector2D point, string inventoryId, string slotId);
        void SetEnterStealthInput();
        void SetLeaveStealthInput();
        void SetChatMode(bool value);
    }
}
