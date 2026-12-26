// PORTED_CLASS: Client.Auth.Session.SessionIntent
using Client.Auth.Service;
using Framework.Legacy.Core.Value;

namespace Client.Auth.Session
{
    // PORTED_RVA: 0x537c3e4
    // PORTED_RVA: 0x537c444
    // PORTED_RVA: 0x537c52c
    // PORTED_RVA: 0x537c534
    // PORTED_RVA: 0x537c570
    // PORTED_RVA: 0x537c590
    // PORTED_RVA: 0x537c604
    // PORTED_RVA: 0x537c68c
    // PORTED_RVA: 0x537c714
    // PORTED_RVA: 0x537c71c
    public abstract record SessionIntent
    {
        // PORTED_RVA: 0x537c724
        // PORTED_RVA: 0x537c784
        // PORTED_RVA: 0x537c86c
        // PORTED_RVA: 0x537c874
        // PORTED_RVA: 0x537c8a8
        // PORTED_RVA: 0x537c8c0
        // PORTED_RVA: 0x537c8d4
        // PORTED_RVA: 0x537c8d8
        // PORTED_RVA: 0x537c954
        // PORTED_RVA: 0x537c960
        // PORTED_RVA: 0x537c9b4
        // PORTED_RVA: 0x537c9bc
        public sealed record Auto : SessionIntent
        {
            public Auto()
            {
            }
        }

        // PORTED_RVA: 0x537c9c4
        // PORTED_RVA: 0x537ca34
        // PORTED_RVA: 0x537cb1c
        // PORTED_RVA: 0x537cb98
        // PORTED_RVA: 0x537cbcc
        // PORTED_RVA: 0x537cbe4
        // PORTED_RVA: 0x537cc7c
        // PORTED_RVA: 0x537ccf8
        // PORTED_RVA: 0x537cd5c
        // PORTED_RVA: 0x537cd68
        // PORTED_RVA: 0x537cdc0
        public sealed record SignIn : SessionIntent
        {
            // PORTED_RVA: 0x537ca24
            // PORTED_RVA: 0x537ca2c
            public string Reason { get; set; }

            // PORTED_RVA: 0x5378be4
            public SignIn(string Reason = AuthReasons.SignInRequired)
            {
                this.Reason = Reason;
            }

            // PORTED_RVA: 0x537cdf8
            public void Deconstruct(out string Reason)
            {
                Reason = this.Reason;
            }
        }

        // PORTED_RVA: 0x537ce2c
        // PORTED_RVA: 0x537ce9c
        // PORTED_RVA: 0x537cf84
        // PORTED_RVA: 0x537d000
        // PORTED_RVA: 0x537d034
        // PORTED_RVA: 0x537d04c
        // PORTED_RVA: 0x537d0e4
        // PORTED_RVA: 0x537d160
        // PORTED_RVA: 0x537d1c4
        // PORTED_RVA: 0x537d1d0
        // PORTED_RVA: 0x537d228
        public sealed record KefirId : SessionIntent
        {
            // PORTED_RVA: 0x537ce8c
            // PORTED_RVA: 0x537ce94
            public string Jwt { get; set; }

            // PORTED_RVA: 0x537ce0c
            public KefirId(string Jwt)
            {
                this.Jwt = Jwt;
            }

            // PORTED_RVA: 0x537d260
            public void Deconstruct(out string Jwt)
            {
                Jwt = this.Jwt;
            }
        }

        // PORTED_RVA: 0x5372788
        // PORTED_RVA: 0x537d2b0
        // PORTED_RVA: 0x537d330
        // PORTED_RVA: 0x537d418
        // PORTED_RVA: 0x537d4c8
        // PORTED_RVA: 0x537d4e0
        // PORTED_RVA: 0x537d5b0
        // PORTED_RVA: 0x537d668
        // PORTED_RVA: 0x537d6cc
        // PORTED_RVA: 0x537d6d8
        // PORTED_RVA: 0x537d730
        public sealed record LegacyPair : SessionIntent
        {
            // PORTED_RVA: 0x537d310
            // PORTED_RVA: 0x537d318
            public string Uid { get; set; }

            // PORTED_RVA: 0x537d320
            // PORTED_RVA: 0x537d328
            public IValue Auth { get; set; }

            // PORTED_RVA: 0x537d274
            public LegacyPair(string Uid, IValue Auth)
            {
                this.Uid = Uid;
                this.Auth = Auth;
            }

            // PORTED_RVA: 0x537d778
            public void Deconstruct(out string Uid, out IValue Auth)
            {
                Uid = this.Uid;
                Auth = this.Auth;
            }
        }

        // PORTED_RVA: 0x537d7d4
        // PORTED_RVA: 0x537d844
        // PORTED_RVA: 0x537d92c
        // PORTED_RVA: 0x537d9a8
        // PORTED_RVA: 0x537d9dc
        // PORTED_RVA: 0x537d9f4
        // PORTED_RVA: 0x537da8c
        // PORTED_RVA: 0x537db08
        // PORTED_RVA: 0x537db6c
        // PORTED_RVA: 0x537db78
        // PORTED_RVA: 0x537dbd0
        public sealed record Launch : SessionIntent
        {
            // PORTED_RVA: 0x537d834
            // PORTED_RVA: 0x537d83c
            public SessionIntent Saved { get; set; }

            // PORTED_RVA: 0x537d7b4
            public Launch(SessionIntent Saved)
            {
                this.Saved = Saved;
            }

            // PORTED_RVA: 0x537dc08
            public void Deconstruct(out SessionIntent Saved)
            {
                Saved = this.Saved;
            }
        }
    }
}
