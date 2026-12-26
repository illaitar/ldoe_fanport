// PORTED_CLASS: Client.Auth.KefirId.KefirIdError
using System;
using System.Collections.Generic;
using Extensions;
using fastJSON;

namespace Client.Auth.KefirId
{
    // PORTED_RVA: 0x53908d0
    // PORTED_RVA: 0x5390bbc
    // PORTED_RVA: 0x5390c98
    // PORTED_RVA: 0x5390dac
    // PORTED_RVA: 0x5390de0
    // PORTED_RVA: 0x5390df8
    // PORTED_RVA: 0x5390f28
    // PORTED_RVA: 0x5391044
    // PORTED_RVA: 0x53910a8
    // PORTED_RVA: 0x5391100
    public sealed record KefirIdError
    {
        public const int UserDoesNotExist = 10010;

        // PORTED_RVA: 0x5390930
        // PORTED_RVA: 0x5390938
        public int HttpStatusCode { get; set; }

        // PORTED_RVA: 0x5390940
        // PORTED_RVA: 0x5390948
        public int KefirIdCode { get; set; }

        // PORTED_RVA: 0x5390950
        // PORTED_RVA: 0x5390958
        public string Slug { get; set; }

        // PORTED_RVA: 0x53908a8
        public KefirIdError(int HttpStatusCode, int KefirIdCode, string Slug)
        {
            this.HttpStatusCode = HttpStatusCode;
            this.KefirIdCode = KefirIdCode;
            this.Slug = Slug;
        }

        // PORTED_RVA: 0x5390960
        public static bool TryParse(SignInFailure failure, out KefirIdError error)
        {
            error = null;
            if (!(failure is SignInFailure.Rejected rejected) || string.IsNullOrEmpty(rejected.Message))
                return false;

            try
            {
                var dict = (IDictionary<string, object>)JSON.Parse(rejected.Message);
                int code = dict.GetInt("code", 0);
                string slug = dict.GetString("slug", "");
                if (code == 0 || string.IsNullOrEmpty(slug))
                    return false;

                error = new KefirIdError(rejected.StatusCode, code, slug);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // PORTED_RVA: 0x5391140
        public void Deconstruct(out int HttpStatusCode, out int KefirIdCode, out string Slug)
        {
            HttpStatusCode = this.HttpStatusCode;
            KefirIdCode = this.KefirIdCode;
            Slug = this.Slug;
        }
    }
}
