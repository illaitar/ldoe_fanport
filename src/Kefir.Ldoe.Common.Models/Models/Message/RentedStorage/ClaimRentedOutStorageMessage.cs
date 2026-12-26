// PORTED_CLASS: Models.Message.RentedStorage.ClaimRentedOutStorageMessage

namespace Models.Message.RentedStorage
{
    public class ClaimRentedOutStorageMessage : Framework.Legacy.Core.Message.Message
    {
        // PORTED_RVA: 0x8b26554
        public ClaimRentedOutStorageMessage()
            : base("claim_rented_out_storage")
        {
        }
    }
}
