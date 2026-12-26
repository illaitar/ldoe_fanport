// PORTED_CLASS: Client.Auth.KefirId.Huawei.HuaweiSignInFailure
namespace Client.Auth.KefirId.Huawei
{
    // PORTED_RVA: 0x5399b60
    // PORTED_RVA: 0x5399bf0
    // PORTED_RVA: 0x5399cd8
    // PORTED_RVA: 0x5399e14
    // PORTED_RVA: 0x5399e50
    // PORTED_RVA: 0x5399e70
    // PORTED_RVA: 0x5399fac
    // PORTED_RVA: 0x539a034
    // PORTED_RVA: 0x539a190
    // PORTED_RVA: 0x539a1e8
    public record HuaweiSignInFailure
    {
        // PORTED_RVA: 0x5399bc0
        // PORTED_RVA: 0x5399bc8
        public HuaweiSignInFailureKind Kind { get; set; }

        // PORTED_RVA: 0x5399bd0
        // PORTED_RVA: 0x5399bd8
        public int ErrorCode { get; set; }

        // PORTED_RVA: 0x5399be0
        // PORTED_RVA: 0x5399be8
        public string Message { get; set; }

        // PORTED_RVA: 0x5399b38
        public HuaweiSignInFailure(HuaweiSignInFailureKind Kind, int ErrorCode, string Message)
        {
            this.Kind = Kind;
            this.ErrorCode = ErrorCode;
            this.Message = Message;
        }

        // PORTED_RVA: 0x539a228
        public void Deconstruct(out HuaweiSignInFailureKind Kind, out int ErrorCode, out string Message)
        {
            Kind = this.Kind;
            ErrorCode = this.ErrorCode;
            Message = this.Message;
        }
    }
}
