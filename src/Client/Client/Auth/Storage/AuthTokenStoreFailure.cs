// PORTED_CLASS: Client.Auth.Storage.AuthTokenStoreFailure
namespace Client.Auth.Storage
{
    // PORTED_RVA: 0x5351b08
    // PORTED_RVA: 0x5351b68
    // PORTED_RVA: 0x5351c50
    // PORTED_RVA: 0x5351c58
    // PORTED_RVA: 0x5351c94
    // PORTED_RVA: 0x5351cb4
    // PORTED_RVA: 0x5351d28
    // PORTED_RVA: 0x5351db0
    // PORTED_RVA: 0x5351e38
    // PORTED_RVA: 0x5351e40
    public abstract record AuthTokenStoreFailure
    {
        // PORTED_RVA: 0x5351e48
        // PORTED_RVA: 0x5351ea8
        // PORTED_RVA: 0x5351f90
        // PORTED_RVA: 0x5351f98
        // PORTED_RVA: 0x5351fcc
        // PORTED_RVA: 0x5351fe4
        // PORTED_RVA: 0x5351ff8
        // PORTED_RVA: 0x5351ffc
        // PORTED_RVA: 0x5352078
        // PORTED_RVA: 0x5352084
        // PORTED_RVA: 0x53520d8
        // PORTED_RVA: 0x53520e0
        public sealed record Timeout : AuthTokenStoreFailure
        {
            public Timeout()
            {
            }
        }

        // PORTED_RVA: 0x5352108
        // PORTED_RVA: 0x5352178
        // PORTED_RVA: 0x5352260
        // PORTED_RVA: 0x53522dc
        // PORTED_RVA: 0x5352310
        // PORTED_RVA: 0x5352328
        // PORTED_RVA: 0x53523c0
        // PORTED_RVA: 0x535243c
        // PORTED_RVA: 0x53524a0
        // PORTED_RVA: 0x53524ac
        // PORTED_RVA: 0x5352504
        public sealed record Native : AuthTokenStoreFailure
        {
            // PORTED_RVA: 0x5352168
            // PORTED_RVA: 0x5352170
            public string Message { get; set; }

            // PORTED_RVA: 0x53520e8
            public Native(string Message)
            {
                this.Message = Message;
            }

            // PORTED_RVA: 0x535253c
            public void Deconstruct(out string Message)
            {
                Message = this.Message;
            }
        }
    }
}
