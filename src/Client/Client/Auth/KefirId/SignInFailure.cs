// PORTED_CLASS: Client.Auth.KefirId.SignInFailure
namespace Client.Auth.KefirId
{
    // PORTED_RVA: 0x539619c
    // PORTED_RVA: 0x539620c
    // PORTED_RVA: 0x53962f4
    // PORTED_RVA: 0x539636c
    // PORTED_RVA: 0x53963a8
    // PORTED_RVA: 0x53963c8
    // PORTED_RVA: 0x5396484
    // PORTED_RVA: 0x539650c
    // PORTED_RVA: 0x53965f8
    public abstract record SignInFailure
    {
        // PORTED_RVA: 0x5396644
        // PORTED_RVA: 0x53966a4
        // PORTED_RVA: 0x539678c
        // PORTED_RVA: 0x53967a0
        // PORTED_RVA: 0x53967d4
        // PORTED_RVA: 0x53967ec
        // PORTED_RVA: 0x5396800
        // PORTED_RVA: 0x5396804
        // PORTED_RVA: 0x5396880
        // PORTED_RVA: 0x539688c
        // PORTED_RVA: 0x53968e4
        public sealed record Cancelled : SignInFailure
        {
            // PORTED_RVA: 0x5392544
            public Cancelled() : base("cancelled")
            {
            }
        }

        // PORTED_RVA: 0x53968e8
        // PORTED_RVA: 0x5396948
        // PORTED_RVA: 0x5396a30
        // PORTED_RVA: 0x5396a44
        // PORTED_RVA: 0x5396a78
        // PORTED_RVA: 0x5396a90
        // PORTED_RVA: 0x5396aa4
        // PORTED_RVA: 0x5396aa8
        // PORTED_RVA: 0x5396b24
        // PORTED_RVA: 0x5396b30
        // PORTED_RVA: 0x5396b88
        public sealed record AlreadyInProgress : SignInFailure
        {
            // PORTED_RVA: 0x5392e90
            public AlreadyInProgress() : base("already_in_progress")
            {
            }
        }

        // PORTED_RVA: 0x5396be4
        // PORTED_RVA: 0x5396c44
        // PORTED_RVA: 0x5396d2c
        // PORTED_RVA: 0x5396d40
        // PORTED_RVA: 0x5396d74
        // PORTED_RVA: 0x5396d8c
        // PORTED_RVA: 0x5396da0
        // PORTED_RVA: 0x5396da4
        // PORTED_RVA: 0x5396e20
        // PORTED_RVA: 0x5396e2c
        // PORTED_RVA: 0x5396e84
        public sealed record Timeout : SignInFailure
        {
            // PORTED_RVA: 0x5396b8c
            public Timeout() : base("timeout")
            {
            }
        }

        // PORTED_RVA: 0x5396e88
        // PORTED_RVA: 0x5396ef8
        // PORTED_RVA: 0x5396fe0
        // PORTED_RVA: 0x5397080
        // PORTED_RVA: 0x53970b4
        // PORTED_RVA: 0x53970cc
        // PORTED_RVA: 0x5397164
        // PORTED_RVA: 0x53971e0
        // PORTED_RVA: 0x5397244
        // PORTED_RVA: 0x5397250
        // PORTED_RVA: 0x53972a8
        public sealed record NotSupported : SignInFailure
        {
            // PORTED_RVA: 0x5396ee8
            // PORTED_RVA: 0x5396ef0
            public string Message { get; set; }

            // PORTED_RVA: 0x5392e1c
            public NotSupported(string Message) : base("not_supported")
            {
                this.Message = Message;
            }

            // PORTED_RVA: 0x53972dc
            public void Deconstruct(out string Message)
            {
                Message = this.Message;
            }
        }

        // PORTED_RVA: 0x5397364
        // PORTED_RVA: 0x53973d4
        // PORTED_RVA: 0x53974bc
        // PORTED_RVA: 0x539755c
        // PORTED_RVA: 0x5397590
        // PORTED_RVA: 0x53975a8
        // PORTED_RVA: 0x5397640
        // PORTED_RVA: 0x53976bc
        // PORTED_RVA: 0x5397720
        // PORTED_RVA: 0x539772c
        // PORTED_RVA: 0x5397784
        public sealed record SdkError : SignInFailure
        {
            // PORTED_RVA: 0x53973c4
            // PORTED_RVA: 0x53973cc
            public string Message { get; set; }

            // PORTED_RVA: 0x53972f0
            public SdkError(string Message) : base("sdk_error")
            {
                this.Message = Message;
            }

            // PORTED_RVA: 0x53977b8
            public void Deconstruct(out string Message)
            {
                Message = this.Message;
            }
        }

        // PORTED_RVA: 0x53977cc
        // PORTED_RVA: 0x539784c
        // PORTED_RVA: 0x5397934
        // PORTED_RVA: 0x5397a44
        // PORTED_RVA: 0x5397a78
        // PORTED_RVA: 0x5397a90
        // PORTED_RVA: 0x5397b60
        // PORTED_RVA: 0x5397c18
        // PORTED_RVA: 0x5397c7c
        // PORTED_RVA: 0x5397c88
        // PORTED_RVA: 0x5397ce0
        public sealed record NetworkError : SignInFailure
        {
            // PORTED_RVA: 0x539782c
            // PORTED_RVA: 0x5397834
            public string Message { get; set; }

            // PORTED_RVA: 0x539783c
            // PORTED_RVA: 0x5397844
            public int? StatusCode { get; set; }

            // PORTED_RVA: 0x5394688
            public NetworkError(string Message, int? StatusCode = null) : base("network_error")
            {
                this.Message = Message;
                this.StatusCode = StatusCode;
            }

            // PORTED_RVA: 0x5397d20
            public void Deconstruct(out string Message, out int? StatusCode)
            {
                Message = this.Message;
                StatusCode = this.StatusCode;
            }
        }

        // PORTED_RVA: 0x5397d58
        // PORTED_RVA: 0x5397dd8
        // PORTED_RVA: 0x5397ec0
        // PORTED_RVA: 0x5397fb4
        // PORTED_RVA: 0x5397fe8
        // PORTED_RVA: 0x5398000
        // PORTED_RVA: 0x53980d0
        // PORTED_RVA: 0x5398188
        // PORTED_RVA: 0x53981ec
        // PORTED_RVA: 0x53981f8
        // PORTED_RVA: 0x5398250
        public sealed record Rejected : SignInFailure
        {
            // PORTED_RVA: 0x5397db8
            // PORTED_RVA: 0x5397dc0
            public int StatusCode { get; set; }

            // PORTED_RVA: 0x5397dc8
            // PORTED_RVA: 0x5397dd0
            public string Message { get; set; }

            // PORTED_RVA: 0x539460c
            public Rejected(int StatusCode, string Message) : base("rejected")
            {
                this.StatusCode = StatusCode;
                this.Message = Message;
            }

            // PORTED_RVA: 0x539828c
            public void Deconstruct(out int StatusCode, out string Message)
            {
                StatusCode = this.StatusCode;
                Message = this.Message;
            }
        }

        // PORTED_RVA: 0x539831c
        // PORTED_RVA: 0x539838c
        // PORTED_RVA: 0x5398474
        // PORTED_RVA: 0x5398514
        // PORTED_RVA: 0x5398548
        // PORTED_RVA: 0x5398560
        // PORTED_RVA: 0x53985f8
        // PORTED_RVA: 0x5398674
        // PORTED_RVA: 0x53986d8
        // PORTED_RVA: 0x53986e4
        // PORTED_RVA: 0x539873c
        public sealed record InvalidRedirect : SignInFailure
        {
            // PORTED_RVA: 0x539837c
            // PORTED_RVA: 0x5398384
            public string Message { get; set; }

            // PORTED_RVA: 0x53982a8
            public InvalidRedirect(string Message) : base("invalid_redirect")
            {
                this.Message = Message;
            }

            // PORTED_RVA: 0x5398770
            public void Deconstruct(out string Message)
            {
                Message = this.Message;
            }
        }

        // PORTED_RVA: 0x53961fc
        // PORTED_RVA: 0x5396204
        public string Reason { get; set; }

        // PORTED_RVA: 0x539617c
        protected SignInFailure(string Reason)
        {
            this.Reason = Reason;
        }

        // PORTED_RVA: 0x5396630
        public void Deconstruct(out string Reason)
        {
            Reason = this.Reason;
        }
    }
}
